using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000BC RID: 188
public class AdventureGameCityLogic : AdventureGameCustomLogic
{
	// Token: 0x060008BA RID: 2234 RVA: 0x0003BDB4 File Offset: 0x00039FB4
	private bool GetMap(int nMap, out AdventureGameCityLogic.Map hMapInstance)
	{
		hMapInstance = null;
		switch (nMap)
		{
		case 0:
			hMapInstance = this.map01;
			break;
		case 1:
			hMapInstance = this.map02;
			break;
		case 2:
			hMapInstance = this.map03;
			break;
		}
		return hMapInstance != null;
	}

	// Token: 0x060008BB RID: 2235 RVA: 0x0003BDEE File Offset: 0x00039FEE
	public bool HasRoad(int nMap, Vector2Int vPosition)
	{
		return this.HasRoad(nMap, vPosition.x, vPosition.y);
	}

	// Token: 0x060008BC RID: 2236 RVA: 0x0003BE08 File Offset: 0x0003A008
	public bool HasRoad(int nMap, int nX, int nY)
	{
		AdventureGameCityLogic.Map map;
		return this.GetMap(nMap, out map) && map.HasRoad(nX, nY);
	}

	// Token: 0x060008BD RID: 2237 RVA: 0x0003BE2C File Offset: 0x0003A02C
	public bool CanMove(int nMap, Vector2Int vPosition, Vector2Int vDirection)
	{
		AdventureGameCityLogic.Map map;
		return this.GetMap(nMap, out map) && map.CanMove(vPosition, vDirection);
	}

	// Token: 0x060008BE RID: 2238 RVA: 0x0003BE4E File Offset: 0x0003A04E
	public override float GetBackgroundLoopVolumeScaler()
	{
		return this.m_fBackgroundLoopVolumeScaler;
	}

	// Token: 0x060008BF RID: 2239 RVA: 0x0003BE58 File Offset: 0x0003A058
	private AdventureGameCityLogic.Decoration GetDecoration(Vector2Int vPosition, int nDirectionSeed, AdventureGameCityLogic.DecorationType nDecorationType)
	{
		if (nDecorationType == AdventureGameCityLogic.DecorationType.BottomLayer)
		{
			AdventureGameCityLogic.m_hTempDecorations.Add(null);
		}
		int i = 0;
		int count = this.decorations.Count;
		while (i < count)
		{
			if (this.decorations[i].decorationType == nDecorationType)
			{
				AdventureGameCityLogic.m_hTempDecorations.Add(this.decorations[i]);
			}
			i++;
		}
		if (AdventureGameCityLogic.m_hTempDecorations.Count <= 1)
		{
			return null;
		}
		global::UnityEngine.Random.State state = global::UnityEngine.Random.state;
		global::UnityEngine.Random.InitState(this.m_nBaseSeed ^ vPosition.x ^ vPosition.y ^ nDirectionSeed ^ (int)((nDecorationType + 1) * (AdventureGameCityLogic.DecorationType)33));
		AdventureGameCityLogic.Decoration decoration = AdventureGameCityLogic.m_hTempDecorations[global::UnityEngine.Random.Range(0, AdventureGameCityLogic.m_hTempDecorations.Count)];
		global::UnityEngine.Random.state = state;
		AdventureGameCityLogic.m_hTempDecorations.Clear();
		return decoration;
	}

	// Token: 0x060008C0 RID: 2240 RVA: 0x0003BF1C File Offset: 0x0003A11C
	public override void SetActiveScene(AdventureGameScene hActiveScene)
	{
		base.SetActiveScene(hActiveScene);
		if (hActiveScene == this.dynamicStreetScene)
		{
			Vector2Int vector2Int;
			Vector2Int vector2Int2;
			this.DetermineLeftRightForward(out vector2Int, out vector2Int2);
			bool flag = this.CanMove(this.m_nActiveMap, this.m_vPosition, vector2Int);
			bool flag2 = this.CanMove(this.m_nActiveMap, this.m_vPosition, -vector2Int);
			bool flag3 = this.CanMove(this.m_nActiveMap, this.m_vPosition, vector2Int2);
			bool flag4 = this.CanMove(this.m_nActiveMap, this.m_vPosition, -vector2Int2);
			bool flag5 = false;
			bool flag6 = false;
			bool flag7 = false;
			bool flag8 = false;
			if (vector2Int2.x == -1)
			{
				flag5 = true;
			}
			else if (vector2Int2.y == 1)
			{
				flag6 = true;
			}
			else if (vector2Int2.x == 1)
			{
				flag7 = true;
			}
			else if (vector2Int2.y == -1)
			{
				flag8 = true;
			}
			this.m_hAdventureGameLogic.SetCondition(this.facingWestCondition, flag5);
			this.m_hAdventureGameLogic.SetCondition(this.facingNorthCondition, flag6);
			this.m_hAdventureGameLogic.SetCondition(this.facingEastCondition, flag7);
			this.m_hAdventureGameLogic.SetCondition(this.facingSouthCondition, flag8);
			this.m_hAdventureGameLogic.SetCondition(this.goLeftCondition, flag);
			this.m_hAdventureGameLogic.SetCondition(this.goRightCondition, flag2);
			this.m_hAdventureGameLogic.SetCondition(this.goForwardCondition, flag3);
			this.m_hAdventureGameLogic.SetCondition(this.goBackCondition, flag4);
		}
		else if (hActiveScene == this.mapScene)
		{
			this.m_fMapBlinkTime = 0f;
		}
		this.m_bShowMapIcons = false;
	}

	// Token: 0x060008C1 RID: 2241 RVA: 0x0003C0A8 File Offset: 0x0003A2A8
	private void DetermineLeftRightForward(out Vector2Int vLeftRight, out Vector2Int vForward)
	{
		vLeftRight = (vForward = default(Vector2Int));
		Vector2Int vector2Int = this.m_vPosition - this.m_vPreviousPosition;
		if (vector2Int.x < 0)
		{
			vLeftRight.y = -1;
			vForward.x = -1;
			return;
		}
		if (vector2Int.x > 0)
		{
			vLeftRight.y = 1;
			vForward.x = 1;
			return;
		}
		if (vector2Int.y < 0)
		{
			vLeftRight.x = 1;
			vForward.y = -1;
			return;
		}
		if (vector2Int.y > 0)
		{
			vLeftRight.x = -1;
			vForward.y = 1;
		}
	}

	// Token: 0x060008C2 RID: 2242 RVA: 0x0003C144 File Offset: 0x0003A344
	private static bool IsHotSpotInArray(AdventureGameHotSpot hHotSpot, AdventureGameHotSpot[] hArray)
	{
		int i = 0;
		int num = hArray.Length;
		while (i < num)
		{
			if (hArray[i] == hHotSpot)
			{
				return true;
			}
			i++;
		}
		return false;
	}

	// Token: 0x060008C3 RID: 2243 RVA: 0x0003C170 File Offset: 0x0003A370
	private void Randomize()
	{
		this.m_hRandomPlatzes.Clear();
		global::UnityEngine.Random.State state = global::UnityEngine.Random.state;
		this.m_nBaseSeed = FuzzyGameState.LoreleiState.GetSessionMagicSeed();
		global::UnityEngine.Random.InitState(this.m_nBaseSeed);
		this.m_nActiveMap = global::UnityEngine.Random.Range(0, 3);
		this.m_vTargetPos = new Vector2Int(-1, -1);
		this.m_vFinanzPlatzPos = (this.m_vBankPlatzPos = new Vector2Int(-1, -1));
		for (int i = 0; i < 3; i++)
		{
			AdventureGameCityLogic.Map map;
			if (this.GetMap(i, out map) && map.condition != null)
			{
				this.m_hAdventureGameLogic.SetCondition(map.condition, i == this.m_nActiveMap);
			}
		}
		AdventureGameCityLogic.Map map2;
		if (this.GetMap(this.m_nActiveMap, out map2))
		{
			this.m_vPosition = map2.startPos;
			if (map2.targetPositions.Length != 0)
			{
				this.m_vTargetPos = map2.targetPositions[global::UnityEngine.Random.Range(0, map2.targetPositions.Length)];
			}
			this.m_targetRect = this.GetTileRect(this.m_vTargetPos);
			if (this.randomPlatzParent != null)
			{
				this.randomPlatzParent.GetComponentsInChildren<AdventureGameHotSpot>(true, AdventureGameCityLogic.l_hTempHotSpotList);
				if (this.bankplatz != null)
				{
					AdventureGameCityLogic.l_hTempHotSpotList.Add(this.bankplatz);
				}
				if (this.finanzplatz != null)
				{
					AdventureGameCityLogic.l_hTempHotSpotList.Add(this.finanzplatz);
				}
				if (AdventureGameCityLogic.l_hTempHotSpotList.Count > 0)
				{
					Vector2Int zero = Vector2Int.zero;
					zero.x = 0;
					while (zero.x < 13)
					{
						zero.y = 0;
						int num;
						while (zero.y < 7)
						{
							if (!(this.m_vTargetPos == zero) && AdventureGameCityLogic.l_hTempHotSpotList.Count > 0 && map2.IsPlatz(zero))
							{
								Rect tileRect = this.GetTileRect(zero);
								tileRect.xMin = Mathf.Clamp(tileRect.xMin, -88f, (float)(-88 + AdventureGameCityLogic.mapTextureSize.x));
								tileRect.xMax = Mathf.Clamp(tileRect.xMax, -88f, (float)(-88 + AdventureGameCityLogic.mapTextureSize.x));
								tileRect.yMax = Mathf.Clamp(tileRect.yMax, (float)(59 - AdventureGameCityLogic.mapTextureSize.y), 59f);
								tileRect.yMin = Mathf.Clamp(tileRect.yMin, (float)(59 - AdventureGameCityLogic.mapTextureSize.y), 59f);
								if (tileRect.width >= 2f && tileRect.height >= 2f)
								{
									AdventureGameHotSpot adventureGameHotSpot = AdventureGameCityLogic.l_hTempHotSpotList.PopAtIndex(global::UnityEngine.Random.Range(0, AdventureGameCityLogic.l_hTempHotSpotList.Count));
									this.m_hRandomPlatzes.Add(new AdventureGameCityLogic.RandomPlatz(adventureGameHotSpot, zero, tileRect));
									if (adventureGameHotSpot == this.bankplatz)
									{
										this.m_vBankPlatzPos = zero;
									}
									if (adventureGameHotSpot == this.finanzplatz)
									{
										this.m_vFinanzPlatzPos = zero;
									}
								}
							}
							num = zero.y + 1;
							zero.y = num;
						}
						num = zero.x + 1;
						zero.x = num;
					}
					AdventureGameCityLogic.l_hTempHotSpotList.Clear();
					int num2 = -1;
					if (this.m_vBankPlatzPos.x == -1 && this.bankplatz != null)
					{
						num2 = global::UnityEngine.Random.Range(0, this.m_hRandomPlatzes.Count);
						AdventureGameCityLogic.RandomPlatz randomPlatz = this.m_hRandomPlatzes[num2];
						randomPlatz.m_hHotSpot = this.bankplatz;
						this.m_hRandomPlatzes[num2] = randomPlatz;
						this.m_vBankPlatzPos = randomPlatz.m_vPosition;
					}
					if (this.m_vFinanzPlatzPos.x == -1 && this.finanzplatz != null)
					{
						if (num2 == -1)
						{
							num2 = global::UnityEngine.Random.Range(0, this.m_hRandomPlatzes.Count);
						}
						else
						{
							num2 = SGHelpers.GetNextRandomIndexNoRepeat(num2, this.m_hRandomPlatzes.Count);
						}
						AdventureGameCityLogic.RandomPlatz randomPlatz2 = this.m_hRandomPlatzes[num2];
						randomPlatz2.m_hHotSpot = this.finanzplatz;
						this.m_hRandomPlatzes[num2] = randomPlatz2;
						this.m_vFinanzPlatzPos = randomPlatz2.m_vPosition;
					}
				}
			}
		}
		global::UnityEngine.Random.state = state;
	}

	// Token: 0x060008C4 RID: 2244 RVA: 0x0003C594 File Offset: 0x0003A794
	public override void OnScenarioShow()
	{
		this.Randomize();
		this.ResetDecorationHotSpots();
		this.m_hAdventureGameLogic.SetHotSpotState(this.dollarPickup01, false);
		this.m_hAdventureGameLogic.SetHotSpotState(this.dollarPickup02, false);
		int i = 0;
		int scenarioHotSpotCount = this.m_hAdventureGameLogic.GetScenarioHotSpotCount();
		while (i < scenarioHotSpotCount)
		{
			AdventureGameHotSpot adventureGameHotSpot;
			if (this.m_hAdventureGameLogic.GetScenarioHotSpot(i).transform.parent.TryGetComponent<AdventureGameHotSpot>(out adventureGameHotSpot))
			{
				adventureGameHotSpot.m_nRuntimeInteger = -1;
			}
			i++;
		}
		this.m_vPreviousPosition = this.m_vPosition;
		this.m_vPreviousPosition.y = this.m_vPreviousPosition.y - 1;
		this.m_fBackgroundLoopVolumeScaler = 1f;
		this.m_bHasReachedAugenplatz = false;
	}

	// Token: 0x060008C5 RID: 2245 RVA: 0x0003C640 File Offset: 0x0003A840
	public override void OnUpdate(float fDeltaTime, bool bNoInput)
	{
		bool flag = false;
		AdventureGameHotSpot adventureGameHotSpot;
		AdventureGameHotSpot.State state;
		if (this.m_hAdventureGameLogic.GetInspectHotSpotState(out adventureGameHotSpot, out state))
		{
			flag = adventureGameHotSpot == this.clueHotSpot;
		}
		if (flag)
		{
			this.m_fBackgroundLoopVolumeScaler -= fDeltaTime * 10f;
		}
		else
		{
			this.m_fBackgroundLoopVolumeScaler += fDeltaTime * 10f;
		}
		this.m_fBackgroundLoopVolumeScaler = Mathf.Clamp01(this.m_fBackgroundLoopVolumeScaler);
		if (this.m_hActiveScene == this.mapScene && this.m_hAdventureGameLogic.ShowSceneGraphics())
		{
			this.m_fMapBlinkTime += fDeltaTime;
			float num;
			if (SGHelpers.Jitter.GetCyclicDataFromFrequency(this.m_hAdventureGameLogic.GetTime(), this.mapMarkersBlinkFrequency, out num))
			{
				bool flag2 = (int)num % 2 == 1;
				if (!this.m_bShowMapIcons && flag2 && this.mapBlinkAudio != null)
				{
					SGScriptAudio.PlayOnce(this.mapBlinkAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				}
				this.m_bShowMapIcons = flag2;
				return;
			}
			this.m_bShowMapIcons = true;
		}
	}

	// Token: 0x060008C6 RID: 2246 RVA: 0x0003C75C File Offset: 0x0003A95C
	private AdventureGameCityLogic.Directions GetDirections(Vector2Int vPosition, Vector2Int vLeftRight, Vector2Int vForward)
	{
		AdventureGameCityLogic.Directions directions = AdventureGameCityLogic.Directions.None;
		directions = (this.CanMove(this.m_nActiveMap, vPosition, vLeftRight) ? (directions | AdventureGameCityLogic.Directions.Left) : directions);
		directions = (this.CanMove(this.m_nActiveMap, vPosition, -vLeftRight) ? (directions | AdventureGameCityLogic.Directions.Right) : directions);
		return this.CanMove(this.m_nActiveMap, vPosition, vForward) ? (directions | AdventureGameCityLogic.Directions.Forward) : directions;
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x0003C7B8 File Offset: 0x0003A9B8
	private AdventureGameCityLogic.PlatzType GetPlatzType(Vector2Int vTile)
	{
		AdventureGameCityLogic.PlatzType platzType = AdventureGameCityLogic.PlatzType.None;
		AdventureGameCityLogic.Map map;
		if (this.GetMap(this.m_nActiveMap, out map) && map.IsPlatz(vTile))
		{
			platzType = AdventureGameCityLogic.PlatzType.Generic;
			int i = 0;
			int count = this.m_hRandomPlatzes.Count;
			while (i < count)
			{
				if (this.m_hRandomPlatzes[i].m_vPosition == vTile)
				{
					if (this.m_hRandomPlatzes[i].m_hHotSpot == this.bankplatz || this.m_hRandomPlatzes[i].m_hHotSpot == this.finanzplatz)
					{
						platzType = AdventureGameCityLogic.PlatzType.Bank;
						break;
					}
					break;
				}
				else
				{
					i++;
				}
			}
		}
		return platzType;
	}

	// Token: 0x060008C8 RID: 2248 RVA: 0x0003C854 File Offset: 0x0003AA54
	private void SafeSetHotSpotState(AdventureGameHotSpot hHotSpot, bool bState)
	{
		if (hHotSpot != null)
		{
			this.m_hAdventureGameLogic.SetHotSpotState(hHotSpot, bState);
		}
	}

	// Token: 0x060008C9 RID: 2249 RVA: 0x0003C86C File Offset: 0x0003AA6C
	private void ResetPlatzHotSpots(AdventureGameCityLogic.PlatzHotSpots hHotSpots)
	{
		this.SafeSetHotSpotState(hHotSpots.deadendMiddle, false);
		this.SafeSetHotSpotState(hHotSpots.deadendFar, false);
		this.SafeSetHotSpotState(hHotSpots.nearForwardLeft, false);
		this.SafeSetHotSpotState(hHotSpots.nearForwardRight, false);
		this.SafeSetHotSpotState(hHotSpots.nearStraightLeft, false);
		this.SafeSetHotSpotState(hHotSpots.nearStraightRight, false);
		this.SafeSetHotSpotState(hHotSpots.middleForward, false);
		this.SafeSetHotSpotState(hHotSpots.sideLeft, false);
		this.SafeSetHotSpotState(hHotSpots.sideRight, false);
	}

	// Token: 0x060008CA RID: 2250 RVA: 0x0003C8F0 File Offset: 0x0003AAF0
	private void ResetDecorationHotSpots()
	{
		this.ResetPlatzHotSpots(this.bankPlatzHotspots);
		this.ResetPlatzHotSpots(this.genericPlatzHotspots);
		int i = 0;
		int count = this.decorations.Count;
		while (i < count)
		{
			AdventureGameCityLogic.Decoration decoration = this.decorations[i];
			this.SafeSetHotSpotState(decoration.inspectStraightLeft, false);
			this.SafeSetHotSpotState(decoration.inspectStraightRight, false);
			this.SafeSetHotSpotState(decoration.inspectStraightLeftMiddle, false);
			this.SafeSetHotSpotState(decoration.inspectStraightRightMiddle, false);
			this.SafeSetHotSpotState(decoration.inspectStraightLeftFar, false);
			this.SafeSetHotSpotState(decoration.inspectStraightRightFar, false);
			this.SafeSetHotSpotState(decoration.inspectStraightLeftFar02, false);
			this.SafeSetHotSpotState(decoration.inspectStraightRightFar02, false);
			this.SafeSetHotSpotState(decoration.inspectTurnLeft, false);
			this.SafeSetHotSpotState(decoration.inspectTurnRight, false);
			this.SafeSetHotSpotState(decoration.inspectTurnLeftMiddle, false);
			this.SafeSetHotSpotState(decoration.inspectTurnRightMiddle, false);
			this.SafeSetHotSpotState(decoration.inspectTurnLeftFar, false);
			this.SafeSetHotSpotState(decoration.inspectTurnRightFar, false);
			this.SafeSetHotSpotState(decoration.inspectTurnLeftFar02, false);
			this.SafeSetHotSpotState(decoration.inspectTurnRightFar02, false);
			this.SafeSetHotSpotState(decoration.inspectWall, false);
			this.SafeSetHotSpotState(decoration.inspectWallMiddle, false);
			this.SafeSetHotSpotState(decoration.inspectWallFar, false);
			this.SafeSetHotSpotState(decoration.inspectWallFar02, false);
			i++;
		}
	}

	// Token: 0x060008CB RID: 2251 RVA: 0x0003CA44 File Offset: 0x0003AC44
	public override void QueueRenderItems(UIElement_AdventureGame hUIElement)
	{
		this.ResetDecorationHotSpots();
		if (this.m_hAdventureGameLogic.ShowSceneGraphics())
		{
			if (this.m_bShowMapIcons)
			{
				Texture2D texture2D = this.mapMarkerNorth;
				Vector3 mapPosition = this.GetMapPosition(this.m_vPosition);
				float num = 2f;
				float num2 = 3f;
				float num3 = mapPosition.x - num;
				float num4 = mapPosition.x + num;
				float num5 = mapPosition.y + num2;
				float num6 = mapPosition.y - num2;
				if (num3 < -88f)
				{
					mapPosition.x = -88f + num;
				}
				else if (num4 > (float)(-88 + AdventureGameCityLogic.mapTextureSize.x))
				{
					mapPosition.x = (float)(-88 + AdventureGameCityLogic.mapTextureSize.x) - num;
				}
				if (num5 > 59f)
				{
					mapPosition.y = 59f - num2;
				}
				else if (num6 < (float)(59 - AdventureGameCityLogic.mapTextureSize.y))
				{
					mapPosition.y = (float)(59 - AdventureGameCityLogic.mapTextureSize.y) + num2;
				}
				AdventureGameRenderMode adventureGameRenderMode = AdventureGameRenderMode.None;
				if (this.m_hAdventureGameLogic.IsConditionSet(this.facingSouthCondition))
				{
					adventureGameRenderMode = AdventureGameRenderMode.FlipY;
				}
				else if (this.m_hAdventureGameLogic.IsConditionSet(this.facingEastCondition))
				{
					texture2D = this.mapMarkerEast;
				}
				else if (this.m_hAdventureGameLogic.IsConditionSet(this.facingWestCondition))
				{
					texture2D = this.mapMarkerEast;
					adventureGameRenderMode = AdventureGameRenderMode.FlipX;
				}
				hUIElement.QueueRenderTexture(mapPosition, texture2D, 2, adventureGameRenderMode);
			}
			if (this.m_hActiveScene == this.dynamicStreetScene)
			{
				Vector2Int vector2Int;
				Vector2Int vector2Int2;
				this.DetermineLeftRightForward(out vector2Int, out vector2Int2);
				Vector2Int vector2Int3 = this.m_vPosition;
				Vector2Int vector2Int4 = this.m_vPosition + vector2Int2;
				AdventureGameCityLogic.Facing facing = AdventureGameCityLogic.Facing.North;
				AdventureGameConfig config = this.m_hAdventureGameLogic.config;
				Vector3 zero = Vector3.zero;
				zero.x = (float)(-(float)(config.imageOffsetX - 2));
				zero.y = (float)(config.imageOffsetY - 2);
				Rect rect;
				if (this.fogWidth > 0)
				{
					rect = new Rect((float)(100 - this.fogWidth / 2), 0f, (float)this.fogWidth, 100f);
				}
				else
				{
					rect = new Rect(0f, 0f, 0f, 0f);
				}
				hUIElement.SetFogRect(new Rect(0f, 0f, 0f, 0f));
				int gameview_RENDER_HEIGHT = SGFW.DeviceSpecific.GAMEVIEW_RENDER_HEIGHT;
				float num7 = Mathf.Floor(Mathf.Max(1f, (float)gameview_RENDER_HEIGHT / 180f));
				Vector2 vector = new Vector2(0.5f, 0.5f);
				float num8 = (float)this.fogWidth * num7 / (float)SGFW.DeviceSpecific.GAMEVIEW_RENDER_WIDTH;
				float num9 = (float)this.fogHeight * num7 / (float)SGFW.DeviceSpecific.GAMEVIEW_RENDER_HEIGHT;
				vector.x += zero.x * num7 / (float)SGFW.DeviceSpecific.GAMEVIEW_RENDER_WIDTH;
				vector.y += zero.y * num7 / (float)SGFW.DeviceSpecific.GAMEVIEW_RENDER_HEIGHT;
				rect.x = vector.x - num8 * 0.5f;
				rect.y = vector.y - num9 * 0.5f;
				rect.width = num8;
				rect.height = num9;
				if (this.m_hAdventureGameLogic.IsConditionSet(this.facingEastCondition))
				{
					facing = AdventureGameCityLogic.Facing.East;
				}
				else if (this.m_hAdventureGameLogic.IsConditionSet(this.facingSouthCondition))
				{
					facing = AdventureGameCityLogic.Facing.South;
				}
				else if (this.m_hAdventureGameLogic.IsConditionSet(this.facingWestCondition))
				{
					facing = AdventureGameCityLogic.Facing.West;
				}
				AdventureGameCityLogic.Directions directions = this.GetDirections(vector2Int3, vector2Int, vector2Int2);
				this.m_vSeedPosition = (vector2Int3 * 2 + vector2Int4 * 2) / 2;
				this.m_vCanvasRenderCenter = zero;
				AdventureGameCityLogic.PlatzType platzType = this.GetPlatzType(vector2Int3);
				AdventureGameCityLogic.PlatzType platzType2 = (((directions & AdventureGameCityLogic.Directions.Forward) != AdventureGameCityLogic.Directions.None) ? this.GetPlatzType(vector2Int4) : AdventureGameCityLogic.PlatzType.None);
				this.DrawLayer(hUIElement, AdventureGameCityLogic.KitLayer.Near, facing, directions, platzType, platzType2);
				if ((directions & AdventureGameCityLogic.Directions.Forward) != AdventureGameCityLogic.Directions.None)
				{
					vector2Int3 = vector2Int4;
					vector2Int4 += vector2Int2;
					directions = this.GetDirections(vector2Int3, vector2Int, vector2Int2);
					this.m_vSeedPosition = (vector2Int3 * 2 + vector2Int4 * 2) / 2;
					platzType = this.GetPlatzType(vector2Int3);
					platzType2 = (((directions & AdventureGameCityLogic.Directions.Forward) != AdventureGameCityLogic.Directions.None) ? this.GetPlatzType(vector2Int4) : AdventureGameCityLogic.PlatzType.None);
					this.DrawLayer(hUIElement, AdventureGameCityLogic.KitLayer.Middle, facing, directions, platzType, platzType2);
					if (vector2Int3 == this.m_vTargetPos)
					{
						hUIElement.QueueRenderTexture(zero, this.carSceneMiddle, -2, AdventureGameRenderMode.None);
					}
				}
				if ((directions & AdventureGameCityLogic.Directions.Forward) != AdventureGameCityLogic.Directions.None)
				{
					vector2Int3 = vector2Int4;
					vector2Int4 += vector2Int2;
					directions = this.GetDirections(vector2Int3, vector2Int, vector2Int2);
					this.m_vSeedPosition = (vector2Int3 * 2 + vector2Int4 * 2) / 2;
					platzType = this.GetPlatzType(vector2Int3);
					platzType2 = (((directions & AdventureGameCityLogic.Directions.Forward) != AdventureGameCityLogic.Directions.None) ? this.GetPlatzType(vector2Int4) : AdventureGameCityLogic.PlatzType.None);
					this.DrawLayer(hUIElement, AdventureGameCityLogic.KitLayer.Far, facing, directions, platzType, platzType2);
					if (vector2Int3 == this.m_vTargetPos)
					{
						hUIElement.QueueRenderTexture(zero, this.carSceneFar, -3, AdventureGameRenderMode.None);
					}
					if (this.fogWidth > 0 && (directions & AdventureGameCityLogic.Directions.Forward) != AdventureGameCityLogic.Directions.None)
					{
						hUIElement.SetFogRect(rect);
					}
				}
			}
		}
	}

	// Token: 0x060008CC RID: 2252 RVA: 0x0003CF5C File Offset: 0x0003B15C
	private void DrawLayer(UIElement_AdventureGame hUIElement, AdventureGameCityLogic.KitLayer nLayer, AdventureGameCityLogic.Facing nFacing, AdventureGameCityLogic.Directions nMovementDirections, AdventureGameCityLogic.PlatzType nPlatzType, AdventureGameCityLogic.PlatzType nNextTilePlatzType)
	{
		AdventureGameCityLogic.DungeonCrawlerLayerKit dungeonCrawlerLayerKit = this.layerNear;
		if (nLayer != AdventureGameCityLogic.KitLayer.Far)
		{
			if (nLayer == AdventureGameCityLogic.KitLayer.Middle)
			{
				dungeonCrawlerLayerKit = this.layerMiddle;
			}
		}
		else
		{
			dungeonCrawlerLayerKit = this.layerFar;
		}
		Vector3 vector = new Vector3(50f, 0f, 0f);
		AdventureGameRenderMode adventureGameRenderMode = AdventureGameRenderMode.None;
		AdventureGameRenderMode adventureGameRenderMode2 = AdventureGameRenderMode.FlipX;
		AdventureGameCityLogic.PlatzHotSpots platzHotSpots = null;
		if (nPlatzType != AdventureGameCityLogic.PlatzType.Generic)
		{
			if (nPlatzType == AdventureGameCityLogic.PlatzType.Bank)
			{
				platzHotSpots = this.bankPlatzHotspots;
			}
		}
		else
		{
			platzHotSpots = this.genericPlatzHotspots;
		}
		adventureGameRenderMode |= AdventureGameRenderMode.UseFog;
		adventureGameRenderMode2 |= AdventureGameRenderMode.UseFog;
		AdventureGameCityLogic.LayerGraphics layerGraphics = AdventureGameCityLogic.LayerGraphics.None;
		if (nMovementDirections == AdventureGameCityLogic.Directions.None)
		{
			layerGraphics |= AdventureGameCityLogic.LayerGraphics.Deadend;
			hUIElement.QueueRenderTexture(this.m_vCanvasRenderCenter, dungeonCrawlerLayerKit.GetDeadEndTexture(nPlatzType), (int)nLayer, adventureGameRenderMode);
			this.SafeSetHotSpotState(AdventureGameCityLogic.PlatzHotSpots.GetDeadEnd(platzHotSpots, nLayer), true);
			return;
		}
		Vector3 vector2 = this.m_vCanvasRenderCenter - vector;
		Vector3 vector3 = this.m_vCanvasRenderCenter + vector;
		if (nPlatzType != AdventureGameCityLogic.PlatzType.None)
		{
			Texture2D texture2D = ((nPlatzType == AdventureGameCityLogic.PlatzType.Bank) ? this.bankPlatzFaceLeftRightTexture : this.platzFaceLeftRightTexture);
			if (nMovementDirections == AdventureGameCityLogic.Directions.Left)
			{
				hUIElement.QueueRenderTexture(this.m_vCanvasRenderCenter, texture2D, (int)nLayer, adventureGameRenderMode);
				this.SafeSetHotSpotState(AdventureGameCityLogic.PlatzHotSpots.GetSide(platzHotSpots, nLayer, true), true);
				return;
			}
			if (nMovementDirections == AdventureGameCityLogic.Directions.Right)
			{
				hUIElement.QueueRenderTexture(this.m_vCanvasRenderCenter, texture2D, (int)nLayer, adventureGameRenderMode2);
				this.SafeSetHotSpotState(AdventureGameCityLogic.PlatzHotSpots.GetSide(platzHotSpots, nLayer, false), true);
				return;
			}
		}
		if ((nMovementDirections & AdventureGameCityLogic.Directions.Left) != AdventureGameCityLogic.Directions.None)
		{
			layerGraphics |= AdventureGameCityLogic.LayerGraphics.LeftTurn;
			hUIElement.QueueRenderTexture(vector2, dungeonCrawlerLayerKit.turn, (int)nLayer, adventureGameRenderMode);
		}
		else
		{
			layerGraphics |= AdventureGameCityLogic.LayerGraphics.LeftStraight;
			hUIElement.QueueRenderTexture(vector2, dungeonCrawlerLayerKit.GetStraightTexture(nPlatzType), (int)nLayer, adventureGameRenderMode);
			this.SafeSetHotSpotState(AdventureGameCityLogic.PlatzHotSpots.GetStraight(platzHotSpots, nLayer, true), true);
		}
		if ((nMovementDirections & AdventureGameCityLogic.Directions.Right) != AdventureGameCityLogic.Directions.None)
		{
			layerGraphics |= AdventureGameCityLogic.LayerGraphics.RightTurn;
			hUIElement.QueueRenderTexture(vector3, dungeonCrawlerLayerKit.turn, (int)nLayer, adventureGameRenderMode2);
		}
		else
		{
			layerGraphics |= AdventureGameCityLogic.LayerGraphics.RightStraight;
			hUIElement.QueueRenderTexture(vector3, dungeonCrawlerLayerKit.GetStraightTexture(nPlatzType), (int)nLayer, adventureGameRenderMode2);
			this.SafeSetHotSpotState(AdventureGameCityLogic.PlatzHotSpots.GetStraight(platzHotSpots, nLayer, false), true);
		}
		bool flag = false;
		if ((nMovementDirections & AdventureGameCityLogic.Directions.Forward) != AdventureGameCityLogic.Directions.None)
		{
			AdventureGameCityLogic.PlatzType platzType = (AdventureGameCityLogic.PlatzType)Mathf.Max((int)nPlatzType, (int)nNextTilePlatzType);
			layerGraphics |= AdventureGameCityLogic.LayerGraphics.MoveForward;
			Texture2D texture2D2 = dungeonCrawlerLayerKit.GetForwardTexture(platzType);
			flag = texture2D2 != dungeonCrawlerLayerKit.moveForward;
			AdventureGameCityLogic.PlatzHotSpots platzHotSpots2 = null;
			if (platzType != AdventureGameCityLogic.PlatzType.Generic)
			{
				if (platzType == AdventureGameCityLogic.PlatzType.Bank)
				{
					platzHotSpots2 = this.bankPlatzHotspots;
				}
			}
			else
			{
				platzHotSpots2 = this.genericPlatzHotspots;
			}
			if (nLayer == AdventureGameCityLogic.KitLayer.Near && nMovementDirections == AdventureGameCityLogic.Directions.Forward && nPlatzType != AdventureGameCityLogic.PlatzType.None)
			{
				flag = true;
				texture2D2 = dungeonCrawlerLayerKit.moveForward;
				platzHotSpots2 = null;
			}
			hUIElement.QueueRenderTexture(this.m_vCanvasRenderCenter, texture2D2, (int)nLayer, adventureGameRenderMode);
			this.SafeSetHotSpotState(AdventureGameCityLogic.PlatzHotSpots.GetForward(platzHotSpots2, nLayer, true), true);
			this.SafeSetHotSpotState(AdventureGameCityLogic.PlatzHotSpots.GetForward(platzHotSpots2, nLayer, false), true);
		}
		if ((nMovementDirections & AdventureGameCityLogic.Directions.Forward) != AdventureGameCityLogic.Directions.None)
		{
			if ((nMovementDirections & AdventureGameCityLogic.Directions.Left) != AdventureGameCityLogic.Directions.None)
			{
				hUIElement.QueueRenderTexture(vector2, dungeonCrawlerLayerKit.cornerOuter, (int)nLayer, adventureGameRenderMode);
			}
			if ((nMovementDirections & AdventureGameCityLogic.Directions.Right) != AdventureGameCityLogic.Directions.None)
			{
				hUIElement.QueueRenderTexture(vector3, dungeonCrawlerLayerKit.cornerOuter, (int)nLayer, adventureGameRenderMode2);
			}
		}
		if (nMovementDirections == AdventureGameCityLogic.Directions.Left)
		{
			hUIElement.QueueRenderTexture(this.m_vCanvasRenderCenter, dungeonCrawlerLayerKit.wall, (int)nLayer, adventureGameRenderMode);
			hUIElement.QueueRenderTexture(vector3, dungeonCrawlerLayerKit.cornerInner, (int)nLayer, adventureGameRenderMode2);
		}
		else if (nMovementDirections == AdventureGameCityLogic.Directions.Right)
		{
			hUIElement.QueueRenderTexture(this.m_vCanvasRenderCenter, dungeonCrawlerLayerKit.wall, (int)nLayer, adventureGameRenderMode);
			hUIElement.QueueRenderTexture(vector2, dungeonCrawlerLayerKit.cornerInner, (int)nLayer, adventureGameRenderMode);
		}
		else if (nMovementDirections == (AdventureGameCityLogic.Directions)3)
		{
			hUIElement.QueueRenderTexture(this.m_vCanvasRenderCenter, dungeonCrawlerLayerKit.wall, (int)nLayer, adventureGameRenderMode);
		}
		if (!flag)
		{
			int num;
			int num2;
			int num3;
			AdventureGameCityLogic.GetLeftRightSeed(nFacing, out num, out num2, out num3);
			if ((layerGraphics & AdventureGameCityLogic.LayerGraphics.MoveForward) != AdventureGameCityLogic.LayerGraphics.None)
			{
				this.DrawDecoration(layerGraphics, hUIElement, vector2, nLayer, true, this.GetDecoration(this.m_vSeedPosition, num, AdventureGameCityLogic.DecorationType.BottomLayer));
				this.DrawDecoration(layerGraphics, hUIElement, vector3, nLayer, false, this.GetDecoration(this.m_vSeedPosition, num3, AdventureGameCityLogic.DecorationType.BottomLayer));
				this.DrawDecoration(layerGraphics, hUIElement, vector2, nLayer, true, this.GetDecoration(this.m_vSeedPosition, num, AdventureGameCityLogic.DecorationType.MiddleLayer));
				this.DrawDecoration(layerGraphics, hUIElement, vector3, nLayer, false, this.GetDecoration(this.m_vSeedPosition, num3, AdventureGameCityLogic.DecorationType.MiddleLayer));
				this.DrawDecoration(layerGraphics, hUIElement, vector2, nLayer, true, this.GetDecoration(this.m_vSeedPosition, num, AdventureGameCityLogic.DecorationType.UpperLayer));
				this.DrawDecoration(layerGraphics, hUIElement, vector3, nLayer, false, this.GetDecoration(this.m_vSeedPosition, num3, AdventureGameCityLogic.DecorationType.UpperLayer));
				return;
			}
			this.DrawDecorationWall(hUIElement, hUIElement.GetImageCenterPos(), nLayer, this.GetDecoration(this.m_vSeedPosition, num2, AdventureGameCityLogic.DecorationType.BottomLayer));
			this.DrawDecorationWall(hUIElement, hUIElement.GetImageCenterPos(), nLayer, this.GetDecoration(this.m_vSeedPosition, num2, AdventureGameCityLogic.DecorationType.MiddleLayer));
			this.DrawDecorationWall(hUIElement, hUIElement.GetImageCenterPos(), nLayer, this.GetDecoration(this.m_vSeedPosition, num2, AdventureGameCityLogic.DecorationType.UpperLayer));
		}
	}

	// Token: 0x060008CD RID: 2253 RVA: 0x0003D390 File Offset: 0x0003B590
	private static void GetLeftRightSeed(AdventureGameCityLogic.Facing nFacing, out int nLeftSeed, out int nForwardSeed, out int nRightSeed)
	{
		int num = 894424692;
		int num2 = 1031239924;
		int num3 = 893617780;
		int num4 = 1037301364;
		nForwardSeed = num;
		nLeftSeed = num3;
		nRightSeed = num4;
		switch (nFacing)
		{
		case AdventureGameCityLogic.Facing.East:
			nForwardSeed = num4;
			nLeftSeed = num;
			nRightSeed = num2;
			return;
		case AdventureGameCityLogic.Facing.West:
			nForwardSeed = num3;
			nLeftSeed = num2;
			nRightSeed = num;
			return;
		case AdventureGameCityLogic.Facing.South:
			nForwardSeed = num2;
			nLeftSeed = num4;
			nRightSeed = num3;
			return;
		default:
			return;
		}
	}

	// Token: 0x060008CE RID: 2254 RVA: 0x0003D3F0 File Offset: 0x0003B5F0
	private void DrawDecorationWall(UIElement_AdventureGame hUIElement, Vector3 vImagePosition, AdventureGameCityLogic.KitLayer nLayer, AdventureGameCityLogic.Decoration hDecoration)
	{
		if (hDecoration == null)
		{
			return;
		}
		Texture2D texture2D = hDecoration.wall;
		if (nLayer != AdventureGameCityLogic.KitLayer.Far)
		{
			if (nLayer == AdventureGameCityLogic.KitLayer.Middle)
			{
				texture2D = hDecoration.wallMiddle;
			}
		}
		else
		{
			texture2D = hDecoration.wallFar;
		}
		if (texture2D == null)
		{
			return;
		}
		switch (nLayer)
		{
		case AdventureGameCityLogic.KitLayer.Far:
			this.SafeSetHotSpotState(hDecoration.inspectWallFar, true);
			this.SafeSetHotSpotState(hDecoration.inspectWallFar02, true);
			break;
		case AdventureGameCityLogic.KitLayer.Middle:
			this.SafeSetHotSpotState(hDecoration.inspectWallMiddle, true);
			break;
		case AdventureGameCityLogic.KitLayer.Near:
			this.SafeSetHotSpotState(hDecoration.inspectWall, true);
			break;
		}
		hUIElement.QueueRenderTexture(vImagePosition, texture2D, (int)nLayer, AdventureGameRenderMode.None);
	}

	// Token: 0x060008CF RID: 2255 RVA: 0x0003D490 File Offset: 0x0003B690
	private void DrawDecoration(AdventureGameCityLogic.LayerGraphics nLayerGraphics, UIElement_AdventureGame hUIElement, Vector3 vImagePosition, AdventureGameCityLogic.KitLayer nLayer, bool bLeft, AdventureGameCityLogic.Decoration hDecoration)
	{
		if (hDecoration == null || hDecoration.straight == null)
		{
			return;
		}
		Texture2D texture2D = hDecoration.straight;
		AdventureGameHotSpot adventureGameHotSpot = (bLeft ? hDecoration.inspectStraightLeft : hDecoration.inspectStraightRight);
		AdventureGameHotSpot adventureGameHotSpot2 = (bLeft ? hDecoration.inspectStraightLeftMiddle : hDecoration.inspectStraightRightMiddle);
		AdventureGameHotSpot adventureGameHotSpot3 = (bLeft ? hDecoration.inspectStraightLeftFar : hDecoration.inspectStraightRightFar);
		if (hDecoration.turn != null && ((bLeft && (nLayerGraphics & AdventureGameCityLogic.LayerGraphics.LeftTurn) != AdventureGameCityLogic.LayerGraphics.None) || (!bLeft && (nLayerGraphics & AdventureGameCityLogic.LayerGraphics.RightTurn) != AdventureGameCityLogic.LayerGraphics.None)))
		{
			texture2D = hDecoration.turn;
			adventureGameHotSpot = (bLeft ? hDecoration.inspectTurnLeft : hDecoration.inspectTurnRight);
			adventureGameHotSpot2 = (bLeft ? hDecoration.inspectTurnLeftMiddle : hDecoration.inspectTurnRightMiddle);
			adventureGameHotSpot3 = (bLeft ? hDecoration.inspectTurnLeftFar : hDecoration.inspectTurnRightFar);
		}
		Rect rect = new Rect(0f, 0f, 100f, 100f);
		AdventureGameRenderMode adventureGameRenderMode = AdventureGameRenderMode.None;
		AdventureGameRenderMode adventureGameRenderMode2 = AdventureGameRenderMode.FlipX;
		if (nLayer == AdventureGameCityLogic.KitLayer.Far && this.fogWidth > 0)
		{
			adventureGameRenderMode |= AdventureGameRenderMode.UseFog;
			adventureGameRenderMode2 |= AdventureGameRenderMode.UseFog;
		}
		switch (nLayer)
		{
		case AdventureGameCityLogic.KitLayer.Far:
			rect.xMin = (float)(this.middleLayerEnd + 1);
			rect.xMax = 100f;
			this.SafeSetHotSpotState(adventureGameHotSpot3, true);
			break;
		case AdventureGameCityLogic.KitLayer.Middle:
			rect.xMin = (float)(this.nearLayerEnd + 1);
			rect.xMax = (float)this.middleLayerEnd;
			this.SafeSetHotSpotState(adventureGameHotSpot2, true);
			break;
		case AdventureGameCityLogic.KitLayer.Near:
			rect.xMax = (float)this.nearLayerEnd;
			this.SafeSetHotSpotState(adventureGameHotSpot, true);
			break;
		}
		if (bLeft)
		{
			hUIElement.QueueRenderTexture(vImagePosition, texture2D, (int)nLayer, adventureGameRenderMode, rect);
			return;
		}
		hUIElement.QueueRenderTexture(vImagePosition, texture2D, (int)nLayer, adventureGameRenderMode2, rect);
	}

	// Token: 0x060008D0 RID: 2256 RVA: 0x0003D63C File Offset: 0x0003B83C
	public override void OnHotspotEventCallback(AdventureGameHotSpot hHotSpot, AdventureGameHotSpot.State hActiveState, ref bool bNeedsReprocess)
	{
		AdventureGameScene adventureGameScene = null;
		Vector2Int vector2Int;
		Vector2Int vector2Int2;
		this.DetermineLeftRightForward(out vector2Int, out vector2Int2);
		bool flag = false;
		Vector2Int vector2Int3 = this.m_vPosition;
		TransitionSettings transitionSettings = null;
		if (AdventureGameCityLogic.IsHotSpotInArray(hHotSpot, this.goLeftHotSpots))
		{
			transitionSettings = this.turnLeftTransition;
			this.m_vPreviousPosition = this.m_vPosition - vector2Int;
			flag = true;
		}
		else if (AdventureGameCityLogic.IsHotSpotInArray(hHotSpot, this.goRightHotSpots))
		{
			transitionSettings = this.turnRightTransition;
			this.m_vPreviousPosition = this.m_vPosition + vector2Int;
			flag = true;
		}
		else if (AdventureGameCityLogic.IsHotSpotInArray(hHotSpot, this.goForwardHotSpots))
		{
			transitionSettings = this.walkTransition;
			vector2Int3 += vector2Int2;
		}
		AdventureGameHotSpot adventureGameHotSpot = null;
		if (this.m_vPosition != vector2Int3 || flag)
		{
			if (!flag)
			{
				this.m_vPreviousPosition = this.m_vPosition;
			}
			this.m_vPosition = vector2Int3;
			this.DetermineLeftRightForward(out vector2Int, out vector2Int2);
			bool flag2 = this.CanMove(this.m_nActiveMap, this.m_vPosition, vector2Int);
			bool flag3 = this.CanMove(this.m_nActiveMap, this.m_vPosition, -vector2Int);
			bool flag4 = this.CanMove(this.m_nActiveMap, this.m_vPosition, vector2Int2);
			adventureGameScene = this.dynamicStreetScene;
			AdventureGameCityLogic.PlatzType platzType = this.GetPlatzType(this.m_vPosition);
			bool flag5 = flag2 || flag3 || flag4;
			bool flag6 = this.m_vBankPlatzPos == this.m_vPosition && !flag5;
			bool flag7 = this.m_vFinanzPlatzPos == this.m_vPosition && !flag5;
			bool flag8 = this.m_vTargetPos == this.m_vPosition && !flag5;
			bool flag9 = platzType == AdventureGameCityLogic.PlatzType.Bank && !flag5;
			bool flag10 = platzType == AdventureGameCityLogic.PlatzType.Generic && !flag5;
			this.m_hAdventureGameLogic.SetHotSpotState(this.dollarPickup01, flag6);
			this.m_hAdventureGameLogic.SetHotSpotState(this.dollarPickup02, flag7);
			this.m_hAdventureGameLogic.SetCondition(this.reachedAugenplatz, flag8);
			this.m_hAdventureGameLogic.SetCondition(this.reachedBankplatz, flag9);
			this.m_hAdventureGameLogic.SetCondition(this.reachedPlatz, flag10);
			this.m_hAdventureGameLogic.SetCondition(this.parkingMeters, flag10 || flag8);
			if (!this.m_bHasReachedAugenplatz && flag8)
			{
				this.m_bHasReachedAugenplatz = true;
				adventureGameHotSpot = this.augenplatzIntro;
			}
		}
		AdventureGameHotSpot adventureGameHotSpot2;
		if (adventureGameScene != null)
		{
			TransitionSettings transitionSettings2 = ((transitionSettings != null) ? transitionSettings : this.m_hAdventureGameLogic.config.changeSceneTransition);
			if (transitionSettings2 != null)
			{
				SGFW.GameLogic.LevelLogic.SetGameViewTransition(transitionSettings2, FuzzyTransition.TransitionType.Interact, 0f);
			}
			this.m_hAdventureGameLogic.SetCurrentScene(adventureGameScene, true);
		}
		else if (hHotSpot.transform.parent.TryGetComponent<AdventureGameHotSpot>(out adventureGameHotSpot2))
		{
			int num = -1;
			if (adventureGameHotSpot2.additionalStates.Count > 0)
			{
				adventureGameHotSpot2.m_nRuntimeInteger = SGHelpers.GetNextRandomIndexNoRepeat(adventureGameHotSpot2.m_nRuntimeInteger + 1, adventureGameHotSpot2.additionalStates.Count + 1) - 1;
				num = adventureGameHotSpot2.m_nRuntimeInteger;
			}
			if (num == -1)
			{
				this.m_hAdventureGameLogic.GotoInspectHotSpot(adventureGameHotSpot2, adventureGameHotSpot2.defaultState);
			}
			else
			{
				this.m_hAdventureGameLogic.GotoInspectHotSpot(adventureGameHotSpot2, adventureGameHotSpot2.additionalStates[num]);
			}
			bNeedsReprocess = true;
		}
		if (adventureGameHotSpot != null)
		{
			this.m_hAdventureGameLogic.GotoInspectHotSpot(adventureGameHotSpot, adventureGameHotSpot.defaultState);
			bNeedsReprocess = true;
		}
	}

	// Token: 0x060008D1 RID: 2257 RVA: 0x0003D984 File Offset: 0x0003BB84
	public Vector3 GetMapPosition(Vector2Int vTile)
	{
		int num = (156 - AdventureGameCityLogic.mapTextureSize.x) / 2;
		int num2 = (84 - AdventureGameCityLogic.mapTextureSize.y) / 2;
		return AdventureGameCityLogic.GetMapPosition(vTile, num, num2);
	}

	// Token: 0x060008D2 RID: 2258 RVA: 0x0003D9C4 File Offset: 0x0003BBC4
	public static Vector3 GetMapPosition(Vector2Int vTile, int nPixelOffsetX, int nPixelOffsetY)
	{
		Vector3 zero = Vector3.zero;
		zero.x = (float)(vTile.x * 12 - nPixelOffsetX + 6);
		zero.y = (float)((7 - vTile.y) * 12 - nPixelOffsetY - 6);
		return new Vector3(-88f + zero.x, 59f - zero.y);
	}

	// Token: 0x060008D3 RID: 2259 RVA: 0x0003DA24 File Offset: 0x0003BC24
	private Rect GetTileRect(Vector2Int vTile)
	{
		return new Rect(0f, 0f, 12f, 12f)
		{
			center = this.GetMapPosition(vTile)
		};
	}

	// Token: 0x060008D4 RID: 2260 RVA: 0x0003DA60 File Offset: 0x0003BC60
	public override bool IsInHotspotCustom(Vector2 vCursorPos, Vector3 vCursorPosWorld, AdventureGameHotSpot hHotSpot)
	{
		if (hHotSpot == this.augenplatz)
		{
			return this.m_targetRect.Contains(vCursorPosWorld);
		}
		int i = 0;
		int count = this.m_hRandomPlatzes.Count;
		while (i < count)
		{
			if (this.m_hRandomPlatzes[i].m_hHotSpot == hHotSpot)
			{
				return this.m_hRandomPlatzes[i].m_rect.Contains(vCursorPosWorld);
			}
			i++;
		}
		return base.IsInHotspotCustom(vCursorPos, vCursorPosWorld, hHotSpot);
	}

	// Token: 0x04000952 RID: 2386
	private const int MAP_CORNER_POSITION_X = -88;

	// Token: 0x04000953 RID: 2387
	private const int MAP_CORNER_POSITION_Y = 59;

	// Token: 0x04000954 RID: 2388
	private const int TILE_SIZE = 12;

	// Token: 0x04000955 RID: 2389
	private static readonly Vector2Int mapTextureSize = new Vector2Int(156, 84);

	// Token: 0x04000956 RID: 2390
	public AdventureGameScene mapScene;

	// Token: 0x04000957 RID: 2391
	public AdventureGameScene dynamicStreetScene;

	// Token: 0x04000958 RID: 2392
	public Texture2D mapMarkerNorth;

	// Token: 0x04000959 RID: 2393
	public Texture2D mapMarkerEast;

	// Token: 0x0400095A RID: 2394
	public Texture2D mapMarkerCar;

	// Token: 0x0400095B RID: 2395
	public AudioPreset mapBlinkAudio;

	// Token: 0x0400095C RID: 2396
	private float m_fMapBlinkTime;

	// Token: 0x0400095D RID: 2397
	private bool m_bShowMapIcons;

	// Token: 0x0400095E RID: 2398
	[Header("Transitions")]
	public TransitionSettings walkTransition;

	// Token: 0x0400095F RID: 2399
	public TransitionSettings turnLeftTransition;

	// Token: 0x04000960 RID: 2400
	public TransitionSettings turnRightTransition;

	// Token: 0x04000961 RID: 2401
	[Header("Hotspots")]
	public AdventureGameHotSpot[] goLeftHotSpots = new AdventureGameHotSpot[3];

	// Token: 0x04000962 RID: 2402
	public AdventureGameHotSpot[] goRightHotSpots = new AdventureGameHotSpot[3];

	// Token: 0x04000963 RID: 2403
	public AdventureGameHotSpot[] goForwardHotSpots = new AdventureGameHotSpot[3];

	// Token: 0x04000964 RID: 2404
	public AdventureGameHotSpot clueHotSpot;

	// Token: 0x04000965 RID: 2405
	public AdventureGameHotSpot augenplatzIntro;

	// Token: 0x04000966 RID: 2406
	public AdventureGameHotSpot dollarPickup01;

	// Token: 0x04000967 RID: 2407
	public AdventureGameHotSpot dollarPickup02;

	// Token: 0x04000968 RID: 2408
	public AdventureGameCityLogic.PlatzHotSpots bankPlatzHotspots = new AdventureGameCityLogic.PlatzHotSpots();

	// Token: 0x04000969 RID: 2409
	public AdventureGameCityLogic.PlatzHotSpots genericPlatzHotspots = new AdventureGameCityLogic.PlatzHotSpots();

	// Token: 0x0400096A RID: 2410
	[Header("Conditions")]
	public AdventureGameCondition goLeftCondition;

	// Token: 0x0400096B RID: 2411
	public AdventureGameCondition goForwardCondition;

	// Token: 0x0400096C RID: 2412
	public AdventureGameCondition goRightCondition;

	// Token: 0x0400096D RID: 2413
	public AdventureGameCondition goBackCondition;

	// Token: 0x0400096E RID: 2414
	public AdventureGameCondition facingWestCondition;

	// Token: 0x0400096F RID: 2415
	public AdventureGameCondition facingNorthCondition;

	// Token: 0x04000970 RID: 2416
	public AdventureGameCondition facingEastCondition;

	// Token: 0x04000971 RID: 2417
	public AdventureGameCondition facingSouthCondition;

	// Token: 0x04000972 RID: 2418
	public AdventureGameCondition reachedAugenplatz;

	// Token: 0x04000973 RID: 2419
	public AdventureGameCondition reachedBankplatz;

	// Token: 0x04000974 RID: 2420
	public AdventureGameCondition reachedPlatz;

	// Token: 0x04000975 RID: 2421
	public AdventureGameCondition parkingMeters;

	// Token: 0x04000976 RID: 2422
	public float mapMarkersBlinkFrequency = 4f;

	// Token: 0x04000977 RID: 2423
	private const int NUM_MAPS = 3;

	// Token: 0x04000978 RID: 2424
	[Header("Maps")]
	public AdventureGameCityLogic.Map map01 = new AdventureGameCityLogic.Map();

	// Token: 0x04000979 RID: 2425
	public AdventureGameCityLogic.Map map02 = new AdventureGameCityLogic.Map();

	// Token: 0x0400097A RID: 2426
	public AdventureGameCityLogic.Map map03 = new AdventureGameCityLogic.Map();

	// Token: 0x0400097B RID: 2427
	[Header("Map Hotspots")]
	public AdventureGameHotSpot augenplatz;

	// Token: 0x0400097C RID: 2428
	public AdventureGameHotSpot bankplatz;

	// Token: 0x0400097D RID: 2429
	public AdventureGameHotSpot finanzplatz;

	// Token: 0x0400097E RID: 2430
	public Transform randomPlatzParent;

	// Token: 0x0400097F RID: 2431
	public int fogWidth = 24;

	// Token: 0x04000980 RID: 2432
	[NonSerialized]
	public int fogHeight = 24;

	// Token: 0x04000981 RID: 2433
	public int nearLayerEnd = 64;

	// Token: 0x04000982 RID: 2434
	public int middleLayerEnd = 88;

	// Token: 0x04000983 RID: 2435
	[Header("Dungeon Crawler Kits")]
	public AdventureGameCityLogic.DungeonCrawlerLayerKit layerFar = new AdventureGameCityLogic.DungeonCrawlerLayerKit();

	// Token: 0x04000984 RID: 2436
	public AdventureGameCityLogic.DungeonCrawlerLayerKit layerMiddle = new AdventureGameCityLogic.DungeonCrawlerLayerKit();

	// Token: 0x04000985 RID: 2437
	public AdventureGameCityLogic.DungeonCrawlerLayerKit layerNear = new AdventureGameCityLogic.DungeonCrawlerLayerKit();

	// Token: 0x04000986 RID: 2438
	[Header("Platz Kit Overrides")]
	public Texture2D platzFaceLeftRightTexture;

	// Token: 0x04000987 RID: 2439
	public Texture2D bankPlatzFaceLeftRightTexture;

	// Token: 0x04000988 RID: 2440
	public Texture2D carSceneFar;

	// Token: 0x04000989 RID: 2441
	public Texture2D carSceneMiddle;

	// Token: 0x0400098A RID: 2442
	[Header("Decoration")]
	public List<AdventureGameCityLogic.Decoration> decorations = new List<AdventureGameCityLogic.Decoration>();

	// Token: 0x0400098B RID: 2443
	[Header("Decoration Random Text Hotspots")]
	public AdventureGameHotSpot windowsTexts;

	// Token: 0x0400098C RID: 2444
	public AdventureGameHotSpot doorTexts;

	// Token: 0x0400098D RID: 2445
	private int m_nActiveMap;

	// Token: 0x0400098E RID: 2446
	private bool m_bHasReachedAugenplatz;

	// Token: 0x0400098F RID: 2447
	private Vector2Int m_vPosition = new Vector2Int(0, 0);

	// Token: 0x04000990 RID: 2448
	private Vector2Int m_vPreviousPosition = new Vector2Int(0, 0);

	// Token: 0x04000991 RID: 2449
	private int m_nBaseSeed = 1695974648;

	// Token: 0x04000992 RID: 2450
	private float m_fBackgroundLoopVolumeScaler = 1f;

	// Token: 0x04000993 RID: 2451
	private static List<AdventureGameCityLogic.Decoration> m_hTempDecorations = new List<AdventureGameCityLogic.Decoration>(16);

	// Token: 0x04000994 RID: 2452
	private List<AdventureGameCityLogic.RandomPlatz> m_hRandomPlatzes = new List<AdventureGameCityLogic.RandomPlatz>(16);

	// Token: 0x04000995 RID: 2453
	private Vector2Int m_vTargetPos;

	// Token: 0x04000996 RID: 2454
	private Rect m_targetRect;

	// Token: 0x04000997 RID: 2455
	private Vector2Int m_vBankPlatzPos;

	// Token: 0x04000998 RID: 2456
	private Vector2Int m_vFinanzPlatzPos;

	// Token: 0x04000999 RID: 2457
	private static List<AdventureGameHotSpot> l_hTempHotSpotList = new List<AdventureGameHotSpot>(64);

	// Token: 0x0400099A RID: 2458
	private Vector2Int m_vSeedPosition = Vector2Int.zero;

	// Token: 0x0400099B RID: 2459
	private Vector3 m_vCanvasRenderCenter;

	// Token: 0x020002B4 RID: 692
	public enum Directions
	{
		// Token: 0x0400237C RID: 9084
		None,
		// Token: 0x0400237D RID: 9085
		Left,
		// Token: 0x0400237E RID: 9086
		Right,
		// Token: 0x0400237F RID: 9087
		Forward = 4,
		// Token: 0x04002380 RID: 9088
		Backward = 8
	}

	// Token: 0x020002B5 RID: 693
	public enum KitLayer
	{
		// Token: 0x04002382 RID: 9090
		Near = -1,
		// Token: 0x04002383 RID: 9091
		Middle = -2,
		// Token: 0x04002384 RID: 9092
		Far = -3
	}

	// Token: 0x020002B6 RID: 694
	public enum DecorationType
	{
		// Token: 0x04002386 RID: 9094
		None,
		// Token: 0x04002387 RID: 9095
		BottomLayer,
		// Token: 0x04002388 RID: 9096
		MiddleLayer,
		// Token: 0x04002389 RID: 9097
		UpperLayer
	}

	// Token: 0x020002B7 RID: 695
	public enum Facing
	{
		// Token: 0x0400238B RID: 9099
		North,
		// Token: 0x0400238C RID: 9100
		East,
		// Token: 0x0400238D RID: 9101
		West,
		// Token: 0x0400238E RID: 9102
		South
	}

	// Token: 0x020002B8 RID: 696
	[Serializable]
	public class DungeonCrawlerLayerKit
	{
		// Token: 0x06001C97 RID: 7319 RVA: 0x000E8678 File Offset: 0x000E6878
		public Texture2D GetStraightTexture(AdventureGameCityLogic.PlatzType nPlatsType)
		{
			if (nPlatsType != AdventureGameCityLogic.PlatzType.Generic)
			{
				if (nPlatsType != AdventureGameCityLogic.PlatzType.Bank)
				{
					return this.straight;
				}
				if (!(this.straightBankPlatz != null))
				{
					return this.straight;
				}
				return this.straightBankPlatz;
			}
			else
			{
				if (!(this.straightPlatz != null))
				{
					return this.straight;
				}
				return this.straightPlatz;
			}
		}

		// Token: 0x06001C98 RID: 7320 RVA: 0x000E86D0 File Offset: 0x000E68D0
		public Texture2D GetForwardTexture(AdventureGameCityLogic.PlatzType nPlatsType)
		{
			if (nPlatsType != AdventureGameCityLogic.PlatzType.Generic)
			{
				if (nPlatsType != AdventureGameCityLogic.PlatzType.Bank)
				{
					return this.moveForward;
				}
				if (!(this.moveForwardBankPlatz != null))
				{
					return this.moveForward;
				}
				return this.moveForwardBankPlatz;
			}
			else
			{
				if (!(this.moveForwardPlatz != null))
				{
					return this.moveForward;
				}
				return this.moveForwardPlatz;
			}
		}

		// Token: 0x06001C99 RID: 7321 RVA: 0x000E8728 File Offset: 0x000E6928
		public Texture2D GetDeadEndTexture(AdventureGameCityLogic.PlatzType nPlatsType)
		{
			if (nPlatsType != AdventureGameCityLogic.PlatzType.Generic)
			{
				if (nPlatsType != AdventureGameCityLogic.PlatzType.Bank)
				{
					return this.deadend;
				}
				if (!(this.deadendBankPlatz != null))
				{
					return this.deadend;
				}
				return this.deadendBankPlatz;
			}
			else
			{
				if (!(this.deadendPlatz != null))
				{
					return this.deadend;
				}
				return this.deadendPlatz;
			}
		}

		// Token: 0x0400238F RID: 9103
		public Texture2D turn;

		// Token: 0x04002390 RID: 9104
		public Texture2D straight;

		// Token: 0x04002391 RID: 9105
		public Texture2D cornerInner;

		// Token: 0x04002392 RID: 9106
		public Texture2D cornerOuter;

		// Token: 0x04002393 RID: 9107
		public Texture2D moveForward;

		// Token: 0x04002394 RID: 9108
		public Texture2D deadend;

		// Token: 0x04002395 RID: 9109
		public Texture2D wall;

		// Token: 0x04002396 RID: 9110
		public Texture2D straightPlatz;

		// Token: 0x04002397 RID: 9111
		public Texture2D straightBankPlatz;

		// Token: 0x04002398 RID: 9112
		public Texture2D moveForwardPlatz;

		// Token: 0x04002399 RID: 9113
		public Texture2D moveForwardBankPlatz;

		// Token: 0x0400239A RID: 9114
		public Texture2D deadendPlatz;

		// Token: 0x0400239B RID: 9115
		public Texture2D deadendBankPlatz;
	}

	// Token: 0x020002B9 RID: 697
	[Serializable]
	public class PlatzHotSpots
	{
		// Token: 0x06001C9B RID: 7323 RVA: 0x000E8785 File Offset: 0x000E6985
		public static AdventureGameHotSpot GetStraight(AdventureGameCityLogic.PlatzHotSpots hHotSpots, AdventureGameCityLogic.KitLayer nLayer, bool bLeft)
		{
			if (hHotSpots == null)
			{
				return null;
			}
			if (nLayer != AdventureGameCityLogic.KitLayer.Near)
			{
				return null;
			}
			if (!bLeft)
			{
				return hHotSpots.nearStraightRight;
			}
			return hHotSpots.nearStraightLeft;
		}

		// Token: 0x06001C9C RID: 7324 RVA: 0x000E87A2 File Offset: 0x000E69A2
		public static AdventureGameHotSpot GetForward(AdventureGameCityLogic.PlatzHotSpots hHotSpots, AdventureGameCityLogic.KitLayer nLayer, bool bLeft)
		{
			if (hHotSpots == null)
			{
				return null;
			}
			if (nLayer == AdventureGameCityLogic.KitLayer.Middle)
			{
				return hHotSpots.middleForward;
			}
			if (nLayer != AdventureGameCityLogic.KitLayer.Near)
			{
				return null;
			}
			if (!bLeft)
			{
				return hHotSpots.nearForwardRight;
			}
			return hHotSpots.nearForwardLeft;
		}

		// Token: 0x06001C9D RID: 7325 RVA: 0x000E87CD File Offset: 0x000E69CD
		public static AdventureGameHotSpot GetSide(AdventureGameCityLogic.PlatzHotSpots hHotSpots, AdventureGameCityLogic.KitLayer nLayer, bool bLeft)
		{
			if (hHotSpots == null)
			{
				return null;
			}
			if (nLayer != AdventureGameCityLogic.KitLayer.Near)
			{
				return null;
			}
			if (!bLeft)
			{
				return hHotSpots.sideRight;
			}
			return hHotSpots.sideLeft;
		}

		// Token: 0x06001C9E RID: 7326 RVA: 0x000E87EA File Offset: 0x000E69EA
		public static AdventureGameHotSpot GetDeadEnd(AdventureGameCityLogic.PlatzHotSpots hHotSpots, AdventureGameCityLogic.KitLayer nLayer)
		{
			if (hHotSpots == null)
			{
				return null;
			}
			if (nLayer == AdventureGameCityLogic.KitLayer.Far)
			{
				return hHotSpots.deadendFar;
			}
			if (nLayer == AdventureGameCityLogic.KitLayer.Middle)
			{
				return hHotSpots.deadendMiddle;
			}
			return null;
		}

		// Token: 0x0400239C RID: 9116
		public AdventureGameHotSpot deadendMiddle;

		// Token: 0x0400239D RID: 9117
		public AdventureGameHotSpot deadendFar;

		// Token: 0x0400239E RID: 9118
		public AdventureGameHotSpot nearForwardLeft;

		// Token: 0x0400239F RID: 9119
		public AdventureGameHotSpot nearForwardRight;

		// Token: 0x040023A0 RID: 9120
		public AdventureGameHotSpot middleForward;

		// Token: 0x040023A1 RID: 9121
		public AdventureGameHotSpot nearStraightLeft;

		// Token: 0x040023A2 RID: 9122
		public AdventureGameHotSpot nearStraightRight;

		// Token: 0x040023A3 RID: 9123
		public AdventureGameHotSpot sideLeft;

		// Token: 0x040023A4 RID: 9124
		public AdventureGameHotSpot sideRight;
	}

	// Token: 0x020002BA RID: 698
	[Serializable]
	public class Decoration
	{
		// Token: 0x040023A5 RID: 9125
		public AdventureGameCityLogic.DecorationType decorationType;

		// Token: 0x040023A6 RID: 9126
		public Texture2D straight;

		// Token: 0x040023A7 RID: 9127
		public AdventureGameHotSpot inspectStraightLeft;

		// Token: 0x040023A8 RID: 9128
		public AdventureGameHotSpot inspectStraightRight;

		// Token: 0x040023A9 RID: 9129
		public AdventureGameHotSpot inspectStraightLeftMiddle;

		// Token: 0x040023AA RID: 9130
		public AdventureGameHotSpot inspectStraightRightMiddle;

		// Token: 0x040023AB RID: 9131
		public AdventureGameHotSpot inspectStraightLeftFar;

		// Token: 0x040023AC RID: 9132
		public AdventureGameHotSpot inspectStraightRightFar;

		// Token: 0x040023AD RID: 9133
		public AdventureGameHotSpot inspectStraightLeftFar02;

		// Token: 0x040023AE RID: 9134
		public AdventureGameHotSpot inspectStraightRightFar02;

		// Token: 0x040023AF RID: 9135
		public Texture2D turn;

		// Token: 0x040023B0 RID: 9136
		public AdventureGameHotSpot inspectTurnLeft;

		// Token: 0x040023B1 RID: 9137
		public AdventureGameHotSpot inspectTurnRight;

		// Token: 0x040023B2 RID: 9138
		public AdventureGameHotSpot inspectTurnLeftMiddle;

		// Token: 0x040023B3 RID: 9139
		public AdventureGameHotSpot inspectTurnRightMiddle;

		// Token: 0x040023B4 RID: 9140
		public AdventureGameHotSpot inspectTurnLeftFar;

		// Token: 0x040023B5 RID: 9141
		public AdventureGameHotSpot inspectTurnRightFar;

		// Token: 0x040023B6 RID: 9142
		public AdventureGameHotSpot inspectTurnLeftFar02;

		// Token: 0x040023B7 RID: 9143
		public AdventureGameHotSpot inspectTurnRightFar02;

		// Token: 0x040023B8 RID: 9144
		public Texture2D wall;

		// Token: 0x040023B9 RID: 9145
		public AdventureGameHotSpot inspectWall;

		// Token: 0x040023BA RID: 9146
		public Texture2D wallMiddle;

		// Token: 0x040023BB RID: 9147
		public AdventureGameHotSpot inspectWallMiddle;

		// Token: 0x040023BC RID: 9148
		public Texture2D wallFar;

		// Token: 0x040023BD RID: 9149
		public AdventureGameHotSpot inspectWallFar;

		// Token: 0x040023BE RID: 9150
		public AdventureGameHotSpot inspectWallFar02;
	}

	// Token: 0x020002BB RID: 699
	[Serializable]
	public class Map
	{
		// Token: 0x06001CA1 RID: 7329 RVA: 0x000E881C File Offset: 0x000E6A1C
		public Map()
		{
			this.mapData = new bool[91];
			this.blockedDirections = new List<int>(16);
			this.startPos = new Vector2Int(0, 0);
			this.targetPositions = new Vector2Int[]
			{
				new Vector2Int(11, 7)
			};
		}

		// Token: 0x06001CA2 RID: 7330 RVA: 0x000E8874 File Offset: 0x000E6A74
		public bool IsPlatz(Vector2Int vPosition)
		{
			if (!this.HasRoad(vPosition))
			{
				return false;
			}
			int num = 0;
			if (this.CanMove(vPosition, Vector2Int.up))
			{
				num++;
			}
			if (this.CanMove(vPosition, Vector2Int.down))
			{
				num++;
			}
			if (this.CanMove(vPosition, Vector2Int.left))
			{
				num++;
			}
			if (this.CanMove(vPosition, Vector2Int.right))
			{
				num++;
			}
			return num == 1;
		}

		// Token: 0x06001CA3 RID: 7331 RVA: 0x000E88DC File Offset: 0x000E6ADC
		public bool CanMove(Vector2Int vPosition, Vector2Int vDirection)
		{
			if (!this.HasRoad(vPosition))
			{
				return false;
			}
			Vector2Int vector2Int = vPosition + vDirection;
			return this.HasRoad(vector2Int) && !this.HasMovementBlock(vPosition, vector2Int);
		}

		// Token: 0x06001CA4 RID: 7332 RVA: 0x000E8912 File Offset: 0x000E6B12
		public bool HasRoad(Vector2Int vPosition)
		{
			return this.HasRoad(vPosition.x, vPosition.y);
		}

		// Token: 0x06001CA5 RID: 7333 RVA: 0x000E8928 File Offset: 0x000E6B28
		public bool HasRoad(int nX, int nY)
		{
			return nX >= 0 && nX < 13 && nY >= 0 && nY < 7 && this.mapData[nX + nY * 13];
		}

		// Token: 0x06001CA6 RID: 7334 RVA: 0x000E894C File Offset: 0x000E6B4C
		public bool HasMovementBlock(Vector2Int vA, Vector2Int vB)
		{
			if (vA.x < 0 || vA.x >= 13 || vA.y < 0 || vA.y >= 7)
			{
				return true;
			}
			if (vB.x < 0 || vB.x >= 13 || vB.y < 0 || vB.y >= 7)
			{
				return true;
			}
			int blockedDirectionMask = AdventureGameCityLogic.Map.GetBlockedDirectionMask(vA, vB);
			int i = 0;
			int count = this.blockedDirections.Count;
			while (i < count)
			{
				if (this.blockedDirections[i] == blockedDirectionMask)
				{
					return true;
				}
				i++;
			}
			return false;
		}

		// Token: 0x06001CA7 RID: 7335 RVA: 0x000E89E4 File Offset: 0x000E6BE4
		public static int GetBlockedDirectionMask(Vector2Int vA, Vector2Int vB)
		{
			int num = vA.x + vA.y * 13;
			int num2 = vB.x + vB.y * 13;
			if (num > num2)
			{
				SGHelpers.Swap<int>(ref num, ref num2);
			}
			return (num << 16) | num2;
		}

		// Token: 0x040023BF RID: 9151
		public const int WIDTH = 13;

		// Token: 0x040023C0 RID: 9152
		public const int HEIGHT = 7;

		// Token: 0x040023C1 RID: 9153
		public Vector2Int startPos;

		// Token: 0x040023C2 RID: 9154
		public Vector2Int[] targetPositions;

		// Token: 0x040023C3 RID: 9155
		public bool[] mapData;

		// Token: 0x040023C4 RID: 9156
		public List<int> blockedDirections;

		// Token: 0x040023C5 RID: 9157
		public AdventureGameCondition condition;
	}

	// Token: 0x020002BC RID: 700
	private struct RandomPlatz
	{
		// Token: 0x06001CA8 RID: 7336 RVA: 0x000E8A2A File Offset: 0x000E6C2A
		public RandomPlatz(AdventureGameHotSpot hHotSpot, Vector2Int vPosition, Rect rect)
		{
			this.m_hHotSpot = hHotSpot;
			this.m_vPosition = vPosition;
			this.m_rect = rect;
		}

		// Token: 0x040023C6 RID: 9158
		public AdventureGameHotSpot m_hHotSpot;

		// Token: 0x040023C7 RID: 9159
		public Vector2Int m_vPosition;

		// Token: 0x040023C8 RID: 9160
		public Rect m_rect;
	}

	// Token: 0x020002BD RID: 701
	public enum PlatzType
	{
		// Token: 0x040023CA RID: 9162
		None,
		// Token: 0x040023CB RID: 9163
		Generic,
		// Token: 0x040023CC RID: 9164
		Bank
	}

	// Token: 0x020002BE RID: 702
	private enum LayerGraphics
	{
		// Token: 0x040023CE RID: 9166
		None,
		// Token: 0x040023CF RID: 9167
		LeftStraight,
		// Token: 0x040023D0 RID: 9168
		LeftTurn,
		// Token: 0x040023D1 RID: 9169
		RightStraight = 4,
		// Token: 0x040023D2 RID: 9170
		RightTurn = 8,
		// Token: 0x040023D3 RID: 9171
		MoveForward = 16,
		// Token: 0x040023D4 RID: 9172
		Deadend = 32,
		// Token: 0x040023D5 RID: 9173
		Wall = 64,
		// Token: 0x040023D6 RID: 9174
		LeftStraightForward = 17,
		// Token: 0x040023D7 RID: 9175
		RightStraightForward = 20
	}
}
