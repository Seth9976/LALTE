using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x020001AA RID: 426
public class IloMiloLogic : MonoBehaviour
{
	// Token: 0x17000058 RID: 88
	// (get) Token: 0x060015C6 RID: 5574 RVA: 0x000BA70B File Offset: 0x000B890B
	private float GRID_Y
	{
		get
		{
			return (float)(-(float)this.GameScript.gameConfig.ingameGridY);
		}
	}

	// Token: 0x060015C7 RID: 5575 RVA: 0x000BA71F File Offset: 0x000B891F
	private string GetCachedScoreString()
	{
		if (this.m_nCachedScoreNumber == this.m_dwScore)
		{
			return this.m_sCachedScoreString;
		}
		this.m_nCachedScoreNumber = this.m_dwScore;
		this.m_sCachedScoreString = this.m_nCachedScoreNumber.ToString();
		return this.m_sCachedScoreString;
	}

	// Token: 0x060015C8 RID: 5576 RVA: 0x000BA75C File Offset: 0x000B895C
	public void Init()
	{
		if (this.m_bInitiated)
		{
			return;
		}
		this.m_bInitiated = true;
		this.m_hMenuNavigator.SetNumOptions(1, 2);
		this.m_nLayerMask = 1 << base.gameObject.layer;
		this.GameScript = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<IloMiloGame>(base.transform);
		this.GameScript.gameCamera.orthographicSize = this.GameScript.gameConfig.ORTHOGRAPHICSIZE;
		this.GameScript.gameCamera.transform.localPosition = new Vector3(0f, 0f, -this.GameScript.gameConfig.ORTHOGRAPHICSIZE);
		if (this.GameScript.gameConfig.targetTexture != null)
		{
			if ((float)this.GameScript.gameConfig.targetTexture.width != this.GameScript.gameConfig.GAMESCENE_WIDTH || (float)this.GameScript.gameConfig.targetTexture.height != this.GameScript.gameConfig.GAMESCENE_HEIGHT)
			{
				this.GameScript.gameConfig.targetTexture.Release();
				this.GameScript.gameConfig.targetTexture.width = (int)this.GameScript.gameConfig.GAMESCENE_WIDTH;
				this.GameScript.gameConfig.targetTexture.height = (int)this.GameScript.gameConfig.GAMESCENE_HEIGHT;
				this.GameScript.gameConfig.targetTexture.Create();
			}
			this.GameScript.gameCamera.targetTexture = this.GameScript.gameConfig.targetTexture;
		}
		else
		{
			this.GameScript.gameCamera.targetTexture = null;
		}
		this.m_hGameMaterialInstances = new Material[3];
		this.m_hGameMaterialInstances[0] = this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND;
		this.m_hGameMaterialInstances[1] = this.GameScript.gameConfig.GAMEMATERIAL_CHARACTERS;
		this.m_hGameMaterialInstances[2] = this.GameScript.gameConfig.GAMEMATERIAL_CUBES;
		GameObject mainMenuParent = this.GameScript.mainMenuParent;
		this.m_hMainMenuPartArray = new IloMiloUtils.SGGameObject[7];
		int num = 117;
		int num2 = 50;
		float num3 = 137f;
		float num4 = 48f;
		float num5 = 0f;
		float num6 = 0f;
		float num7 = 0f;
		float num8 = 0f;
		this.m_hMainMenuPartArray[0] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, "title", new Vector3(-0.5f, (float)(-(float)this.GameScript.gameConfig.menuLogoOffset), 0f), new Vector3((float)num, (float)num2, 1f), Vector3.zero, mainMenuParent);
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num, (float)num2, num3, num4, ref num5, ref num6, ref num7, ref num8);
		IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hMainMenuPartArray[0]);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMainMenuPartArray[0].hMesh, num5, num6, num7, num8);
		num = 113;
		num2 = 8;
		num3 = 0f;
		num4 = 31f;
		num5 = 0f;
		num6 = 0f;
		num7 = 0f;
		num8 = 0f;
		this.m_hMainMenuPartArray[6] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, "copyright", new Vector3(-0.5f, (float)(-(float)this.GameScript.gameConfig.menuCopyrightOffset), 0f), new Vector3((float)num, (float)num2, 1f), Vector3.zero, mainMenuParent);
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num, (float)num2, num3, num4, ref num5, ref num6, ref num7, ref num8);
		IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hMainMenuPartArray[6]);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMainMenuPartArray[6].hMesh, num5, num6, num7, num8);
		int num9 = 80;
		int num10 = 8;
		float num11 = 0f;
		float num12 = 0f;
		this.m_hMainMenuPartArray[1] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, "startgame", new Vector3(0f, -50f, 0f), new Vector3((float)num9, (float)num10, 1f), Vector3.zero, mainMenuParent);
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num9, (float)num10, num11, num12, ref num5, ref num6, ref num7, ref num8);
		IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hMainMenuPartArray[1]);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMainMenuPartArray[1].hMesh, num5, num6, num7, num8);
		num9 = 72;
		num10 = 8;
		num11 = 0f;
		num12 = 8f;
		this.m_hMainMenuPartArray[3] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, "highscore", new Vector3(0f, -50f, 0f), new Vector3((float)num9, (float)num10, 1f), Vector3.zero, mainMenuParent);
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num9, (float)num10, num11, num12, ref num5, ref num6, ref num7, ref num8);
		IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hMainMenuPartArray[3]);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMainMenuPartArray[3].hMesh, num5, num6, num7, num8);
		num9 = 11;
		num10 = 15;
		num11 = 0f;
		num12 = 16f;
		this.m_hMainMenuPartArray[4] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, "selectorleft", new Vector3(0f, -50f, 0f), new Vector3((float)num9, (float)num10, 1f), Vector3.zero, mainMenuParent);
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num9, (float)num10, num11, num12, ref num5, ref num6, ref num7, ref num8);
		IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hMainMenuPartArray[4]);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMainMenuPartArray[4].hMesh, num5, num6, num7, num8);
		this.m_hMainMenuPartArray[5] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, "selectorright", new Vector3(0f, -50f, 0f), new Vector3((float)num9, (float)num10, 1f), Vector3.zero, mainMenuParent);
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num9, (float)num10, num11, num12, ref num5, ref num6, ref num7, ref num8);
		IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hMainMenuPartArray[5]);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMainMenuPartArray[5].hMesh, num5, num6, num7, num8);
		num9 = 64;
		num10 = 8;
		num11 = 138f;
		num12 = 8f;
		this.m_hMainMenuPartArray[2] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, "highscore", new Vector3(-37f, -50f, 0f), new Vector3((float)num9, (float)num10, 1f), Vector3.zero, mainMenuParent);
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num9, (float)num10, num11, num12, ref num5, ref num6, ref num7, ref num8);
		IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hMainMenuPartArray[2]);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMainMenuPartArray[2].hMesh, num5, num6, num7, num8);
		GameObject howToPlayParent = this.GameScript.howToPlayParent;
		this.m_hHowToPlayPartArray = new IloMiloUtils.SGGameObject[2];
		num9 = 112;
		num10 = 8;
		num11 = 138f;
		num12 = 16f;
		this.m_hHowToPlayPartArray[0] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, "avoid_falling", new Vector3(0f, 0f, 0f), new Vector3((float)num9, (float)num10, 1f), Vector3.zero, howToPlayParent);
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num9, (float)num10, num11, num12, ref num5, ref num6, ref num7, ref num8);
		IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hHowToPlayPartArray[0]);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hHowToPlayPartArray[0].hMesh, num5, num6, num7, num8);
		num9 = 112;
		num10 = 8;
		num11 = 138f;
		num12 = 23.9f;
		this.m_hHowToPlayPartArray[1] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, "to_win", new Vector3(0f, -8.5f, 0f), new Vector3((float)num9, (float)num10, 1f), Vector3.zero, howToPlayParent);
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num9, (float)num10, num11, num12, ref num5, ref num6, ref num7, ref num8);
		IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hHowToPlayPartArray[1]);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hHowToPlayPartArray[1].hMesh, num5, num6, num7, num8);
		GameObject ingameParent = this.GameScript.ingameParent;
		this.m_hMiniGamePartArray = new IloMiloUtils.SGGameObject[3];
		int num13 = 180;
		int num14 = 180;
		float num15 = 0f;
		float num16 = 0f;
		this.m_hMiniGamePartArray[0] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, "Background", new Vector3(0f, 0f, 1f), new Vector3(180f, 180f, 1f), Vector3.zero, ingameParent);
		this.m_hMiniGamePartArray[0].hRenderer.sharedMaterial = this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND_180;
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND_180, (float)num13, (float)num14, num15, num16, ref num5, ref num6, ref num7, ref num8);
		IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hMiniGamePartArray[0]);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMiniGamePartArray[0].hMesh, num5, num6, num7, num8);
		num9 = 84;
		num10 = 8;
		num11 = 137f;
		num12 = 40f;
		this.m_hMiniGamePartArray[1] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, "GameOver", new Vector3(0f, 0f, 1f), new Vector3((float)num9, (float)num10, 1f), Vector3.zero, ingameParent);
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num9, (float)num10, num11, num12, ref num5, ref num6, ref num7, ref num8);
		IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hMiniGamePartArray[1]);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMiniGamePartArray[1].hMesh, num5, num6, num7, num8);
		num9 = 40;
		num10 = 8;
		num11 = 162f;
		num12 = 8f;
		this.m_hMiniGamePartArray[2] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, "Score", new Vector3(0f, 0f, 1f), new Vector3((float)num9, (float)num10, 1f), Vector3.zero, ingameParent);
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num9, (float)num10, num11, num12, ref num5, ref num6, ref num7, ref num8);
		IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hMiniGamePartArray[2]);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMiniGamePartArray[2].hMesh, num5, num6, num7, num8);
		num9 = 8;
		num10 = 8;
		num11 = 137f;
		num12 = 0f;
		for (int i = 0; i < 8; i++)
		{
			this.m_hScoreArray[i] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, string.Format("IngameScore_number_{0}", i), new Vector3(0f + 8f * (float)i, 43f, 0f), new Vector3((float)num9, (float)num10, 1f), Vector3.zero, ingameParent);
			IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num9, (float)num10, num11 + (float)(8 * i), num12, ref num5, ref num6, ref num7, ref num8);
			IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hScoreArray[i]);
			IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hScoreArray[i].hMesh, num5, num6, num7, num8);
		}
		int num17 = 32;
		int num18 = 32;
		float num19 = 0f;
		float num20 = 0f;
		for (int j = 0; j < 7; j++)
		{
			for (int k = 0; k < 7; k++)
			{
				float num21 = -57f + (float)(k * 19);
				float num22 = this.GRID_Y - (float)(j * 12);
				this.m_hMiniGameGrid2DArray[j, k] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.cubesTemplate, string.Format("Grid_{0}_{1}", j, k), new Vector3(num21, num22, -1f), new Vector3((float)num17, (float)num18, 1f), Vector3.zero, ingameParent);
				IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_CUBES, (float)num17, (float)num18, num19, num20, ref num5, ref num6, ref num7, ref num8);
				IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hMiniGameGrid2DArray[j, k]);
				IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMiniGameGrid2DArray[j, k].hMesh, num5, num6, num7, num8);
			}
		}
		num19 = 0f;
		num20 = 0f;
		for (int l = 0; l < 2; l++)
		{
			this.m_hMiniGameIloMiloArray[l] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.charactersTemplate, string.Format("IloMilo_{0}", l), new Vector3(-57f, this.GRID_Y, -11f), new Vector3((float)num17, (float)num18, 1f), Vector3.zero, ingameParent);
			IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_CHARACTERS, (float)num17, (float)num18, num19, num20, ref num5, ref num6, ref num7, ref num8);
			IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hMiniGameIloMiloArray[l]);
			IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMiniGameIloMiloArray[l].hMesh, num5, num6, num7, num8);
		}
		num19 = (float)(12 * num17);
		num20 = (float)(3 * num18);
		for (int m = 0; m < 10; m++)
		{
			this.m_hMiniGamePhotosArray[m] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.charactersTemplate, string.Format("Photo_{0}", m), new Vector3(-57f, this.GRID_Y, -10f), new Vector3((float)num17, (float)num18, 1f), Vector3.zero, ingameParent);
			IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_CHARACTERS, (float)num17, (float)num18, num19, num20, ref num5, ref num6, ref num7, ref num8);
			IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hMiniGamePhotosArray[m]);
			IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMiniGamePhotosArray[m].hMesh, num5, num6, num7, num8);
		}
		num19 = 0f;
		num20 = (float)(3 * num18);
		for (int n = 0; n < 3; n++)
		{
			this.m_hMiniGameSafkasArray[n] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.charactersTemplate, string.Format("Safka_{0}", n), new Vector3(-57f, this.GRID_Y, -10f), new Vector3((float)num17, (float)num18, 1f), Vector3.zero, ingameParent);
			IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_CHARACTERS, (float)num17, (float)num18, num19, num20, ref num5, ref num6, ref num7, ref num8);
			IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hMiniGameSafkasArray[n]);
			IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMiniGameSafkasArray[n].hMesh, num5, num6, num7, num8);
		}
		num17 = 25;
		num18 = 24;
		num19 = 0f;
		num20 = 0f;
		for (int num23 = 0; num23 < 2; num23++)
		{
			this.m_hMiniGameSebArray[num23] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, string.Format("Seb_{0}", num23), new Vector3(-57f, this.GRID_Y, -11f), new Vector3((float)num17, (float)num18, 1f), Vector3.zero, ingameParent);
			IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num17, (float)num18, num19, num20, ref num5, ref num6, ref num7, ref num8);
			IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hMiniGameSebArray[num23]);
			IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMiniGameSebArray[num23].hMesh, num5, num6, num7, num8);
		}
		Renderer[] componentsInChildren = this.GameScript.GetComponentsInChildren<Renderer>(true);
		Dictionary<Material, Material> dictionary = new Dictionary<Material, Material>();
		for (int num24 = 0; num24 < 3; num24++)
		{
			Material material = this.m_hGameMaterialInstances[num24];
			Material material2 = (this.m_hGameMaterialInstances[num24] = global::UnityEngine.Object.Instantiate<Material>(this.m_hGameMaterialInstances[num24]));
			dictionary[material] = material2;
		}
		foreach (Renderer renderer in componentsInChildren)
		{
			Material sharedMaterial = renderer.sharedMaterial;
			Material material3;
			if (sharedMaterial != null && dictionary.TryGetValue(sharedMaterial, out material3))
			{
				renderer.sharedMaterial = material3;
			}
		}
		this.m_hIngameMenuPartArray = new IloMiloUtils.SGGameObject[4];
		GameObject ingameMenuParent = this.GameScript.ingameMenuParent;
		num9 = 66;
		num10 = 8;
		num11 = 0f;
		num12 = 39f;
		this.m_hIngameMenuPartArray[0] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, "ingame_resume", new Vector3(0f, (float)(-(float)this.GameScript.gameConfig.ingameMenuContinueOffsetY), 0f), new Vector3((float)num9, (float)num10, 1f), Vector3.zero, ingameMenuParent);
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num9, (float)num10, num11, num12, ref num5, ref num6, ref num7, ref num8);
		IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hIngameMenuPartArray[0]);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hIngameMenuPartArray[0].hMesh, num5, num6, num7, num8);
		num9 = 66;
		num10 = 8;
		num11 = 0f;
		num12 = 47f;
		this.m_hIngameMenuPartArray[1] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, "ingame_quit", new Vector3(0f, (float)(-(float)this.GameScript.gameConfig.ingameMenuQuitOffsetY), 0f), new Vector3((float)num9, (float)num10, 1f), Vector3.zero, ingameMenuParent);
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num9, (float)num10, num11, num12, ref num5, ref num6, ref num7, ref num8);
		IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hIngameMenuPartArray[1]);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hIngameMenuPartArray[1].hMesh, num5, num6, num7, num8);
		num9 = 11;
		num10 = 15;
		num11 = 0f;
		num12 = 16f;
		this.m_hIngameMenuPartArray[2] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, "ingame_selectorleft", new Vector3(0f, -50f, 0f), new Vector3((float)num9, (float)num10, 1f), Vector3.zero, ingameMenuParent);
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num9, (float)num10, num11, num12, ref num5, ref num6, ref num7, ref num8);
		IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hIngameMenuPartArray[2]);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hIngameMenuPartArray[2].hMesh, num5, num6, num7, num8);
		this.m_hIngameMenuPartArray[3] = IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.backgroundTemplate, "ingame_selectorright", new Vector3(0f, -50f, 0f), new Vector3((float)num9, (float)num10, 1f), Vector3.zero, ingameMenuParent);
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num9, (float)num10, num11, num12, ref num5, ref num6, ref num7, ref num8);
		IloMiloUtils.GameObjectHandler.CloneMesh(this.m_hIngameMenuPartArray[3]);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hIngameMenuPartArray[3].hMesh, num5, num6, num7, num8);
		int num26 = 0;
		int num27 = this.m_hIngameMenuPartArray.Length;
		while (num26 < num27)
		{
			this.m_hIngameMenuPartArray[num26].hRenderer.enabled = true;
			num26++;
		}
		ingameMenuParent.SetActive(false);
		this.m_hGameAudioPlaybackPriority.Add(this.GameScript.gameConfig.PickupSafkaSound);
		this.m_hGameAudioPlaybackPriority.Add(this.GameScript.gameConfig.PickupPhotoSound);
		this.m_hGameAudioPlaybackPriority.Add(this.GameScript.gameConfig.TileMoveSound);
		this.m_hGameAudioPlaybackPriority.Add(this.GameScript.gameConfig.WalkSound);
		this.m_hGameAudioPlaybackPriority.Add(this.GameScript.gameConfig.GameOverSound);
		this.m_hGameAudioPlaybackPriority.Add(this.GameScript.gameConfig.FallSound);
		this.m_hIngameMusic.CopyFrom(this.GameScript.gameConfig.IngameMusic);
		this.m_hMainMenuMusic.CopyFrom(this.GameScript.gameConfig.MainMenuMusic);
	}

	// Token: 0x060015C9 RID: 5577 RVA: 0x000BBC54 File Offset: 0x000B9E54
	public void OnActivate()
	{
		if (!this.m_bInitiated)
		{
			this.Init();
		}
		this.m_bQuitGameRequested = false;
		this.GameScript.gameCamera.enabled = true;
		this.SetGameState(IloMiloLogic.GAMESTATES.STATE_SPLASH);
		this.ResetVariables();
	}

	// Token: 0x060015CA RID: 5578 RVA: 0x000BBC89 File Offset: 0x000B9E89
	public void OnDeactivate()
	{
		this.ClearState();
	}

	// Token: 0x060015CB RID: 5579 RVA: 0x000BBC91 File Offset: 0x000B9E91
	public void OnDisable()
	{
		this.ClearState();
	}

	// Token: 0x060015CC RID: 5580 RVA: 0x000BBC9C File Offset: 0x000B9E9C
	private void DisableIngameGraphics()
	{
		for (int i = 0; i < 3; i++)
		{
			this.m_hMiniGamePartArray[i].hRenderer.enabled = false;
		}
		for (int j = 0; j < 7; j++)
		{
			for (int k = 0; k < 7; k++)
			{
				this.m_hMiniGameGrid2DArray[j, k].hRenderer.enabled = false;
			}
		}
	}

	// Token: 0x060015CD RID: 5581 RVA: 0x000BBCF8 File Offset: 0x000B9EF8
	private void ClearState()
	{
		if (!this.m_bInitiated)
		{
			return;
		}
		this.GameScript.gameCamera.enabled = false;
		this.m_hGameAudioPlaybackQueue.Clear();
		this.m_fTimeSinceTileMoveSound = float.MaxValue;
		this.m_hIngameMusic.Stop(true, 0f, false);
		this.m_hMainMenuMusic.Stop(true, 0f, false);
		this.m_fMenuStateTimer = 0f;
		this.m_nMenuState = IloMiloLogic.MENUSTATE.NONE;
		this.m_nPrevMenuState = IloMiloLogic.MENUSTATE.NONE;
		for (int i = 0; i < 7; i++)
		{
			this.m_hMainMenuPartArray[i].hRenderer.enabled = false;
		}
		for (int j = 0; j < 2; j++)
		{
			this.m_hHowToPlayPartArray[j].hRenderer.enabled = false;
		}
		for (int k = 0; k < 3; k++)
		{
			this.m_hMiniGamePartArray[k].hRenderer.enabled = false;
		}
		for (int l = 0; l < 7; l++)
		{
			for (int m = 0; m < 7; m++)
			{
				this.m_hMiniGameGrid2DArray[l, m].hRenderer.enabled = false;
			}
		}
		this.ResetVariables();
		this.ResetNumbers();
	}

	// Token: 0x060015CE RID: 5582 RVA: 0x000BBE10 File Offset: 0x000BA010
	public void OnReset(bool bLoadState = false)
	{
		if (!this.m_bInitiated)
		{
			return;
		}
		this.ClearState();
		if (!bLoadState)
		{
			this.m_nHighScore = 0;
			this.m_sHighScore = "0";
		}
	}

	// Token: 0x060015CF RID: 5583 RVA: 0x000BBE38 File Offset: 0x000BA038
	private void ResetNumbers()
	{
		for (int i = 0; i < 8; i++)
		{
			this.m_hScoreArray[i].hRenderer.enabled = false;
		}
	}

	// Token: 0x060015D0 RID: 5584 RVA: 0x000BBE64 File Offset: 0x000BA064
	private void ResetVariables()
	{
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 7; j++)
			{
				this.m_dwGrid[i, j] = IloMiloLogic.CUBETYPE.TYPE_EMPTY;
			}
		}
		this.m_dwSafkaScores[0] = 20;
		this.m_dwSafkaScores[1] = 30;
		this.m_dwSafkaScores[2] = 50;
		this.m_dwCharAnim[0] = IloMiloLogic.ANIMS.ANIM_FRONT;
		this.m_dwCharAnim[1] = IloMiloLogic.ANIMS.ANIM_FRONT;
		this.m_dwCharFrame[0] = 0;
		this.m_dwCharFrame[1] = 0;
		this.m_tTimeSinceMoveChar[0] = 0f;
		this.m_tTimeSinceMoveChar[1] = 0f;
		this.m_dwSebFrame = 0;
		this.m_bMiloAlive = true;
		this.m_bIloAlive = true;
		this.m_gridX = -57f;
		this.m_gridY = this.GRID_Y;
		this.m_dwShuffleState = IloMiloLogic.SHUFFLESTATES.SHUFFLE_IDLE;
		this.m_dwShuffleMode = IloMiloLogic.SHUFFLEMODES.SHUFFLING_ROWS;
		this.m_tTimeSinceShuffle = 0f;
		this.m_tTimeBetweenShuffles = IloMiloLogic.m_tShuffleDelays[0];
		this.m_dwNumberOfShuffles = IloMiloLogic.m_dwShuffleRowCount[0];
		this.m_rShuffleSpeed = IloMiloLogic.m_rShuffleSpeeds[0];
		this.m_tCubeDeathTime = 0.5f / this.m_rShuffleSpeed;
		this.m_tCubeSpawnTime = 0.5f / this.m_rShuffleSpeed;
		this.m_tShakeTimer = 0f;
		for (int k = 0; k < 7; k++)
		{
			this.m_rPosOffset[k] = 0f;
			this.m_nFakePosOffset[k] = 0;
			for (int l = 0; l < 7; l++)
			{
				this.m_dwShuffleCol[l] = IloMiloLogic.ROWSTATES.ROWSTATE_IDLE;
				this.m_dwShuffleRow[k] = IloMiloLogic.ROWSTATES.ROWSTATE_IDLE;
				this.m_tTimeSinceCubeAnimTick[k, l] = 100f;
			}
		}
		this.m_bAllowInput = true;
		this.m_tInputTimer = 0f;
		this.m_bFirePressed = false;
		this.m_bAllowInput = true;
		this.m_tInputTimer = 0f;
		this.m_tTimeSinceIloMiloAnimTick = 100f;
		this.m_tBlinkTimer = 0f;
		this.m_bBlink = false;
		this.m_tBlinkFrequency = 0.3f;
		this.m_tStateTime = 0f;
		this.m_dwShuffleSoundHandle = 0;
		this.m_bSebLaughed = false;
		this.m_bPaused = false;
	}

	// Token: 0x060015D1 RID: 5585 RVA: 0x000BC054 File Offset: 0x000BA254
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		IloMiloLogic.IloMiloSaveData iloMiloSaveData;
		if (hLoadData.TryGetObjectState<IloMiloLogic.IloMiloSaveData>(this, out iloMiloSaveData))
		{
			this.m_nHighScore = -1;
			this.UpdateHighScore(iloMiloSaveData.m_nHighScore);
		}
		else
		{
			this.m_nHighScore = 0;
			this.m_sHighScore = "0";
		}
		FuzzyAchievementHandler.ReportIlomiloScore(this.m_nHighScore, false);
	}

	// Token: 0x060015D2 RID: 5586 RVA: 0x000BC0A0 File Offset: 0x000BA2A0
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		IloMiloLogic.IloMiloSaveData iloMiloSaveData = new IloMiloLogic.IloMiloSaveData();
		iloMiloSaveData.m_nHighScore = this.m_nHighScore;
		hSaveData.hObjectStates.Add(this, iloMiloSaveData);
	}

	// Token: 0x060015D3 RID: 5587 RVA: 0x000BC0CC File Offset: 0x000BA2CC
	private void QueueGameAudio(SGScriptAudio hScriptAudio)
	{
		this.m_hGameAudioPlaybackQueue.AddUnique(hScriptAudio);
	}

	// Token: 0x060015D4 RID: 5588 RVA: 0x000BC0DC File Offset: 0x000BA2DC
	private void ProcessPlaybackQueue()
	{
		for (int i = 0; i < this.m_hGameAudioPlaybackPriority.Count; i++)
		{
			SGScriptAudio sgscriptAudio = this.m_hGameAudioPlaybackPriority[i];
			if (this.m_hGameAudioPlaybackQueue.Contains(sgscriptAudio))
			{
				sgscriptAudio.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				this.m_hGameAudioPlaybackQueue.Clear();
				break;
			}
		}
		for (int j = 0; j < this.m_hGameAudioPlaybackQueue.Count; j++)
		{
			this.m_hGameAudioPlaybackQueue[j].PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
		}
		this.m_hGameAudioPlaybackQueue.Clear();
	}

	// Token: 0x060015D5 RID: 5589 RVA: 0x000BC19D File Offset: 0x000BA39D
	public void Restart()
	{
		this.InitShuffleGame();
	}

	// Token: 0x060015D6 RID: 5590 RVA: 0x000BC1A8 File Offset: 0x000BA3A8
	private void SetColorScheme(int nIndex)
	{
		nIndex = Mathf.Clamp(nIndex, 0, IloMiloLogic.COLORSCHEME.Length - 1);
		for (int i = 0; i < 3; i++)
		{
			this.m_hGameMaterialInstances[i].SetColor("_ColorScheme", IloMiloLogic.COLORSCHEME[nIndex]);
		}
		this.m_hGameMaterialInstances[0].SetColor("_ColorScheme", Color.white);
		this.m_hGameMaterialInstances[1].SetColor("_ColorScheme", Color.white);
		this.m_hGameMaterialInstances[2].SetColor("_ColorScheme", Color.white);
	}

	// Token: 0x060015D7 RID: 5591 RVA: 0x000BC235 File Offset: 0x000BA435
	private void OnMainMenuSelectionChange(bool bSilent = false)
	{
	}

	// Token: 0x060015D8 RID: 5592 RVA: 0x000BC238 File Offset: 0x000BA438
	private void GotoMenuState(IloMiloLogic.MENUSTATE nState)
	{
		switch (nState)
		{
		case IloMiloLogic.MENUSTATE.NONE:
		{
			for (int i = 0; i < 7; i++)
			{
				this.m_hMainMenuPartArray[i].hRenderer.enabled = false;
			}
			for (int j = 0; j < 2; j++)
			{
				this.m_hHowToPlayPartArray[j].hRenderer.enabled = false;
			}
			break;
		}
		case IloMiloLogic.MENUSTATE.TITLESCREEN:
		{
			this.m_hMenuNavigator.Reset();
			this.m_hMenuNavigator.SetSelectedIndex(0);
			for (int k = 0; k < 3; k++)
			{
				this.m_hMiniGamePartArray[k].hRenderer.enabled = false;
			}
			for (int l = 0; l < 10; l++)
			{
				this.m_hMiniGamePhotosArray[l].hRenderer.enabled = false;
			}
			for (int m = 0; m < 3; m++)
			{
				this.m_hMiniGameSafkasArray[m].hRenderer.enabled = false;
			}
			for (int n = 0; n < 2; n++)
			{
				this.m_hMiniGameIloMiloArray[n].hRenderer.enabled = false;
			}
			for (int num = 0; num < 2; num++)
			{
				this.m_hMiniGameSebArray[num].hRenderer.enabled = false;
			}
			this.OnMainMenuSelectionChange(true);
			break;
		}
		case IloMiloLogic.MENUSTATE.HOWTOPLAY:
		{
			for (int num2 = 0; num2 < 7; num2++)
			{
				this.m_hMainMenuPartArray[num2].hRenderer.enabled = false;
			}
			break;
		}
		case IloMiloLogic.MENUSTATE.HIGHSCORES:
		{
			for (int num3 = 0; num3 < 7; num3++)
			{
				this.m_hMainMenuPartArray[num3].hRenderer.enabled = false;
			}
			break;
		}
		}
		this.m_nPrevMenuState = this.m_nMenuState;
		this.m_nMenuState = nState;
		this.m_fMenuStateTimer = 0f;
		this.SetColorScheme(0);
	}

	// Token: 0x060015D9 RID: 5593 RVA: 0x000BC3E0 File Offset: 0x000BA5E0
	private bool IgnoreInputBasedOnMenuState()
	{
		bool flag = false;
		IloMiloLogic.MENUSTATE nMenuState = this.m_nMenuState;
		if (nMenuState != IloMiloLogic.MENUSTATE.TITLESCREEN)
		{
			if (nMenuState == IloMiloLogic.MENUSTATE.MINIGAME)
			{
				flag = true;
			}
		}
		else
		{
			flag = this.m_fMenuStateTimer < 0.5f;
		}
		return flag;
	}

	// Token: 0x060015DA RID: 5594 RVA: 0x000BC412 File Offset: 0x000BA612
	public bool IsQuitGameRequested()
	{
		return this.m_bQuitGameRequested;
	}

	// Token: 0x060015DB RID: 5595 RVA: 0x000BC41C File Offset: 0x000BA61C
	private void InitShuffleGame()
	{
		this.InitGrid();
		this.m_dwCharPos[0, 0] = (this.m_dwOldCharPos[0, 0] = 2);
		this.m_dwCharPos[0, 1] = (this.m_dwOldCharPos[0, 1] = 2);
		this.m_dwCharPos[1, 0] = (this.m_dwOldCharPos[1, 0] = 4);
		this.m_dwCharPos[1, 1] = (this.m_dwOldCharPos[1, 1] = 4);
		this.m_dwCharDir[0] = (this.m_dwOldCharDir[0] = IloMiloLogic.FACE.DIR_DOWN);
		this.m_dwCharDir[1] = (this.m_dwOldCharDir[1] = IloMiloLogic.FACE.DIR_DOWN);
		this.m_tTimeSinceMoveChar[0] = 0f;
		this.m_tTimeSinceMoveChar[1] = 0f;
		this.m_dwLevel = 0;
		this.m_tTimeBetweenShuffles = IloMiloLogic.m_tShuffleDelays[0];
		this.m_dwNumberOfShuffles = IloMiloLogic.m_dwShuffleRowCount[0];
		this.m_rShuffleSpeed = IloMiloLogic.m_rShuffleSpeeds[0];
		this.m_tCubeDeathTime = 0.5f / this.m_rShuffleSpeed;
		this.m_tCubeSpawnTime = 0.5f / this.m_rShuffleSpeed;
		this.m_tLevelTimer = 0f;
		this.m_bIloAlive = true;
		this.m_bMiloAlive = true;
		this.m_dwCharAnim[0] = IloMiloLogic.ANIMS.ANIM_FRONT;
		this.m_dwCharAnim[1] = IloMiloLogic.ANIMS.ANIM_FRONT;
		this.m_tTimeSinceShuffle = 0f;
		this.m_dwShuffleState = IloMiloLogic.SHUFFLESTATES.SHUFFLE_IDLE;
		this.m_tTimeUntilSafkaSpawn = 10f;
		this.m_tTimeUntilPhotoSpawn = 0.5f;
		this.m_bSwitcheroo = false;
		this.m_dwScore = 0;
		this.m_tShakeTimer = 0f;
		this.ResetNumbers();
		for (int i = 0; i < 3; i++)
		{
			this.m_nSafkaX[i] = -1;
			this.m_nSafkaY[i] = -1;
			this.m_bSafkaAlive[i] = false;
			this.m_hMiniGameSafkasArray[i].hRenderer.enabled = false;
		}
		for (int j = 0; j < 10; j++)
		{
			this.m_nPhotoX[j] = -1;
			this.m_nPhotoY[j] = -1;
			this.m_bPhotoAlive[j] = false;
			this.m_hMiniGamePhotosArray[j].hRenderer.enabled = false;
		}
		for (int k = 0; k < 7; k++)
		{
			for (int l = 0; l < 7; l++)
			{
				this.m_dwShuffleCol[l] = IloMiloLogic.ROWSTATES.ROWSTATE_IDLE;
				this.m_dwShuffleRow[k] = IloMiloLogic.ROWSTATES.ROWSTATE_IDLE;
				this.m_tGameOverTimeOffset[k, l] = global::UnityEngine.Random.Range(0f, 1f) * 2f;
			}
		}
		for (int m = 0; m < 3; m++)
		{
			this.m_dwSafkaFrame[m] = 0;
			this.m_dwSafkaAnim[m] = IloMiloLogic.SAFKA_ANIM.SAFKA_ANIM_SPAWN;
		}
		for (int n = 0; n < 10; n++)
		{
			this.m_dwPhotoFrame[n] = 0;
			this.m_dwPhotoAnim[n] = IloMiloLogic.PHOTO_ANIM.PHOTO_ANIM_SPAWN;
		}
		this.m_dwCharFrame[0] = 0;
		this.m_dwCharFrame[1] = 0;
		this.m_bAnimFlipped[0] = (this.m_bAnimFlipped[1] = false);
		this.m_hMiniGameIloMiloArray[0].hRenderer.enabled = true;
		this.m_hMiniGameIloMiloArray[1].hRenderer.enabled = true;
		this.m_bAllowShuffleMove = true;
		this.m_bSebLaughed = false;
	}

	// Token: 0x060015DC RID: 5596 RVA: 0x000BC720 File Offset: 0x000BA920
	private void InitGrid()
	{
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 7; j++)
			{
				this.m_dwGrid[i, j] = ((global::UnityEngine.Random.Range(0f, 1f) < 0.7f) ? IloMiloLogic.CUBETYPE.TYPE_CUBE : IloMiloLogic.CUBETYPE.TYPE_EMPTY);
			}
		}
		this.m_dwGrid[2, 2] = IloMiloLogic.CUBETYPE.TYPE_CUBE;
		this.m_dwGrid[4, 4] = IloMiloLogic.CUBETYPE.TYPE_CUBE;
	}

	// Token: 0x060015DD RID: 5597 RVA: 0x000BC788 File Offset: 0x000BA988
	private void SetGameState(IloMiloLogic.GAMESTATES dwState)
	{
		this.GameScript.ingameMenuParent.SetActive(false);
		switch (dwState)
		{
		case IloMiloLogic.GAMESTATES.STATE_SPLASH:
			this.DisableIngameGraphics();
			this.GameScript.ingameParent.SetActive(true);
			this.GotoMenuState(IloMiloLogic.MENUSTATE.TITLESCREEN);
			if (this.m_hIngameMusic.IsPlaying())
			{
				this.m_hIngameMusic.Stop(true, 0f, false);
			}
			if (this.m_hMainMenuMusic.HasDedicatedInstance())
			{
				this.m_hMainMenuMusic.Stop(true, 0f, false);
			}
			this.m_hMainMenuMusic.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
			this.m_hMainMenuMusic.PlayDedicated(0f, 0f);
			this.m_tBlinkFrequency = 0.3f;
			this.m_bFirePressed = true;
			this.ResetNumbers();
			break;
		case IloMiloLogic.GAMESTATES.STATE_GAME_START:
		{
			this.GameScript.ingameParent.SetActive(true);
			this.GotoMenuState(IloMiloLogic.MENUSTATE.HOWTOPLAY);
			this.m_hMainMenuMusic.Stop(true, 0f, false);
			this.QueueGameAudio(this.GameScript.gameConfig.MenuStartGame);
			this.m_dwPhotoAnim[0] = IloMiloLogic.PHOTO_ANIM.PHOTO_ANIM_IDLE;
			this.m_dwPhotoFrame[0] = 0;
			for (int i = 0; i < 3; i++)
			{
				this.m_dwSafkaAnim[i] = IloMiloLogic.SAFKA_ANIM.SAFKA_ANIM_IDLE;
				this.m_dwSafkaFrame[i] = 0;
			}
			this.ResetNumbers();
			break;
		}
		case IloMiloLogic.GAMESTATES.STATE_PLAYING:
			this.GotoMenuState(IloMiloLogic.MENUSTATE.NONE);
			this.GotoPlayingState(IloMiloLogic.PLAYINGSTATES.PLAYING_PLAYING);
			this.InitShuffleGame();
			if (this.m_hIngameMusic.HasDedicatedInstance())
			{
				this.m_hIngameMusic.Stop(true, 0f, false);
			}
			this.m_hIngameMusic.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
			this.m_hIngameMusic.PlayDedicated(0f, 0f);
			break;
		case IloMiloLogic.GAMESTATES.STATE_GAMEOVER:
		{
			this.UpdateHighScore(this.m_dwScore);
			this.m_hIngameMusic.Stop(true, 0f, false);
			for (int j = 0; j < 7; j++)
			{
				for (int k = 0; k < 7; k++)
				{
					this.m_tTimeSinceCubeAnimTick[j, k] = -0f - this.m_tGameOverTimeOffset[j, k];
					this.m_dwCubeAnimFrame[j, k] = 0;
				}
			}
			break;
		}
		}
		this.m_tStateTime = 0f;
		this.m_dwGameState = dwState;
	}

	// Token: 0x060015DE RID: 5598 RVA: 0x000BC9A8 File Offset: 0x000BABA8
	private void GotoPlayingState(IloMiloLogic.PLAYINGSTATES state)
	{
		this.m_dwPlayingState = state;
		IloMiloLogic.PLAYINGSTATES dwPlayingState = this.m_dwPlayingState;
		if (dwPlayingState != IloMiloLogic.PLAYINGSTATES.PLAYING_PLAYING)
		{
			if (dwPlayingState == IloMiloLogic.PLAYINGSTATES.PLAYING_MENU)
			{
				this.m_fIngameMusicPauseTime = this.m_hIngameMusic.GetCurrentTime();
				this.m_hIngameMusic.Stop(true, 0.1f, false);
				this.GameScript.ingameMenuParent.SetActive(true);
				this.GameScript.ingameParent.SetActive(false);
				return;
			}
		}
		else
		{
			if (!this.m_hIngameMusic.IsPlaying())
			{
				this.m_hIngameMusic.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
				this.m_hIngameMusic.PlayDedicated(0.1f, this.m_fIngameMusicPauseTime);
				this.m_fIngameMusicPauseTime = -1f;
			}
			this.GameScript.ingameMenuParent.SetActive(false);
			this.GameScript.ingameParent.SetActive(true);
		}
	}

	// Token: 0x060015DF RID: 5599 RVA: 0x000BCA74 File Offset: 0x000BAC74
	private void PaintCube(int r, int c, float x, float y, int dwSpriteX, int dwSpriteY)
	{
		if (this.m_dwGrid[r, c] == IloMiloLogic.CUBETYPE.TYPE_CUBE)
		{
			this.m_hMiniGameGrid2DArray[r, c].hRenderer.enabled = true;
		}
		x = (float)((int)x);
		y = (float)((int)y);
		int num = 32;
		int num2 = 32;
		int num3 = dwSpriteX * num;
		int num4 = dwSpriteY * num2;
		float num5 = 0f;
		float num6 = 0f;
		float num7 = 0f;
		float num8 = 0f;
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_CUBES, (float)num, (float)num2, (float)num3, (float)num4, ref num5, ref num6, ref num7, ref num8);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMiniGameGrid2DArray[r, c].hMesh, num5, num6, num7, num8);
		this.m_hMiniGameGrid2DArray[r, c].hTransform.SetPositionAndRotation(new Vector3(x, y, -(float)r), Quaternion.identity);
	}

	// Token: 0x060015E0 RID: 5600 RVA: 0x000BCB50 File Offset: 0x000BAD50
	private void PaintAnimatedCube(int c, int r, int dwAnimation)
	{
		float num = this.m_gridX + (float)(c * 19);
		float num2 = this.m_gridY - (float)(r * 12);
		int num3 = 0;
		int num4 = dwAnimation;
		if (dwAnimation != 0)
		{
			if (dwAnimation == 3)
			{
				num3 = IloMiloLogic.m_dwCubeSpawnSeq[this.m_dwCubeAnimFrame[c, r]];
				if (num3 == 99)
				{
					num4 = 0;
					num3 = 0;
				}
			}
		}
		else
		{
			num3 = IloMiloLogic.m_dwCubeKillSeq[this.m_dwCubeAnimFrame[c, r]];
			if (num3 == 99)
			{
				num3 = 3;
				num4 = 1;
			}
		}
		this.PaintCube(r, c, num, num2, num3, num4);
	}

	// Token: 0x060015E1 RID: 5601 RVA: 0x000BCBD4 File Offset: 0x000BADD4
	private void PaintSafka(float x, float y, int dwChar, float rScale = 4f)
	{
		int num = 0;
		int num2 = 0;
		x = (float)((int)x);
		y = (float)((int)y);
		switch (this.m_dwSafkaAnim[dwChar])
		{
		case IloMiloLogic.SAFKA_ANIM.SAFKA_ANIM_SPAWN:
			num = IloMiloLogic.m_dwSafkaSpawnSeq[this.m_dwSafkaFrame[dwChar]];
			num2 = 3;
			break;
		case IloMiloLogic.SAFKA_ANIM.SAFKA_ANIM_IDLE:
			num = dwChar * 3 + IloMiloLogic.m_dwSafkaIdleSeq[this.m_dwSafkaFrame[dwChar]];
			num2 = 3;
			break;
		case IloMiloLogic.SAFKA_ANIM.SAFKA_ANIM_DEATH:
			num = IloMiloLogic.m_dwSafkaDeathSeq[this.m_dwSafkaFrame[dwChar]];
			num2 = 3;
			break;
		}
		float num3 = -5f - (float)this.m_nSafkaY[dwChar] * 1f;
		if (this.m_nMenuState == IloMiloLogic.MENUSTATE.HOWTOPLAY)
		{
			num2++;
		}
		this.m_hMiniGameSafkasArray[dwChar].hRenderer.enabled = true;
		this.PaintChar(this.m_hMiniGameSafkasArray[dwChar], x, y, num, num2, false, num3);
	}

	// Token: 0x060015E2 RID: 5602 RVA: 0x000BCC94 File Offset: 0x000BAE94
	private void PaintPhoto(float x, float y, int dwIndex, float rScale = 4f)
	{
		int num = 0;
		int num2 = 0;
		x = (float)((int)x);
		y = (float)((int)y);
		switch (this.m_dwPhotoAnim[dwIndex])
		{
		case IloMiloLogic.PHOTO_ANIM.PHOTO_ANIM_SPAWN:
			num = IloMiloLogic.m_dwPhotoSpawnSeq[this.m_dwPhotoFrame[dwIndex]];
			num2 = 3;
			break;
		case IloMiloLogic.PHOTO_ANIM.PHOTO_ANIM_IDLE:
			num = IloMiloLogic.m_dwPhotoIdleSeq[this.m_dwPhotoFrame[dwIndex]];
			num2 = 3;
			break;
		case IloMiloLogic.PHOTO_ANIM.PHOTO_ANIM_DEATH:
			num = IloMiloLogic.m_dwPhotoDeathSeq[this.m_dwPhotoFrame[dwIndex]];
			num2 = 3;
			break;
		}
		float num3 = -5f - (float)this.m_nPhotoY[dwIndex] * 1f;
		this.m_hMiniGamePhotosArray[dwIndex].hRenderer.enabled = true;
		this.PaintChar(this.m_hMiniGamePhotosArray[dwIndex], x - 1f, y, num, num2, false, num3);
	}

	// Token: 0x060015E3 RID: 5603 RVA: 0x000BCD48 File Offset: 0x000BAF48
	private void PaintIloMilo(float x, float y, IloMiloLogic.CHAR dwChar)
	{
		int num = 0;
		int num2 = 0;
		x = (float)((int)x);
		y = (float)((int)y);
		switch (this.m_dwCharAnim[(int)dwChar])
		{
		case IloMiloLogic.ANIMS.ANIM_FRONT:
			if (dwChar == IloMiloLogic.CHAR.ILO)
			{
				num = IloMiloLogic.m_dwIloSeq[this.m_dwCharFrame[0]];
				num2 = 0;
			}
			else
			{
				num = 8 + IloMiloLogic.m_dwMiloSeq[this.m_dwCharFrame[1]];
				num2 = 0;
			}
			this.m_bAnimFlipped[(int)dwChar] = false;
			break;
		case IloMiloLogic.ANIMS.ANIM_LEFT:
			if (dwChar == IloMiloLogic.CHAR.ILO)
			{
				num = IloMiloLogic.m_dwIloSeq[this.m_dwCharFrame[0]];
				num2 = 1;
			}
			else
			{
				num = 8 + IloMiloLogic.m_dwMiloSeq[this.m_dwCharFrame[1]];
				num2 = 1;
			}
			this.m_bAnimFlipped[(int)dwChar] = true;
			break;
		case IloMiloLogic.ANIMS.ANIM_BACK:
			if (dwChar == IloMiloLogic.CHAR.ILO)
			{
				num = IloMiloLogic.m_dwIloSeq[this.m_dwCharFrame[0]];
				num2 = 2;
			}
			else
			{
				num = 8 + IloMiloLogic.m_dwMiloSeq[this.m_dwCharFrame[1]];
				num2 = 2;
			}
			this.m_bAnimFlipped[(int)dwChar] = false;
			break;
		case IloMiloLogic.ANIMS.ANIM_RIGHT:
			if (dwChar == IloMiloLogic.CHAR.ILO)
			{
				num = IloMiloLogic.m_dwIloSeq[this.m_dwCharFrame[0]];
				num2 = 1;
			}
			else
			{
				num = 8 + IloMiloLogic.m_dwMiloSeq[this.m_dwCharFrame[1]];
				num2 = 1;
			}
			this.m_bAnimFlipped[(int)dwChar] = false;
			break;
		case IloMiloLogic.ANIMS.ANIM_DEATH:
			if (dwChar == IloMiloLogic.CHAR.ILO)
			{
				num = 7;
				num2 = IloMiloLogic.m_dwIloMiloDeathSeq[this.m_dwCharFrame[0]];
				if (num2 == 99)
				{
					return;
				}
			}
			else
			{
				num = 15;
				num2 = IloMiloLogic.m_dwIloMiloDeathSeq[this.m_dwCharFrame[1]];
				if (num2 == 99)
				{
					return;
				}
			}
			break;
		}
		float num3 = -5f - (float)this.m_dwCharPos[(int)dwChar, 1] * 1f;
		this.PaintChar(this.m_hMiniGameIloMiloArray[(int)dwChar], x, y, num, num2, this.m_bAnimFlipped[(int)dwChar], num3);
	}

	// Token: 0x060015E4 RID: 5604 RVA: 0x000BCECC File Offset: 0x000BB0CC
	private void PaintChar(IloMiloUtils.SGGameObject gameObject, float x, float y, int dwSpriteX, int dwSpriteY, bool bFlipped, float rDepth = -10f)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		int num5 = 32;
		int num6 = 32;
		int num7 = dwSpriteX * num5;
		int num8 = dwSpriteY * num6;
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_CHARACTERS, (float)num5, (float)num6, (float)num7, (float)num8, ref num, ref num2, ref num3, ref num4);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(gameObject.hMesh, num, num2, num3, num4, bFlipped);
		gameObject.hTransform.SetPositionAndRotation(new Vector3(x, y, rDepth), Quaternion.identity);
	}

	// Token: 0x060015E5 RID: 5605 RVA: 0x000BCF5C File Offset: 0x000BB15C
	private void PaintSeb(float x, float y)
	{
		x = Mathf.Floor(x);
		y = Mathf.Floor(y);
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		int num5 = 25;
		int num6 = 24;
		int num7 = ((this.m_dwSebFrame == 0) ? 50 : 75);
		int num8 = 103;
		if (num5 % 2 == 1)
		{
			x -= 0.5f;
		}
		if (num6 % 2 == 1)
		{
			y -= 0.5f;
		}
		this.m_hMiniGameSebArray[0].hRenderer.enabled = true;
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num5, (float)num6, (float)num7, (float)num8, ref num, ref num2, ref num3, ref num4);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMiniGameSebArray[0].hMesh, num, num2, num3, num4);
		this.m_hMiniGameSebArray[0].hTransform.SetPositionAndRotation(new Vector3(x, y - 12f, -10f), Quaternion.identity);
		num7 = IloMiloLogic.m_dwSebSeq[this.m_dwSebFrame] * num5;
		num5 = 25;
		num6 = 24;
		this.m_hMiniGameSebArray[1].hRenderer.enabled = true;
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num5, (float)num6, (float)num7, (float)num8, ref num, ref num2, ref num3, ref num4);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMiniGameSebArray[1].hMesh, num, num2, num3, num4);
		this.m_hMiniGameSebArray[1].hTransform.SetPositionAndRotation(new Vector3(x, y, -11f), Quaternion.identity);
	}

	// Token: 0x060015E6 RID: 5606 RVA: 0x000BD0DC File Offset: 0x000BB2DC
	private void PaintHUD(float x, float y)
	{
		if (this.m_dwGameState != IloMiloLogic.GAMESTATES.STATE_SPLASH && this.m_dwGameState != IloMiloLogic.GAMESTATES.STATE_GAME_START)
		{
			this.m_hMiniGamePartArray[2].hRenderer.enabled = true;
			this.m_hMiniGamePartArray[2].hTransform.SetPositionAndRotation(new Vector3(-46f, (float)(-(float)this.GameScript.gameConfig.ingameScoreOffsetY), -1f), Quaternion.identity);
			this.PaintNumber(0, 6, this.GetCachedScoreString(), 60f, (float)(-(float)this.GameScript.gameConfig.ingameScoreOffsetY), 1f);
		}
		if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_GAMEOVER && this.m_tStateTime > 2f)
		{
			float num = Mathf.Min(6f, 6f * (Mathf.Max(0f, this.m_tStateTime - 2f) * 8f) - 35f);
			this.m_hMiniGamePartArray[1].hRenderer.enabled = true;
			this.m_hMiniGamePartArray[1].hTransform.SetPositionAndRotation(new Vector3(5f, num, -11f), Quaternion.identity);
		}
	}

	// Token: 0x060015E7 RID: 5607 RVA: 0x000BD1F2 File Offset: 0x000BB3F2
	private void PaintBG()
	{
		if (this.m_dwGameState != IloMiloLogic.GAMESTATES.STATE_SPLASH && this.m_dwGameState != IloMiloLogic.GAMESTATES.STATE_GAME_START)
		{
			this.m_hMiniGamePartArray[0].hRenderer.enabled = true;
		}
	}

	// Token: 0x060015E8 RID: 5608 RVA: 0x000BD218 File Offset: 0x000BB418
	private void PaintSplash(float x, float y)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		int num5 = 117;
		int num6 = 50;
		float num7 = 138f;
		float num8 = 48f;
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num5, (float)num6, num7, num8, ref num, ref num2, ref num3, ref num4);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMainMenuPartArray[0].hMesh, num, num2, num3, num4);
		this.m_hMainMenuPartArray[0].hTransform.SetPositionAndRotation(new Vector3(-0.5f, (float)(-(float)this.GameScript.gameConfig.menuLogoOffset), 0f), Quaternion.identity);
		this.m_hMainMenuPartArray[0].hRenderer.enabled = true;
		this.m_hMainMenuPartArray[6].hTransform.SetPositionAndRotation(new Vector3(-0.5f, (float)(-(float)this.GameScript.gameConfig.menuCopyrightOffset), 0f), Quaternion.identity);
		this.m_hMainMenuPartArray[6].hRenderer.enabled = true;
		int num9 = Mathf.RoundToInt(this.m_hMainMenuPartArray[1].hTransform.localScale.x);
		int num10 = this.GameScript.gameConfig.menuStartGameOffset;
		if (this.m_hMenuNavigator.GetSelectedIndex() == 1)
		{
			num9 = Mathf.RoundToInt(this.m_hMainMenuPartArray[3].hTransform.localScale.x);
			num10 = this.GameScript.gameConfig.menuQuitGameOffset;
		}
		this.m_hMainMenuPartArray[1].hTransform.SetPositionAndRotation(new Vector3(0f, (float)(-(float)this.GameScript.gameConfig.menuStartGameOffset), 0f), Quaternion.identity);
		this.m_hMainMenuPartArray[1].hRenderer.enabled = true;
		this.m_hMainMenuPartArray[3].hTransform.SetPositionAndRotation(new Vector3(0f, (float)(-(float)this.GameScript.gameConfig.menuQuitGameOffset), 0f), Quaternion.identity);
		this.m_hMainMenuPartArray[3].hRenderer.enabled = true;
		int menuSelectorSpacing = this.GameScript.gameConfig.menuSelectorSpacing;
		Vector3 zero = Vector3.zero;
		zero.y = -((float)(num10 + this.GameScript.gameConfig.menuSelectorOffsetY) - 0.5f);
		zero.z = 0f;
		zero.x = (float)(-(float)(num9 / 2 + menuSelectorSpacing));
		zero.x -= 0.5f;
		this.m_hMainMenuPartArray[4].hTransform.SetPositionAndRotation(zero, Quaternion.identity);
		this.m_hMainMenuPartArray[4].hRenderer.enabled = true;
		zero.x = (float)(num9 / 2 + menuSelectorSpacing);
		zero.x += 0.5f;
		this.m_hMainMenuPartArray[5].hTransform.SetPositionAndRotation(zero, Quaternion.identity);
		this.m_hMainMenuPartArray[5].hRenderer.enabled = true;
		int num11 = 64;
		int num12 = 8;
		num7 = 138f;
		num8 = 8f;
		if (this.m_nMenuState == IloMiloLogic.MENUSTATE.TITLESCREEN || this.m_nMenuState == IloMiloLogic.MENUSTATE.HOWTOPLAY)
		{
			num8 = 111f;
		}
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num11, (float)num12, num7, num8, ref num, ref num2, ref num3, ref num4);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hMainMenuPartArray[2].hMesh, num, num2, num3, num4);
		this.m_hMainMenuPartArray[2].hTransform.SetPositionAndRotation(new Vector3(-32f, (float)(-(float)this.GameScript.gameConfig.menuHiScoreOffset), 0f), Quaternion.identity);
		this.m_hMainMenuPartArray[2].hRenderer.enabled = true;
		this.PaintNumber(0, 6, this.m_sHighScore, (float)this.GameScript.gameConfig.menuHiScoreScoreOffsetX, (float)(-(float)this.GameScript.gameConfig.menuHiScoreOffset), 4f);
	}

	// Token: 0x060015E9 RID: 5609 RVA: 0x000BD60C File Offset: 0x000BB80C
	private bool UpdateHighScore(int nScore)
	{
		if (nScore < this.m_nHighScore)
		{
			return false;
		}
		this.m_nHighScore = nScore;
		this.m_sHighScore = this.m_nHighScore.ToString();
		return true;
	}

	// Token: 0x060015EA RID: 5610 RVA: 0x000BD634 File Offset: 0x000BB834
	private void PaintGameStart(float x, float y)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		int num5 = 112;
		int num6 = 8;
		float num7 = 138f;
		float num8 = 16f;
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num5, (float)num6, num7, num8, ref num, ref num2, ref num3, ref num4);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hHowToPlayPartArray[0].hMesh, num, num2, num3, num4);
		this.m_hHowToPlayPartArray[0].hTransform.SetPositionAndRotation(new Vector3(4f, -30f, 0f), Quaternion.identity);
		this.m_hHowToPlayPartArray[0].hRenderer.enabled = true;
		num7 = 138f;
		num8 = 24f;
		IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num5, (float)num6, num7, num8, ref num, ref num2, ref num3, ref num4);
		IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hHowToPlayPartArray[1].hMesh, num, num2, num3, num4);
		this.m_hHowToPlayPartArray[1].hTransform.SetPositionAndRotation(new Vector3(0f, -40f, 0f), Quaternion.identity);
		this.m_hHowToPlayPartArray[1].hRenderer.enabled = true;
		float num9 = 35f;
		float num10 = -37f;
		float num11 = 14f;
		this.PaintPhoto(num10, num9, 0, 4f);
		this.PaintNumber(0, 1, "1", num10 + 10f, num9 - 7f, 4f);
		this.PaintSafka(num11, num9, 0, 4f);
		this.PaintNumber(1, 2, "20", num11 + 20f, num9 - 9f, 4f);
		num9 -= 30f;
		this.PaintSafka(num10, num9, 1, 4f);
		this.PaintNumber(3, 2, "30", num10 + 20f, num9 - 9f, 4f);
		this.PaintSafka(num11, num9, 2, 4f);
		this.PaintNumber(5, 2, "50", num11 + 20f, num9 - 9f, 4f);
	}

	// Token: 0x060015EB RID: 5611 RVA: 0x000BD860 File Offset: 0x000BBA60
	private void PaintNumber(int slotStart, int slotSize, string sText, float x, float y, float rScale)
	{
		int num = sText.Length - 1;
		int num2 = 8;
		int num3 = 8;
		int num4 = 0;
		float num5 = 0f;
		float num6 = 0f;
		float num7 = 0f;
		float num8 = 0f;
		if (this.m_nMenuState == IloMiloLogic.MENUSTATE.TITLESCREEN || this.m_nMenuState == IloMiloLogic.MENUSTATE.HOWTOPLAY)
		{
			num4 = 103;
		}
		int i = num;
		int num9 = slotStart;
		int num10 = 0;
		while (i >= 0)
		{
			int num11 = (int)(sText[i] - '0');
			int num12 = 137 + num2 * num11;
			IloMiloUtils.GameObjectHandler.ConvertPBXtoSGMiniGameUVCoordinates(this.GameScript.gameConfig.GAMEMATERIAL_BACKGROUND, (float)num2, (float)num3, (float)num12, (float)num4, ref num5, ref num6, ref num7, ref num8);
			IloMiloUtils.GameObjectHandler.SetPolygonUV(this.m_hScoreArray[num9].hMesh, num5, num6, num7, num8);
			this.m_hScoreArray[num9].hTransform.SetPositionAndRotation(new Vector3(x - (float)(num2 * num10), y, 0f), Quaternion.identity);
			this.m_hScoreArray[num9].hRenderer.enabled = true;
			i--;
			num9++;
			num10++;
		}
	}

	// Token: 0x060015EC RID: 5612 RVA: 0x000BD974 File Offset: 0x000BBB74
	private void CheckIloMiloDeath(int dwRow, int dwCol)
	{
		if (this.m_dwCharPos[0, 0] == dwCol && this.m_dwCharPos[0, 1] == dwRow)
		{
			if (this.m_bIloAlive)
			{
				this.OnKill(0);
			}
			this.m_bIloAlive = false;
		}
		if (this.m_dwCharPos[1, 0] == dwCol && this.m_dwCharPos[1, 1] == dwRow)
		{
			if (this.m_bMiloAlive)
			{
				this.OnKill(1);
			}
			this.m_bMiloAlive = false;
		}
		for (int i = 0; i < 3; i++)
		{
			if (this.m_nSafkaX[i] == dwCol && this.m_nSafkaY[i] == dwRow && this.m_bSafkaAlive[i])
			{
				this.m_dwSafkaFrame[i] = 0;
				this.m_dwSafkaAnim[i] = IloMiloLogic.SAFKA_ANIM.SAFKA_ANIM_DEATH;
				this.m_bSafkaAlive[i] = false;
			}
		}
		for (int j = 0; j < 10; j++)
		{
			if (this.m_nPhotoX[j] == dwCol && this.m_nPhotoY[j] == dwRow && this.m_bPhotoAlive[j])
			{
				this.m_dwPhotoFrame[j] = 0;
				this.m_dwPhotoAnim[j] = IloMiloLogic.PHOTO_ANIM.PHOTO_ANIM_DEATH;
				this.m_bPhotoAlive[j] = false;
			}
		}
	}

	// Token: 0x060015ED RID: 5613 RVA: 0x000BDA7C File Offset: 0x000BBC7C
	private void OnKill(int dwChar)
	{
		if (dwChar == 0)
		{
			this.m_dwCharFrame[0] = 0;
			this.m_dwCharAnim[0] = IloMiloLogic.ANIMS.ANIM_DEATH;
		}
		else
		{
			this.m_dwCharFrame[1] = 0;
			this.m_dwCharAnim[1] = IloMiloLogic.ANIMS.ANIM_DEATH;
		}
		this.QueueGameAudio(this.GameScript.gameConfig.FallSound);
	}

	// Token: 0x060015EE RID: 5614 RVA: 0x000BDAC8 File Offset: 0x000BBCC8
	private void SpawnSafka()
	{
		if (!this.IsSafkaSpawnOk())
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			if (this.m_nSafkaX[i] < 0)
			{
				int num;
				int num2;
				if (global::UnityEngine.Random.Range(0, 2) == 0)
				{
					num = ((global::UnityEngine.Random.Range(0, 2) == 0) ? 0 : 6);
					num2 = global::UnityEngine.Random.Range(0, 7);
				}
				else
				{
					num = global::UnityEngine.Random.Range(0, 7);
					num2 = ((global::UnityEngine.Random.Range(0, 2) == 0) ? 0 : 6);
				}
				while (!this.IsFree(num, num2))
				{
					if (global::UnityEngine.Random.Range(0, 2) == 0)
					{
						num = ((global::UnityEngine.Random.Range(0, 2) == 0) ? 0 : 6);
						num2 = global::UnityEngine.Random.Range(0, 7);
					}
					else
					{
						num = global::UnityEngine.Random.Range(0, 7);
						num2 = ((global::UnityEngine.Random.Range(0, 2) == 0) ? 0 : 6);
					}
				}
				this.m_nSafkaX[i] = num;
				this.m_nSafkaY[i] = num2;
				this.m_dwSafkaAnim[i] = IloMiloLogic.SAFKA_ANIM.SAFKA_ANIM_SPAWN;
				this.m_dwSafkaFrame[i] = 0;
				this.m_bSafkaAlive[i] = true;
				this.m_hMiniGameSafkasArray[i].hRenderer.enabled = true;
				return;
			}
		}
	}

	// Token: 0x060015EF RID: 5615 RVA: 0x000BDBC4 File Offset: 0x000BBDC4
	private bool IsSafkaSpawnOk()
	{
		for (int i = 0; i < 7; i++)
		{
			if (this.IsFree(i, 0))
			{
				return true;
			}
			if (this.IsFree(i, 6))
			{
				return true;
			}
		}
		for (int j = 0; j < 7; j++)
		{
			if (this.IsFree(0, j))
			{
				return true;
			}
			if (this.IsFree(6, j))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060015F0 RID: 5616 RVA: 0x000BDC1C File Offset: 0x000BBE1C
	private bool IsPhotoSpawnOk()
	{
		for (int i = 1; i < 6; i++)
		{
			for (int j = 1; j < 6; j++)
			{
				if (this.IsFree(i, j))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060015F1 RID: 5617 RVA: 0x000BDC50 File Offset: 0x000BBE50
	private void SpawnPhoto()
	{
		if (!this.IsPhotoSpawnOk())
		{
			return;
		}
		for (int i = 0; i < 10; i++)
		{
			if (this.m_nPhotoX[i] < 0)
			{
				int num = global::UnityEngine.Random.Range(0, 5) + 1;
				int num2 = global::UnityEngine.Random.Range(0, 5) + 1;
				while (!this.IsFree(num, num2))
				{
					num = global::UnityEngine.Random.Range(0, 5) + 1;
					num2 = global::UnityEngine.Random.Range(0, 5) + 1;
				}
				this.m_nPhotoX[i] = num;
				this.m_nPhotoY[i] = num2;
				this.m_dwPhotoAnim[i] = IloMiloLogic.PHOTO_ANIM.PHOTO_ANIM_SPAWN;
				this.m_dwPhotoFrame[i] = 0;
				this.m_bPhotoAlive[i] = true;
				this.m_hMiniGamePhotosArray[i].hRenderer.enabled = true;
				return;
			}
		}
	}

	// Token: 0x060015F2 RID: 5618 RVA: 0x000BDCFC File Offset: 0x000BBEFC
	private bool IsFree(int dwX, int dwY)
	{
		if (this.m_dwGrid[dwY, dwX] != IloMiloLogic.CUBETYPE.TYPE_CUBE)
		{
			return false;
		}
		if (this.m_dwCharPos[0, 0] == dwX && this.m_dwCharPos[0, 1] == dwY)
		{
			return false;
		}
		if (this.m_dwCharPos[1, 0] == dwX && this.m_dwCharPos[1, 1] == dwY)
		{
			return false;
		}
		for (int i = 0; i < 3; i++)
		{
			if (this.m_nSafkaX[i] == dwX && this.m_nSafkaY[i] == dwY)
			{
				return false;
			}
		}
		for (int j = 0; j < 10; j++)
		{
			if (this.m_nPhotoX[j] == dwX && this.m_nPhotoY[j] == dwY)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060015F3 RID: 5619 RVA: 0x000BDDAC File Offset: 0x000BBFAC
	private void OnPaint()
	{
		bool flag = true;
		if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_PLAYING && this.m_dwPlayingState == IloMiloLogic.PLAYINGSTATES.PLAYING_MENU)
		{
			flag = false;
		}
		if (flag)
		{
			this.PaintBG();
		}
		int num = 19;
		int num2 = 12;
		switch (this.m_dwGameState)
		{
		case IloMiloLogic.GAMESTATES.STATE_SPLASH:
		case IloMiloLogic.GAMESTATES.STATE_GAME_START:
			break;
		case IloMiloLogic.GAMESTATES.STATE_PLAYING:
			if (this.m_dwPlayingState == IloMiloLogic.PLAYINGSTATES.PLAYING_MENU)
			{
				this.m_hIngameMenuPartArray[0].hTransform.position = new Vector3(0f, (float)(-(float)this.GameScript.gameConfig.ingameMenuContinueOffsetY), 0f);
				this.m_hIngameMenuPartArray[1].hTransform.position = new Vector3(0f, (float)(-(float)this.GameScript.gameConfig.ingameMenuQuitOffsetY), 0f);
				int num3 = Mathf.RoundToInt(this.m_hIngameMenuPartArray[0].hTransform.localScale.x);
				int num4 = this.GameScript.gameConfig.ingameMenuContinueOffsetY;
				if (this.m_hMenuNavigator.GetSelectedIndex() == 1)
				{
					num3 = Mathf.RoundToInt(this.m_hIngameMenuPartArray[1].hTransform.localScale.x);
					num4 = this.GameScript.gameConfig.ingameMenuQuitOffsetY;
				}
				int menuSelectorSpacing = this.GameScript.gameConfig.menuSelectorSpacing;
				Vector3 zero = Vector3.zero;
				zero.y = -((float)(num4 + this.GameScript.gameConfig.menuSelectorOffsetY) - 0.5f);
				zero.z = 0f;
				zero.x = (float)(-(float)(num3 / 2 + menuSelectorSpacing));
				zero.x -= 0.5f;
				this.m_hIngameMenuPartArray[2].hTransform.SetPositionAndRotation(zero, Quaternion.identity);
				zero.x = (float)(num3 / 2 + menuSelectorSpacing);
				zero.x += 0.5f;
				this.m_hIngameMenuPartArray[3].hTransform.SetPositionAndRotation(zero, Quaternion.identity);
				return;
			}
			if (this.m_dwPlayingState == IloMiloLogic.PLAYINGSTATES.PLAYING_PLAYING)
			{
				for (int i = 0; i < 7; i++)
				{
					for (int j = 0; j < 7; j++)
					{
						if (this.m_dwGrid[i, j] == IloMiloLogic.CUBETYPE.TYPE_CUBE)
						{
							if (this.m_dwShuffleState == IloMiloLogic.SHUFFLESTATES.SHUFFLE_SHUFFLE)
							{
								if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_ROWS)
								{
									if (this.m_dwShuffleRow[i] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
									{
										this.PaintCube(i, j, this.m_gridX + (float)(j * num) + (float)this.m_nFakePosOffset[i], this.m_gridY - (float)(i * num2), 0, 0);
									}
									else
									{
										this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 0);
									}
								}
								else if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_COLS)
								{
									if (this.m_dwShuffleCol[j] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
									{
										this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2) + (float)this.m_nFakePosOffset[j], 0, 0);
									}
									else
									{
										this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 0);
									}
								}
							}
							else if (this.m_dwShuffleState == IloMiloLogic.SHUFFLESTATES.SHUFFLE_INDICATE)
							{
								if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_ROWS)
								{
									if (this.m_dwShuffleRow[i] == IloMiloLogic.ROWSTATES.ROWSTATE_LEFT && this.m_bBlink)
									{
										if (j == 0)
										{
											this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 2, 2);
										}
										else
										{
											this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 2);
										}
									}
									else if (this.m_dwShuffleRow[i] == IloMiloLogic.ROWSTATES.ROWSTATE_RIGHT && this.m_bBlink)
									{
										if (j == 6)
										{
											this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 2, 2);
										}
										else
										{
											this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 1, 2);
										}
									}
									else
									{
										this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 0);
									}
								}
								else if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_COLS)
								{
									if (this.m_dwShuffleCol[j] == IloMiloLogic.ROWSTATES.ROWSTATE_RIGHT && this.m_bBlink)
									{
										if (i == 6)
										{
											this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 2, 2);
										}
										else
										{
											this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 1);
										}
									}
									else if (this.m_dwShuffleCol[j] == IloMiloLogic.ROWSTATES.ROWSTATE_LEFT && this.m_bBlink)
									{
										if (i == 0)
										{
											this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 2, 2);
										}
										else
										{
											this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 1, 1);
										}
									}
									else
									{
										this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 0);
									}
								}
							}
							else if (this.m_dwShuffleState == IloMiloLogic.SHUFFLESTATES.SHUFFLE_PRESHUFFLE)
							{
								if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_ROWS)
								{
									if (this.m_dwShuffleRow[i] == IloMiloLogic.ROWSTATES.ROWSTATE_RIGHT)
									{
										if (j == 6)
										{
											this.PaintAnimatedCube(j, i, 0);
											this.CheckIloMiloDeath(i, j);
										}
										else
										{
											this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 0);
										}
									}
									else if (this.m_dwShuffleRow[i] == IloMiloLogic.ROWSTATES.ROWSTATE_LEFT)
									{
										if (j == 0)
										{
											this.PaintAnimatedCube(j, i, 0);
											this.CheckIloMiloDeath(i, j);
										}
										else
										{
											this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 0);
										}
									}
									else
									{
										this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 0);
									}
								}
								else if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_COLS)
								{
									if (this.m_dwShuffleCol[j] == IloMiloLogic.ROWSTATES.ROWSTATE_RIGHT)
									{
										if (i == 6)
										{
											this.PaintAnimatedCube(j, i, 0);
											this.CheckIloMiloDeath(i, j);
										}
										else
										{
											this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 0);
										}
									}
									else if (this.m_dwShuffleCol[j] == IloMiloLogic.ROWSTATES.ROWSTATE_LEFT)
									{
										if (i == 0)
										{
											this.PaintAnimatedCube(j, i, 0);
											this.CheckIloMiloDeath(i, j);
										}
										else
										{
											this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 0);
										}
									}
									else
									{
										this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 0);
									}
								}
							}
							else if (this.m_dwShuffleState == IloMiloLogic.SHUFFLESTATES.SHUFFLE_POSTSHUFFLE)
							{
								if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_ROWS)
								{
									if (this.m_dwShuffleRow[i] == IloMiloLogic.ROWSTATES.ROWSTATE_LEFT)
									{
										if (j == 6)
										{
											this.PaintAnimatedCube(j, i, 3);
										}
										else
										{
											this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 0);
										}
									}
									else if (this.m_dwShuffleRow[i] == IloMiloLogic.ROWSTATES.ROWSTATE_RIGHT)
									{
										if (j == 0)
										{
											this.PaintAnimatedCube(j, i, 3);
										}
										else
										{
											this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 0);
										}
									}
									else
									{
										this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 0);
									}
								}
								else if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_COLS)
								{
									if (this.m_dwShuffleCol[j] == IloMiloLogic.ROWSTATES.ROWSTATE_LEFT)
									{
										if (i == 6)
										{
											this.PaintAnimatedCube(j, i, 3);
										}
										else
										{
											this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 0);
										}
									}
									else if (this.m_dwShuffleCol[j] == IloMiloLogic.ROWSTATES.ROWSTATE_RIGHT)
									{
										if (i == 0)
										{
											this.PaintAnimatedCube(j, i, 3);
										}
										else
										{
											this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 0);
										}
									}
									else
									{
										this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 0);
									}
								}
							}
							else
							{
								this.PaintCube(i, j, this.m_gridX + (float)(j * num), this.m_gridY - (float)(i * num2), 0, 0);
							}
						}
					}
				}
			}
			break;
		case IloMiloLogic.GAMESTATES.STATE_GAMEOVER:
		{
			for (int k = 0; k < 7; k++)
			{
				for (int l = 0; l < 7; l++)
				{
					if (this.m_dwGrid[k, l] == IloMiloLogic.CUBETYPE.TYPE_CUBE)
					{
						if (this.m_tStateTime > 0f)
						{
							this.PaintAnimatedCube(l, k, 0);
						}
						else
						{
							this.PaintCube(k, l, this.m_gridX + (float)(l * num), this.m_gridY - (float)(k * num2), 0, 0);
						}
					}
				}
			}
			return;
		}
		default:
			return;
		}
	}

	// Token: 0x060015F4 RID: 5620 RVA: 0x000BE6DC File Offset: 0x000BC8DC
	private void OnPostPaint()
	{
		switch (this.m_dwGameState)
		{
		case IloMiloLogic.GAMESTATES.STATE_SPLASH:
			this.PaintSplash(500f, 300f);
			this.PaintHUD(640f, 360f);
			return;
		case IloMiloLogic.GAMESTATES.STATE_GAME_START:
			this.PaintGameStart(500f, 300f);
			this.PaintHUD(640f, 360f);
			return;
		case IloMiloLogic.GAMESTATES.STATE_PLAYING:
		case IloMiloLogic.GAMESTATES.STATE_GAMEOVER:
		{
			if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_PLAYING && this.m_dwPlayingState == IloMiloLogic.PLAYINGSTATES.PLAYING_MENU)
			{
				return;
			}
			int num = 19;
			int num2 = 12;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int[] array = new int[3];
			int[] array2 = new int[3];
			int[] array3 = new int[10];
			int[] array4 = new int[10];
			for (int i = 0; i < 3; i++)
			{
				array[i] = (array2[i] = 0);
			}
			for (int j = 0; j < 10; j++)
			{
				array3[j] = (array4[j] = 0);
			}
			if (this.m_dwShuffleState == IloMiloLogic.SHUFFLESTATES.SHUFFLE_SHUFFLE)
			{
				if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_ROWS)
				{
					if (this.m_dwShuffleRow[this.m_dwCharPos[0, 1]] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
					{
						num3 = this.m_nFakePosOffset[this.m_dwCharPos[0, 1]];
					}
					if (this.m_dwShuffleRow[this.m_dwCharPos[1, 1]] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
					{
						num5 = this.m_nFakePosOffset[this.m_dwCharPos[1, 1]];
					}
					for (int k = 0; k < 3; k++)
					{
						if (this.m_nSafkaY[k] != -1 && this.m_dwShuffleRow[this.m_nSafkaY[k]] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
						{
							array[k] = this.m_nFakePosOffset[this.m_nSafkaY[k]];
						}
					}
					for (int l = 0; l < 10; l++)
					{
						if (this.m_nPhotoY[l] != -1 && this.m_dwShuffleRow[this.m_nPhotoY[l]] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
						{
							array3[l] = this.m_nFakePosOffset[this.m_nPhotoY[l]];
						}
					}
				}
				else if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_COLS)
				{
					if (this.m_dwShuffleCol[this.m_dwCharPos[0, 0]] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
					{
						num4 = this.m_nFakePosOffset[this.m_dwCharPos[0, 0]];
					}
					if (this.m_dwShuffleCol[this.m_dwCharPos[1, 0]] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
					{
						num6 = this.m_nFakePosOffset[this.m_dwCharPos[1, 0]];
					}
					for (int m = 0; m < 3; m++)
					{
						if (this.m_nSafkaX[m] != -1 && this.m_dwShuffleCol[this.m_nSafkaX[m]] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
						{
							array2[m] = this.m_nFakePosOffset[this.m_nSafkaX[m]];
						}
					}
					for (int n = 0; n < 10; n++)
					{
						if (this.m_nPhotoX[n] != -1 && this.m_dwShuffleCol[this.m_nPhotoX[n]] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
						{
							array4[n] = this.m_nFakePosOffset[this.m_nPhotoX[n]];
						}
					}
				}
			}
			if (!this.m_bIloAlive)
			{
				num4 = (num3 = 0);
			}
			if (!this.m_bMiloAlive)
			{
				num6 = (num5 = 0);
			}
			float num7 = 20f;
			for (int num8 = 0; num8 < 7; num8++)
			{
				if (this.m_dwCharPos[0, 1] == num8)
				{
					if (this.m_tTimeSinceMoveChar[0] > 0.05f)
					{
						this.PaintIloMilo(this.m_gridX + (float)(this.m_dwCharPos[0, 0] * num) + (float)num3, this.m_gridY - (float)(this.m_dwCharPos[0, 1] * num2) + (float)num4 + num7, IloMiloLogic.CHAR.ILO);
					}
					else
					{
						int num9 = this.m_dwCharPos[0, 0] * num - this.m_dwOldCharPos[0, 0] * num;
						int num10 = this.m_dwCharPos[0, 1] * num2 - this.m_dwOldCharPos[0, 1] * num2;
						switch (this.m_dwCharAnim[0])
						{
						case IloMiloLogic.ANIMS.ANIM_FRONT:
						case IloMiloLogic.ANIMS.ANIM_BACK:
						{
							int num11 = this.m_dwOldCharPos[0, 1] * num2 + (int)((float)num10 * 0.5f);
							this.PaintIloMilo(this.m_gridX + (float)(this.m_dwCharPos[0, 0] * num) + (float)num3, this.m_gridY - (float)num11 + (float)num4 + num7, IloMiloLogic.CHAR.ILO);
							break;
						}
						case IloMiloLogic.ANIMS.ANIM_LEFT:
						case IloMiloLogic.ANIMS.ANIM_RIGHT:
						{
							int num12 = this.m_dwOldCharPos[0, 0] * num + (int)((float)num9 * 0.5f);
							this.PaintIloMilo(this.m_gridX + (float)num12 + (float)num3, this.m_gridY - (float)(this.m_dwCharPos[0, 1] * num2) + (float)num4 + num7, IloMiloLogic.CHAR.ILO);
							break;
						}
						default:
							this.PaintIloMilo(this.m_gridX + (float)(this.m_dwCharPos[0, 0] * num) + (float)num3, this.m_gridY - (float)(this.m_dwCharPos[0, 1] * num2) + (float)num4 + num7, IloMiloLogic.CHAR.ILO);
							break;
						}
					}
				}
				if (this.m_dwCharPos[1, 1] == num8)
				{
					if (this.m_tTimeSinceMoveChar[1] > 0.05f)
					{
						this.PaintIloMilo(this.m_gridX + (float)(this.m_dwCharPos[1, 0] * num) + (float)num5, this.m_gridY - (float)(this.m_dwCharPos[1, 1] * num2) + (float)num6 + num7, IloMiloLogic.CHAR.MILO);
					}
					else
					{
						int num13 = this.m_dwCharPos[1, 0] * num - this.m_dwOldCharPos[1, 0] * num;
						int num14 = this.m_dwCharPos[1, 1] * num2 - this.m_dwOldCharPos[1, 1] * num2;
						switch (this.m_dwCharAnim[1])
						{
						case IloMiloLogic.ANIMS.ANIM_FRONT:
						case IloMiloLogic.ANIMS.ANIM_BACK:
						{
							int num15 = this.m_dwOldCharPos[1, 1] * num2 + (int)((float)num14 * 0.5f);
							this.PaintIloMilo(this.m_gridX + (float)(this.m_dwCharPos[1, 0] * num) + (float)num5, this.m_gridY - (float)num15 + (float)num6 + num7, IloMiloLogic.CHAR.MILO);
							break;
						}
						case IloMiloLogic.ANIMS.ANIM_LEFT:
						case IloMiloLogic.ANIMS.ANIM_RIGHT:
						{
							int num16 = this.m_dwOldCharPos[1, 0] * num + (int)((float)num13 * 0.5f);
							this.PaintIloMilo(this.m_gridX + (float)num16 + (float)num5, this.m_gridY - (float)(this.m_dwCharPos[1, 1] * num2) + (float)num6 + num7, IloMiloLogic.CHAR.MILO);
							break;
						}
						default:
							this.PaintIloMilo(this.m_gridX + (float)(this.m_dwCharPos[1, 0] * num) + (float)num5, this.m_gridY - (float)(this.m_dwCharPos[1, 1] * num2) + (float)num6 + num7, IloMiloLogic.CHAR.MILO);
							break;
						}
					}
				}
				for (int num17 = 0; num17 < 3; num17++)
				{
					if (this.m_nSafkaX[num17] != -1 && this.m_nSafkaY[num17] == num8)
					{
						this.PaintSafka(this.m_gridX + (float)(this.m_nSafkaX[num17] * num) + (float)array[num17], this.m_gridY - (float)(this.m_nSafkaY[num17] * num2) + (float)array2[num17] + num7, num17, 4f);
					}
				}
				for (int num18 = 0; num18 < 10; num18++)
				{
					if (this.m_nPhotoX[num18] != -1 && this.m_nPhotoY[num18] == num8)
					{
						this.PaintPhoto(this.m_gridX + (float)(this.m_nPhotoX[num18] * num) + (float)array3[num18], this.m_gridY - (float)(this.m_nPhotoY[num18] * num2) + (float)array4[num18] + num7, num18, 4f);
					}
				}
			}
			if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_GAMEOVER && this.m_tStateTime > 2f)
			{
				float num19 = Mathf.Min(6f, 6f * (Mathf.Max(0f, this.m_tStateTime - 2f) * 8f) - 35f);
				this.PaintSeb(0f, num19 - 18f);
			}
			this.PaintHUD(0f, 0f);
			return;
		}
		default:
			return;
		}
	}

	// Token: 0x060015F5 RID: 5621 RVA: 0x000BEE9C File Offset: 0x000BD09C
	public void OnUpdate(float fDeltaTime)
	{
		if (!this.m_bInitiated)
		{
			return;
		}
		this.m_fMenuStateTimer += fDeltaTime;
		SGMenuNavigator.INPUTDIR inputdir;
		this.m_hGameNavigator.Update(fDeltaTime, out inputdir);
		this.UpdateGame(fDeltaTime, inputdir);
		this.OnPaint();
		this.OnPostPaint();
		this.ProcessPlaybackQueue();
	}

	// Token: 0x060015F6 RID: 5622 RVA: 0x000BEEEC File Offset: 0x000BD0EC
	private void UpdateGame(float fDeltaTime, SGMenuNavigator.INPUTDIR nInputDir)
	{
		SGGameInput gameInput = SGFW.GameInput;
		bool actionDown = FuzzyGameState.LoreleiState.l_hLoreleiInput.GetActionDown(LoreleiInput.Action.Interact);
		if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_PLAYING)
		{
			IloMiloLogic.PLAYINGSTATES dwPlayingState = this.m_dwPlayingState;
			if (dwPlayingState != IloMiloLogic.PLAYINGSTATES.PLAYING_PLAYING)
			{
				if (dwPlayingState == IloMiloLogic.PLAYINGSTATES.PLAYING_MENU)
				{
					if (this.m_hMenuNavigator.Update(fDeltaTime))
					{
						this.QueueGameAudio(this.GameScript.gameConfig.MenuSelectionChange);
					}
					else if (actionDown)
					{
						int selectedIndex = this.m_hMenuNavigator.GetSelectedIndex();
						if (selectedIndex != 0)
						{
							if (selectedIndex == 1)
							{
								this.QueueGameAudio(this.GameScript.gameConfig.IngameMenuQuit);
								this.SetGameState(IloMiloLogic.GAMESTATES.STATE_SPLASH);
								this.m_bAllowInput = true;
								this.m_bFirePressed = false;
							}
						}
						else
						{
							this.QueueGameAudio(this.GameScript.gameConfig.IngameMenuContinue);
							this.GotoPlayingState(IloMiloLogic.PLAYINGSTATES.PLAYING_PLAYING);
						}
					}
				}
			}
			else if (actionDown && this.m_bIloAlive && this.m_bMiloAlive)
			{
				this.GotoPlayingState(IloMiloLogic.PLAYINGSTATES.PLAYING_MENU);
				this.QueueGameAudio(this.GameScript.gameConfig.Pause);
			}
			if (this.m_dwPlayingState == IloMiloLogic.PLAYINGSTATES.PLAYING_MENU)
			{
				return;
			}
		}
		this.m_tStateTime += fDeltaTime;
		this.m_tBlinkTimer += fDeltaTime;
		this.m_tLevelTimer += fDeltaTime;
		this.m_fTimeSinceTileMoveSound += fDeltaTime;
		this.m_gridY = this.GRID_Y + 0f;
		if (this.m_tLevelTimer > 20f && this.m_dwLevel < 9 && this.m_dwShuffleState == IloMiloLogic.SHUFFLESTATES.SHUFFLE_IDLE)
		{
			this.m_dwLevel++;
			this.m_tLevelTimer = 0f;
			this.m_tTimeBetweenShuffles = IloMiloLogic.m_tShuffleDelays[this.m_dwLevel];
			this.m_dwNumberOfShuffles = IloMiloLogic.m_dwShuffleRowCount[this.m_dwLevel];
			this.m_rShuffleSpeed = IloMiloLogic.m_rShuffleSpeeds[this.m_dwLevel];
			this.m_tCubeDeathTime = 0.5f / this.m_rShuffleSpeed;
			this.m_tCubeSpawnTime = 0.5f / this.m_rShuffleSpeed;
			if (this.m_dwLevel == 4)
			{
				this.m_bSwitcheroo = true;
			}
		}
		if (this.m_tBlinkTimer > this.m_tBlinkFrequency)
		{
			this.m_bBlink = !this.m_bBlink;
			this.m_tBlinkTimer = 0f;
		}
		float axis = gameInput.GetAxis("HInput_MOVE", false);
		float axis2 = gameInput.GetAxis("VInput_MOVE", false);
		bool flag = false;
		if (axis > 0.5f || nInputDir == SGMenuNavigator.INPUTDIR.RIGHT)
		{
			flag = true;
			if (this.m_bAllowInput)
			{
				this.GoRight(true, true, true);
			}
		}
		else if (axis < -0.5f || nInputDir == SGMenuNavigator.INPUTDIR.LEFT)
		{
			flag = true;
			if (this.m_bAllowInput)
			{
				this.GoLeft(true, true, true);
			}
		}
		else if (axis2 > 0.5f || nInputDir == SGMenuNavigator.INPUTDIR.UP)
		{
			flag = true;
			if (this.m_bAllowInput)
			{
				this.GoUp(true, true, true);
			}
		}
		else if (axis2 < -0.5f || nInputDir == SGMenuNavigator.INPUTDIR.DOWN)
		{
			flag = true;
			if (this.m_bAllowInput)
			{
				this.GoDown(true, true, true);
			}
		}
		if (!flag)
		{
			this.m_bAllowInput = true;
			this.m_tInputTimer = 0f;
		}
		if (!this.m_bAllowInput)
		{
			this.m_tInputTimer += fDeltaTime;
			if (this.m_tInputTimer > 0.3f)
			{
				this.m_bAllowInput = true;
				this.m_tInputTimer = 0f;
			}
		}
		float num = -1f;
		if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_SPLASH)
		{
			num = 0.1f;
		}
		else if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_GAMEOVER)
		{
			num = this.GameScript.gameConfig.delayGameOver;
		}
		if (this.m_tStateTime > num)
		{
			if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_SPLASH && this.m_hMenuNavigator.Update(fDeltaTime))
			{
				this.QueueGameAudio(this.GameScript.gameConfig.MenuSelectionChange);
			}
			if (!this.m_bFirePressed && actionDown)
			{
				this.Fire();
				this.m_bFirePressed = true;
			}
		}
		if (actionDown)
		{
			this.m_bFirePressed = false;
		}
		if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_PLAYING)
		{
			this.TickAnimations(fDeltaTime);
			this.m_tTimeSinceMoveChar[0] += fDeltaTime;
			this.m_tTimeSinceMoveChar[1] += fDeltaTime;
			this.m_tTimeSinceShuffle += fDeltaTime;
			if (this.m_dwNumberOfShuffles > 0 && this.m_tTimeSinceShuffle > this.m_tTimeBetweenShuffles / 2f && this.m_dwShuffleState == IloMiloLogic.SHUFFLESTATES.SHUFFLE_IDLE)
			{
				this.BeginShuffle();
			}
			this.m_tTimeUntilSafkaSpawn -= fDeltaTime;
			if (this.m_tTimeUntilSafkaSpawn < 0f && this.m_dwShuffleState == IloMiloLogic.SHUFFLESTATES.SHUFFLE_IDLE)
			{
				this.SpawnSafka();
				this.m_tTimeUntilSafkaSpawn = 10f;
			}
			this.m_tTimeUntilPhotoSpawn -= fDeltaTime;
			if (this.m_tTimeUntilPhotoSpawn < 0f && (this.m_dwShuffleState == IloMiloLogic.SHUFFLESTATES.SHUFFLE_IDLE || this.m_dwShuffleState == IloMiloLogic.SHUFFLESTATES.SHUFFLE_INDICATE))
			{
				this.SpawnPhoto();
				this.m_tTimeUntilPhotoSpawn = 0.5f;
			}
			if (this.m_dwShuffleState != IloMiloLogic.SHUFFLESTATES.SHUFFLE_IDLE)
			{
				this.TickShuffle(fDeltaTime);
				return;
			}
		}
		else if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_GAMEOVER)
		{
			this.TickAnimations(fDeltaTime);
			if (this.m_tStateTime > 1f && !this.m_bSebLaughed)
			{
				this.m_bSebLaughed = true;
				this.QueueGameAudio(this.GameScript.gameConfig.GameOverSound);
			}
			if (this.m_tStateTime > 500f)
			{
				this.SetGameState(IloMiloLogic.GAMESTATES.STATE_SPLASH);
				return;
			}
		}
		else
		{
			if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_SPLASH)
			{
				this.TickAnimations(fDeltaTime);
				return;
			}
			if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_GAME_START)
			{
				this.TickAnimations(fDeltaTime);
				if (this.m_tStateTime > 3f)
				{
					this.SetGameState(IloMiloLogic.GAMESTATES.STATE_PLAYING);
				}
			}
		}
	}

	// Token: 0x060015F7 RID: 5623 RVA: 0x000BF418 File Offset: 0x000BD618
	private void TickAnimations(float nDeltaTimeMs)
	{
		this.m_tTimeSinceIloMiloAnimTick += nDeltaTimeMs;
		if (this.m_tTimeSinceIloMiloAnimTick > 1f / (float)IloMiloLogic.m_dwFPS)
		{
			this.m_tTimeSinceIloMiloAnimTick = 0f;
			this.m_dwCharFrame[0]++;
			if (this.m_dwCharAnim[0] >= IloMiloLogic.ANIMS.ANIM_FRONT && this.m_dwCharAnim[0] <= IloMiloLogic.ANIMS.ANIM_RIGHT)
			{
				if (this.m_dwCharFrame[0] > 7)
				{
					this.m_dwCharFrame[0] = 0;
				}
			}
			else if (this.m_dwCharAnim[0] == IloMiloLogic.ANIMS.ANIM_DEATH && this.m_dwCharFrame[0] > 3)
			{
				this.m_dwCharFrame[0] = 3;
				this.m_hMiniGameIloMiloArray[0].hRenderer.enabled = false;
			}
			this.m_dwCharFrame[1]++;
			if (this.m_dwCharAnim[1] >= IloMiloLogic.ANIMS.ANIM_FRONT && this.m_dwCharAnim[1] <= IloMiloLogic.ANIMS.ANIM_RIGHT)
			{
				if (this.m_dwCharFrame[1] > 7)
				{
					this.m_dwCharFrame[1] = 0;
				}
			}
			else if (this.m_dwCharAnim[1] == IloMiloLogic.ANIMS.ANIM_DEATH && this.m_dwCharFrame[1] > 3)
			{
				this.m_dwCharFrame[1] = 3;
				this.m_hMiniGameIloMiloArray[1].hRenderer.enabled = false;
			}
			if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_GAMEOVER)
			{
				this.m_dwSebFrame++;
				if (this.m_dwSebFrame > 1)
				{
					this.m_dwSebFrame = 0;
				}
			}
			for (int i = 0; i < 3; i++)
			{
				this.m_dwSafkaFrame[i]++;
				switch (this.m_dwSafkaAnim[i])
				{
				case IloMiloLogic.SAFKA_ANIM.SAFKA_ANIM_SPAWN:
					if (this.m_dwSafkaFrame[i] >= 4)
					{
						this.m_dwSafkaFrame[i] = 0;
						this.m_dwSafkaAnim[i] = IloMiloLogic.SAFKA_ANIM.SAFKA_ANIM_IDLE;
					}
					break;
				case IloMiloLogic.SAFKA_ANIM.SAFKA_ANIM_IDLE:
					if (this.m_dwSafkaFrame[i] >= 4)
					{
						this.m_dwSafkaFrame[i] = 0;
					}
					break;
				case IloMiloLogic.SAFKA_ANIM.SAFKA_ANIM_DEATH:
					if (this.m_dwSafkaFrame[i] >= 3 && this.m_nSafkaX[i] >= 0 && this.m_nSafkaY[i] >= 0)
					{
						this.m_dwSafkaFrame[i] = 2;
						this.m_nSafkaX[i] = -1;
						this.m_nSafkaY[i] = -1;
						this.m_hMiniGameSafkasArray[i].hRenderer.enabled = false;
					}
					break;
				}
			}
			for (int j = 0; j < 10; j++)
			{
				this.m_dwPhotoFrame[j]++;
				switch (this.m_dwPhotoAnim[j])
				{
				case IloMiloLogic.PHOTO_ANIM.PHOTO_ANIM_SPAWN:
					if (this.m_dwPhotoFrame[j] >= 2)
					{
						this.m_dwPhotoFrame[j] = 0;
						this.m_dwPhotoAnim[j] = IloMiloLogic.PHOTO_ANIM.PHOTO_ANIM_IDLE;
					}
					break;
				case IloMiloLogic.PHOTO_ANIM.PHOTO_ANIM_IDLE:
					if (this.m_dwPhotoFrame[j] >= 6)
					{
						this.m_dwPhotoFrame[j] = 0;
					}
					break;
				case IloMiloLogic.PHOTO_ANIM.PHOTO_ANIM_DEATH:
					if (this.m_dwPhotoFrame[j] >= 3)
					{
						this.m_dwPhotoFrame[j] = 2;
						this.m_nPhotoX[j] = -1;
						this.m_nPhotoY[j] = -1;
						this.m_hMiniGamePhotosArray[j].hRenderer.enabled = false;
					}
					break;
				}
			}
		}
		for (int k = 0; k < 7; k++)
		{
			for (int l = 0; l < 7; l++)
			{
				this.m_tTimeSinceCubeAnimTick[k, l] += nDeltaTimeMs;
				if (this.m_tTimeSinceCubeAnimTick[k, l] > this.m_tCubeDeathTime / 4f)
				{
					this.m_tTimeSinceCubeAnimTick[k, l] = 0f;
					this.m_dwCubeAnimFrame[k, l]++;
					if (this.m_dwCubeAnimFrame[k, l] > 4)
					{
						this.m_dwCubeAnimFrame[k, l] = 4;
					}
				}
				if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_GAMEOVER && this.m_tTimeSinceCubeAnimTick[k, l] >= 0f)
				{
					this.CheckIloMiloDeath(l, k);
				}
			}
		}
	}

	// Token: 0x060015F8 RID: 5624 RVA: 0x000BF7A0 File Offset: 0x000BD9A0
	private void ResetCubeAnimations()
	{
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 7; j++)
			{
				this.m_dwCubeAnimFrame[i, j] = 0;
				this.m_tTimeSinceCubeAnimTick[i, j] = 0f;
			}
		}
	}

	// Token: 0x060015F9 RID: 5625 RVA: 0x000BF7E5 File Offset: 0x000BD9E5
	private void ResetBlink()
	{
		this.m_bBlink = true;
		this.m_tBlinkTimer = 0f;
	}

	// Token: 0x060015FA RID: 5626 RVA: 0x000BF7FC File Offset: 0x000BD9FC
	private void BeginShuffle()
	{
		this.m_dwShuffleState = IloMiloLogic.SHUFFLESTATES.SHUFFLE_INDICATE;
		int num = 1 + global::UnityEngine.Random.Range(0, 2);
		for (int i = 0; i < 7; i++)
		{
			this.m_nFakePosOffset[i] = 0;
			this.m_rPosOffset[i] = 0f;
		}
		this.m_tTimeSinceShuffle = 0f;
		this.ResetBlink();
		int j = 0;
		if (global::UnityEngine.Random.Range(0, 2) == 0)
		{
			this.m_dwShuffleMode = IloMiloLogic.SHUFFLEMODES.SHUFFLING_ROWS;
			while (j < this.m_dwNumberOfShuffles)
			{
				int num2 = global::UnityEngine.Random.Range(0, 7);
				if (this.m_dwShuffleRow[num2] == IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
				{
					if (this.m_bSwitcheroo)
					{
						this.m_dwShuffleRow[num2] = IloMiloLogic.ROWSTATES.ROWSTATE_RIGHT + global::UnityEngine.Random.Range(0, 2);
					}
					else
					{
						this.m_dwShuffleRow[num2] = (IloMiloLogic.ROWSTATES)num;
					}
					j++;
				}
			}
			return;
		}
		this.m_dwShuffleMode = IloMiloLogic.SHUFFLEMODES.SHUFFLING_COLS;
		while (j < this.m_dwNumberOfShuffles)
		{
			int num3 = global::UnityEngine.Random.Range(0, 7);
			if (this.m_dwShuffleCol[num3] == IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
			{
				if (this.m_bSwitcheroo)
				{
					this.m_dwShuffleCol[num3] = IloMiloLogic.ROWSTATES.ROWSTATE_RIGHT + global::UnityEngine.Random.Range(0, 2);
				}
				else
				{
					this.m_dwShuffleCol[num3] = (IloMiloLogic.ROWSTATES)num;
				}
				j++;
			}
		}
	}

	// Token: 0x060015FB RID: 5627 RVA: 0x000BF8F8 File Offset: 0x000BDAF8
	private void RemoveCube(int dwX, int dwY)
	{
		this.m_dwGrid[dwX, dwY] = IloMiloLogic.CUBETYPE.TYPE_EMPTY;
		this.m_hMiniGameGrid2DArray[dwX, dwY].hRenderer.enabled = false;
		for (int i = 0; i < 3; i++)
		{
			if (this.m_nSafkaX[i] == dwY && this.m_nSafkaY[i] == dwX)
			{
				this.m_nSafkaX[i] = -1;
				this.m_nSafkaY[i] = -1;
				this.m_hMiniGameSafkasArray[i].hRenderer.enabled = false;
			}
		}
		for (int j = 0; j < 10; j++)
		{
			if (this.m_nPhotoX[j] == dwY && this.m_nPhotoY[j] == dwX)
			{
				this.m_nPhotoX[j] = -1;
				this.m_nPhotoY[j] = -1;
				this.m_hMiniGamePhotosArray[j].hRenderer.enabled = false;
			}
		}
	}

	// Token: 0x060015FC RID: 5628 RVA: 0x000BF9BC File Offset: 0x000BDBBC
	private void TickShuffle(float nDeltaTimeMs)
	{
		switch (this.m_dwShuffleState)
		{
		case IloMiloLogic.SHUFFLESTATES.SHUFFLE_INDICATE:
			if (this.m_tTimeSinceShuffle > this.m_tTimeBetweenShuffles)
			{
				this.m_dwShuffleState = IloMiloLogic.SHUFFLESTATES.SHUFFLE_PRESHUFFLE;
				this.m_tTimeSinceShuffle = 0f;
				this.ResetCubeAnimations();
				return;
			}
			break;
		case IloMiloLogic.SHUFFLESTATES.SHUFFLE_PRESHUFFLE:
			if (this.m_tTimeSinceShuffle > this.m_tCubeDeathTime)
			{
				for (int i = 0; i < 7; i++)
				{
					for (int j = 0; j < 7; j++)
					{
						if (this.m_dwGrid[i, j] == IloMiloLogic.CUBETYPE.TYPE_CUBE)
						{
							if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_ROWS)
							{
								if (this.m_dwShuffleRow[i] == IloMiloLogic.ROWSTATES.ROWSTATE_RIGHT)
								{
									if (j == 6)
									{
										this.RemoveCube(i, j);
									}
								}
								else if (this.m_dwShuffleRow[i] == IloMiloLogic.ROWSTATES.ROWSTATE_LEFT && j == 0)
								{
									this.RemoveCube(i, j);
								}
							}
							else if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_COLS)
							{
								if (this.m_dwShuffleCol[j] == IloMiloLogic.ROWSTATES.ROWSTATE_RIGHT)
								{
									if (i == 6)
									{
										this.RemoveCube(i, j);
									}
								}
								else if (this.m_dwShuffleCol[j] == IloMiloLogic.ROWSTATES.ROWSTATE_LEFT && i == 0)
								{
									this.RemoveCube(i, j);
								}
							}
						}
					}
				}
				this.m_dwShuffleState = IloMiloLogic.SHUFFLESTATES.SHUFFLE_SHUFFLE;
				if (!this.m_bIloAlive || !this.m_bMiloAlive)
				{
					this.SetGameState(IloMiloLogic.GAMESTATES.STATE_GAMEOVER);
				}
				this.m_fTimeSinceTileMoveSound = 0f;
				this.QueueGameAudio(this.GameScript.gameConfig.TileMoveSound);
				return;
			}
			break;
		case IloMiloLogic.SHUFFLESTATES.SHUFFLE_SHUFFLE:
		{
			bool flag = false;
			float num = nDeltaTimeMs * this.m_rShuffleSpeed;
			for (int k = 0; k < 7; k++)
			{
				if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_ROWS)
				{
					if (this.m_dwShuffleRow[k] == IloMiloLogic.ROWSTATES.ROWSTATE_RIGHT)
					{
						this.m_rPosOffset[k] += num;
					}
					else
					{
						this.m_rPosOffset[k] -= num;
					}
					float num2 = this.m_rPosOffset[k] * 19f / 4f;
					this.m_nFakePosOffset[k] = Mathf.RoundToInt(num2) * 4;
				}
				else
				{
					if (this.m_dwShuffleCol[k] == IloMiloLogic.ROWSTATES.ROWSTATE_RIGHT)
					{
						this.m_rPosOffset[k] -= num;
					}
					else
					{
						this.m_rPosOffset[k] += num;
					}
					float num3 = this.m_rPosOffset[k] * 12f / 4f;
					this.m_nFakePosOffset[k] = Mathf.RoundToInt(num3) * 4;
				}
				if (this.m_rPosOffset[k] > 1f || this.m_rPosOffset[k] < -1f)
				{
					this.m_rPosOffset[k] = ((this.m_rPosOffset[k] > 0f) ? 1f : (-1f));
					if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_ROWS)
					{
						this.m_nFakePosOffset[k] = (int)this.m_rPosOffset[k] * 19;
					}
					else
					{
						this.m_nFakePosOffset[k] = (int)this.m_rPosOffset[k] * 12;
					}
					flag = true;
				}
			}
			if (flag)
			{
				this.m_gridX = -57f;
				this.m_gridY = this.GRID_Y;
				this.m_tShakeTimer = 0f;
				if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_ROWS)
				{
					for (int l = 0; l < 7; l++)
					{
						if (this.m_dwShuffleRow[l] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
						{
							if (this.m_rPosOffset[l] > 0f)
							{
								IloMiloUtils.SGGameObject sggameObject = this.m_hMiniGameGrid2DArray[l, 6];
								for (int m = 6; m > 0; m--)
								{
									this.m_dwGrid[l, m] = this.m_dwGrid[l, m - 1];
									this.m_hMiniGameGrid2DArray[l, m] = this.m_hMiniGameGrid2DArray[l, m - 1];
								}
								this.m_dwGrid[l, 0] = ((global::UnityEngine.Random.Range(0f, 1f) < 0.5f) ? IloMiloLogic.CUBETYPE.TYPE_CUBE : IloMiloLogic.CUBETYPE.TYPE_EMPTY);
								this.m_hMiniGameGrid2DArray[l, 0] = sggameObject;
							}
							else
							{
								IloMiloUtils.SGGameObject sggameObject2 = this.m_hMiniGameGrid2DArray[l, 0];
								for (int n = 0; n < 6; n++)
								{
									this.m_dwGrid[l, n] = this.m_dwGrid[l, n + 1];
									this.m_hMiniGameGrid2DArray[l, n] = this.m_hMiniGameGrid2DArray[l, n + 1];
								}
								this.m_dwGrid[l, 6] = ((global::UnityEngine.Random.Range(0f, 1f) < 0.5f) ? IloMiloLogic.CUBETYPE.TYPE_CUBE : IloMiloLogic.CUBETYPE.TYPE_EMPTY);
								this.m_hMiniGameGrid2DArray[l, 6] = sggameObject2;
							}
						}
					}
					if (this.m_dwShuffleRow[this.m_dwCharPos[0, 1]] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
					{
						if (this.m_rPosOffset[this.m_dwCharPos[0, 1]] > 0f)
						{
							this.GoRight(true, false, false);
						}
						else
						{
							this.GoLeft(true, false, false);
						}
					}
					if (this.m_dwShuffleRow[this.m_dwCharPos[1, 1]] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
					{
						if (this.m_rPosOffset[this.m_dwCharPos[1, 1]] > 0f)
						{
							this.GoRight(false, true, false);
						}
						else
						{
							this.GoLeft(false, true, false);
						}
					}
					for (int num4 = 0; num4 < 3; num4++)
					{
						if (this.m_nSafkaX[num4] != -1 && this.m_dwShuffleRow[this.m_nSafkaY[num4]] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
						{
							if (this.m_rPosOffset[this.m_nSafkaY[num4]] > 0f)
							{
								this.m_nSafkaX[num4]++;
							}
							else
							{
								this.m_nSafkaX[num4]--;
							}
						}
					}
					for (int num5 = 0; num5 < 10; num5++)
					{
						if (this.m_nPhotoX[num5] != -1 && this.m_dwShuffleRow[this.m_nPhotoY[num5]] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
						{
							if (this.m_rPosOffset[this.m_nPhotoY[num5]] > 0f)
							{
								this.m_nPhotoX[num5]++;
							}
							else
							{
								this.m_nPhotoX[num5]--;
							}
						}
					}
				}
				else if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_COLS)
				{
					for (int num6 = 0; num6 < 7; num6++)
					{
						if (this.m_dwShuffleCol[num6] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
						{
							if (this.m_rPosOffset[num6] < 0f)
							{
								IloMiloUtils.SGGameObject sggameObject3 = this.m_hMiniGameGrid2DArray[6, num6];
								for (int num7 = 6; num7 > 0; num7--)
								{
									this.m_dwGrid[num7, num6] = this.m_dwGrid[num7 - 1, num6];
									this.m_hMiniGameGrid2DArray[num7, num6] = this.m_hMiniGameGrid2DArray[num7 - 1, num6];
								}
								this.m_dwGrid[0, num6] = ((global::UnityEngine.Random.Range(0f, 1f) < 0.5f) ? IloMiloLogic.CUBETYPE.TYPE_CUBE : IloMiloLogic.CUBETYPE.TYPE_EMPTY);
								this.m_hMiniGameGrid2DArray[0, num6] = sggameObject3;
							}
							else
							{
								IloMiloUtils.SGGameObject sggameObject4 = this.m_hMiniGameGrid2DArray[0, num6];
								for (int num8 = 0; num8 < 6; num8++)
								{
									this.m_dwGrid[num8, num6] = this.m_dwGrid[num8 + 1, num6];
									this.m_hMiniGameGrid2DArray[num8, num6] = this.m_hMiniGameGrid2DArray[num8 + 1, num6];
								}
								this.m_dwGrid[6, num6] = ((global::UnityEngine.Random.Range(0f, 1f) < 0.5f) ? IloMiloLogic.CUBETYPE.TYPE_CUBE : IloMiloLogic.CUBETYPE.TYPE_EMPTY);
								this.m_hMiniGameGrid2DArray[6, num6] = sggameObject4;
							}
						}
					}
					if (this.m_dwShuffleCol[this.m_dwCharPos[0, 0]] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
					{
						if (this.m_rPosOffset[this.m_dwCharPos[0, 0]] < 0f)
						{
							this.GoDown(true, false, false);
						}
						else
						{
							this.GoUp(true, false, false);
						}
					}
					if (this.m_dwShuffleCol[this.m_dwCharPos[1, 0]] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
					{
						if (this.m_rPosOffset[this.m_dwCharPos[1, 0]] < 0f)
						{
							this.GoDown(false, true, false);
						}
						else
						{
							this.GoUp(false, true, false);
						}
					}
					for (int num9 = 0; num9 < 3; num9++)
					{
						if (this.m_nSafkaX[num9] != -1 && this.m_dwShuffleCol[this.m_nSafkaX[num9]] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
						{
							if (this.m_rPosOffset[this.m_nSafkaX[num9]] < 0f)
							{
								this.m_nSafkaY[num9]++;
							}
							else
							{
								this.m_nSafkaY[num9]--;
							}
						}
					}
					for (int num10 = 0; num10 < 10; num10++)
					{
						if (this.m_nPhotoX[num10] != -1 && this.m_dwShuffleCol[this.m_nPhotoX[num10]] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
						{
							if (this.m_rPosOffset[this.m_nPhotoX[num10]] < 0f)
							{
								this.m_nPhotoY[num10]++;
							}
							else
							{
								this.m_nPhotoY[num10]--;
							}
						}
					}
				}
				this.m_dwShuffleState = IloMiloLogic.SHUFFLESTATES.SHUFFLE_POSTSHUFFLE;
				this.m_gridX = -57f;
				this.m_gridY = this.GRID_Y;
				this.ResetCubeAnimations();
				this.m_tTimeSinceShuffle = 0f;
				return;
			}
			if (this.m_fTimeSinceTileMoveSound > 0.3f)
			{
				this.m_fTimeSinceTileMoveSound = 0f;
				this.QueueGameAudio(this.GameScript.gameConfig.TileMoveSound);
			}
			this.ShakeItUp(nDeltaTimeMs);
			return;
		}
		case IloMiloLogic.SHUFFLESTATES.SHUFFLE_POSTSHUFFLE:
			if (this.m_tTimeSinceShuffle > this.m_tCubeSpawnTime)
			{
				this.m_dwShuffleState = IloMiloLogic.SHUFFLESTATES.SHUFFLE_IDLE;
				this.m_tTimeSinceShuffle = 0f;
				for (int num11 = 0; num11 < 7; num11++)
				{
					this.m_rPosOffset[num11] = 0f;
					this.m_nFakePosOffset[num11] = 0;
					for (int num12 = 0; num12 < 7; num12++)
					{
						this.m_dwShuffleCol[num12] = IloMiloLogic.ROWSTATES.ROWSTATE_IDLE;
						this.m_dwShuffleRow[num11] = IloMiloLogic.ROWSTATES.ROWSTATE_IDLE;
					}
				}
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x060015FD RID: 5629 RVA: 0x000C031C File Offset: 0x000BE51C
	private void ShakeItUp(float nDeltaTimeMs)
	{
		this.m_tShakeTimer += nDeltaTimeMs;
		this.m_gridX = -57f + Mathf.Sin(80f * this.m_tShakeTimer) * 2f;
		this.m_gridY = this.GRID_Y + Mathf.Cos(80f * this.m_tShakeTimer) * 2f;
	}

	// Token: 0x060015FE RID: 5630 RVA: 0x000C0380 File Offset: 0x000BE580
	private bool BlockedByShuffle(IloMiloLogic.CHAR dwChar, IloMiloLogic.FACE dwDir, bool bHID)
	{
		if (this.m_dwShuffleState < IloMiloLogic.SHUFFLESTATES.SHUFFLE_PRESHUFFLE || !bHID)
		{
			return false;
		}
		if (this.m_dwShuffleState == IloMiloLogic.SHUFFLESTATES.SHUFFLE_SHUFFLE)
		{
			return true;
		}
		int num = this.m_dwCharPos[(int)dwChar, 0];
		int num2 = this.m_dwCharPos[(int)dwChar, 1];
		switch (dwDir)
		{
		case IloMiloLogic.FACE.DIR_LEFT:
			if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_ROWS && this.m_dwShuffleRow[num2] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
			{
				return true;
			}
			if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_COLS && num != 0 && this.m_dwShuffleCol[num - 1] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
			{
				return true;
			}
			if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_COLS && num != 0 && this.m_dwShuffleCol[num - 1] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
			{
				return true;
			}
			break;
		case IloMiloLogic.FACE.DIR_RIGHT:
			if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_ROWS && this.m_dwShuffleRow[num2] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
			{
				return true;
			}
			if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_COLS && this.m_dwShuffleCol[num] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
			{
				return true;
			}
			if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_COLS && num != 6 && this.m_dwShuffleCol[num + 1] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
			{
				return true;
			}
			break;
		case IloMiloLogic.FACE.DIR_UP:
			if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_COLS && this.m_dwShuffleCol[num] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
			{
				return true;
			}
			if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_ROWS && this.m_dwShuffleRow[num2] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
			{
				return true;
			}
			if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_ROWS && num2 != 0 && this.m_dwShuffleRow[num2 - 1] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
			{
				return true;
			}
			break;
		case IloMiloLogic.FACE.DIR_DOWN:
			if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_COLS && this.m_dwShuffleCol[num] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
			{
				return true;
			}
			if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_ROWS && this.m_dwShuffleRow[num2] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
			{
				return true;
			}
			if (this.m_dwShuffleMode == IloMiloLogic.SHUFFLEMODES.SHUFFLING_ROWS && num2 != 6 && this.m_dwShuffleRow[num2 + 1] != IloMiloLogic.ROWSTATES.ROWSTATE_IDLE)
			{
				return true;
			}
			break;
		}
		return false;
	}

	// Token: 0x060015FF RID: 5631 RVA: 0x000C0504 File Offset: 0x000BE704
	private void MoveChar(IloMiloLogic.CHAR dwChar, IloMiloLogic.FACE dwDir, int nStep, bool bHID)
	{
		this.m_dwOldCharPos[(int)dwChar, 0] = this.m_dwCharPos[(int)dwChar, 0];
		this.m_dwOldCharPos[(int)dwChar, 1] = this.m_dwCharPos[(int)dwChar, 1];
		this.m_dwCharPos[(int)dwChar, (int)dwDir] += nStep;
		if (bHID)
		{
			this.m_tTimeSinceMoveChar[(int)dwChar] = 0f;
		}
	}

	// Token: 0x06001600 RID: 5632 RVA: 0x000C0568 File Offset: 0x000BE768
	private void GoDown(bool bIlo, bool bMilo, bool bHID)
	{
		this.m_bAllowInput = false;
		this.m_tInputTimer = 0f;
		bool flag = false;
		bool flag2 = false;
		if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_PLAYING)
		{
			if (bHID)
			{
				if (bIlo && !this.BlockedByShuffle(IloMiloLogic.CHAR.ILO, IloMiloLogic.FACE.DIR_DOWN, true))
				{
					this.m_dwCharAnim[0] = IloMiloLogic.ANIMS.ANIM_FRONT;
				}
				if (bMilo && !this.BlockedByShuffle(IloMiloLogic.CHAR.MILO, IloMiloLogic.FACE.DIR_DOWN, true))
				{
					this.m_dwCharAnim[1] = IloMiloLogic.ANIMS.ANIM_FRONT;
				}
			}
			if (bIlo && !this.BlockedByShuffle(IloMiloLogic.CHAR.ILO, IloMiloLogic.FACE.DIR_DOWN, bHID))
			{
				if (this.m_dwCharPos[0, 1] + 1 >= 7)
				{
					if (!bHID)
					{
						this.SetGameState(IloMiloLogic.GAMESTATES.STATE_GAMEOVER);
					}
				}
				else if (this.m_dwGrid[this.m_dwCharPos[0, 1] + 1, this.m_dwCharPos[0, 0]] != IloMiloLogic.CUBETYPE.TYPE_EMPTY)
				{
					if (bHID && this.m_dwCharPos[1, 1] == this.m_dwCharPos[0, 1] + 1 && this.m_dwCharPos[0, 0] == this.m_dwCharPos[1, 0])
					{
						flag = true;
					}
					else
					{
						this.MoveChar(IloMiloLogic.CHAR.ILO, IloMiloLogic.FACE.DIR_RIGHT, 1, bHID);
						flag2 = true;
					}
				}
			}
			if (bMilo && !this.BlockedByShuffle(IloMiloLogic.CHAR.MILO, IloMiloLogic.FACE.DIR_DOWN, bHID))
			{
				if (this.m_dwCharPos[1, 1] + 1 >= 7)
				{
					if (!bHID)
					{
						this.SetGameState(IloMiloLogic.GAMESTATES.STATE_GAMEOVER);
					}
				}
				else if (this.m_dwGrid[this.m_dwCharPos[1, 1] + 1, this.m_dwCharPos[1, 0]] != IloMiloLogic.CUBETYPE.TYPE_EMPTY && (this.m_dwCharPos[0, 1] != this.m_dwCharPos[1, 1] + 1 || this.m_dwCharPos[0, 0] != this.m_dwCharPos[1, 0]))
				{
					this.MoveChar(IloMiloLogic.CHAR.MILO, IloMiloLogic.FACE.DIR_RIGHT, 1, bHID);
					flag2 = true;
					if (flag)
					{
						this.MoveChar(IloMiloLogic.CHAR.ILO, IloMiloLogic.FACE.DIR_RIGHT, 1, bHID);
						flag2 = true;
					}
				}
			}
			if (bHID)
			{
				this.CheckForPickup();
			}
			if (bHID && flag2)
			{
				this.QueueGameAudio(this.GameScript.gameConfig.WalkSound);
			}
		}
	}

	// Token: 0x06001601 RID: 5633 RVA: 0x000C0748 File Offset: 0x000BE948
	private void GoUp(bool bIlo, bool bMilo, bool bHID)
	{
		this.m_bAllowInput = false;
		this.m_tInputTimer = 0f;
		bool flag = false;
		bool flag2 = false;
		if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_PLAYING)
		{
			if (bHID)
			{
				if (bIlo && !this.BlockedByShuffle(IloMiloLogic.CHAR.ILO, IloMiloLogic.FACE.DIR_UP, true))
				{
					this.m_dwCharAnim[0] = IloMiloLogic.ANIMS.ANIM_BACK;
				}
				if (bMilo && !this.BlockedByShuffle(IloMiloLogic.CHAR.MILO, IloMiloLogic.FACE.DIR_UP, true))
				{
					this.m_dwCharAnim[1] = IloMiloLogic.ANIMS.ANIM_BACK;
				}
			}
			if (bIlo && !this.BlockedByShuffle(IloMiloLogic.CHAR.ILO, IloMiloLogic.FACE.DIR_UP, bHID))
			{
				if (this.m_dwCharPos[0, 1] == 0)
				{
					if (!bHID)
					{
						this.SetGameState(IloMiloLogic.GAMESTATES.STATE_GAMEOVER);
					}
				}
				else if (this.m_dwGrid[this.m_dwCharPos[0, 1] - 1, this.m_dwCharPos[0, 0]] != IloMiloLogic.CUBETYPE.TYPE_EMPTY)
				{
					if (bHID && this.m_dwCharPos[1, 1] == this.m_dwCharPos[0, 1] - 1 && this.m_dwCharPos[1, 0] == this.m_dwCharPos[0, 0])
					{
						flag = true;
					}
					else
					{
						this.MoveChar(IloMiloLogic.CHAR.ILO, IloMiloLogic.FACE.DIR_RIGHT, -1, bHID);
						flag2 = true;
					}
				}
			}
			if (bMilo && !this.BlockedByShuffle(IloMiloLogic.CHAR.MILO, IloMiloLogic.FACE.DIR_UP, bHID))
			{
				if (this.m_dwCharPos[1, 1] == 0)
				{
					if (!bHID)
					{
						this.SetGameState(IloMiloLogic.GAMESTATES.STATE_GAMEOVER);
					}
				}
				else if (this.m_dwGrid[this.m_dwCharPos[1, 1] - 1, this.m_dwCharPos[1, 0]] != IloMiloLogic.CUBETYPE.TYPE_EMPTY && (this.m_dwCharPos[0, 1] != this.m_dwCharPos[1, 1] - 1 || this.m_dwCharPos[1, 0] != this.m_dwCharPos[0, 0]))
				{
					this.MoveChar(IloMiloLogic.CHAR.MILO, IloMiloLogic.FACE.DIR_RIGHT, -1, bHID);
					flag2 = true;
					if (flag)
					{
						this.MoveChar(IloMiloLogic.CHAR.ILO, IloMiloLogic.FACE.DIR_RIGHT, -1, bHID);
						flag2 = true;
					}
				}
			}
			if (bHID)
			{
				this.CheckForPickup();
			}
			if (bHID && flag2)
			{
				this.QueueGameAudio(this.GameScript.gameConfig.WalkSound);
			}
		}
	}

	// Token: 0x06001602 RID: 5634 RVA: 0x000C0924 File Offset: 0x000BEB24
	private void GoLeft(bool bIlo, bool bMilo, bool bHID)
	{
		this.m_bAllowInput = false;
		this.m_tInputTimer = 0f;
		bool flag = false;
		bool flag2 = false;
		if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_PLAYING)
		{
			if (bHID)
			{
				if (bIlo && !this.BlockedByShuffle(IloMiloLogic.CHAR.ILO, IloMiloLogic.FACE.DIR_LEFT, true))
				{
					this.m_dwCharAnim[0] = IloMiloLogic.ANIMS.ANIM_LEFT;
				}
				if (bMilo && !this.BlockedByShuffle(IloMiloLogic.CHAR.MILO, IloMiloLogic.FACE.DIR_LEFT, true))
				{
					this.m_dwCharAnim[1] = IloMiloLogic.ANIMS.ANIM_LEFT;
				}
			}
			if (bIlo && !this.BlockedByShuffle(IloMiloLogic.CHAR.ILO, IloMiloLogic.FACE.DIR_LEFT, bHID))
			{
				if (this.m_dwCharPos[0, 0] == 0)
				{
					if (!bHID)
					{
						this.SetGameState(IloMiloLogic.GAMESTATES.STATE_GAMEOVER);
					}
				}
				else if (this.m_dwGrid[this.m_dwCharPos[0, 1], this.m_dwCharPos[0, 0] - 1] != IloMiloLogic.CUBETYPE.TYPE_EMPTY)
				{
					if (bHID && this.m_dwCharPos[0, 1] == this.m_dwCharPos[1, 1] && this.m_dwCharPos[1, 0] == this.m_dwCharPos[0, 0] - 1)
					{
						flag = true;
					}
					else
					{
						this.MoveChar(IloMiloLogic.CHAR.ILO, IloMiloLogic.FACE.DIR_LEFT, -1, bHID);
						flag2 = true;
					}
				}
			}
			if (bMilo && !this.BlockedByShuffle(IloMiloLogic.CHAR.MILO, IloMiloLogic.FACE.DIR_LEFT, bHID))
			{
				if (this.m_dwCharPos[1, 0] == 0)
				{
					if (!bHID)
					{
						this.SetGameState(IloMiloLogic.GAMESTATES.STATE_GAMEOVER);
					}
				}
				else if (this.m_dwGrid[this.m_dwCharPos[1, 1], this.m_dwCharPos[1, 0] - 1] != IloMiloLogic.CUBETYPE.TYPE_EMPTY && (this.m_dwCharPos[0, 0] != this.m_dwCharPos[1, 0] - 1 || this.m_dwCharPos[1, 1] != this.m_dwCharPos[0, 1]))
				{
					this.MoveChar(IloMiloLogic.CHAR.MILO, IloMiloLogic.FACE.DIR_LEFT, -1, bHID);
					flag2 = true;
					if (flag)
					{
						this.MoveChar(IloMiloLogic.CHAR.ILO, IloMiloLogic.FACE.DIR_LEFT, -1, bHID);
						flag2 = true;
					}
				}
			}
			if (bHID)
			{
				this.CheckForPickup();
			}
			if (bHID && flag2)
			{
				this.QueueGameAudio(this.GameScript.gameConfig.WalkSound);
			}
		}
	}

	// Token: 0x06001603 RID: 5635 RVA: 0x000C0B00 File Offset: 0x000BED00
	private void GoRight(bool bIlo, bool bMilo, bool bHID)
	{
		this.m_bAllowInput = false;
		this.m_tInputTimer = 0f;
		bool flag = false;
		bool flag2 = false;
		if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_PLAYING)
		{
			if (bHID)
			{
				if (bIlo && !this.BlockedByShuffle(IloMiloLogic.CHAR.ILO, IloMiloLogic.FACE.DIR_RIGHT, true))
				{
					this.m_dwCharAnim[0] = IloMiloLogic.ANIMS.ANIM_RIGHT;
				}
				if (bMilo && !this.BlockedByShuffle(IloMiloLogic.CHAR.MILO, IloMiloLogic.FACE.DIR_RIGHT, true))
				{
					this.m_dwCharAnim[1] = IloMiloLogic.ANIMS.ANIM_RIGHT;
				}
			}
			if (bIlo && !this.BlockedByShuffle(IloMiloLogic.CHAR.ILO, IloMiloLogic.FACE.DIR_RIGHT, bHID))
			{
				if (this.m_dwCharPos[0, 0] + 1 >= 7)
				{
					if (!bHID)
					{
						this.SetGameState(IloMiloLogic.GAMESTATES.STATE_GAMEOVER);
					}
				}
				else if (this.m_dwGrid[this.m_dwCharPos[0, 1], this.m_dwCharPos[0, 0] + 1] != IloMiloLogic.CUBETYPE.TYPE_EMPTY)
				{
					if (bHID && this.m_dwCharPos[1, 0] == this.m_dwCharPos[0, 0] + 1 && this.m_dwCharPos[0, 1] == this.m_dwCharPos[1, 1])
					{
						flag = true;
					}
					else
					{
						this.MoveChar(IloMiloLogic.CHAR.ILO, IloMiloLogic.FACE.DIR_LEFT, 1, bHID);
						flag2 = true;
					}
				}
			}
			if (bMilo && !this.BlockedByShuffle(IloMiloLogic.CHAR.MILO, IloMiloLogic.FACE.DIR_RIGHT, bHID))
			{
				if (this.m_dwCharPos[1, 0] + 1 >= 7)
				{
					if (!bHID)
					{
						this.SetGameState(IloMiloLogic.GAMESTATES.STATE_GAMEOVER);
					}
				}
				else if (this.m_dwGrid[this.m_dwCharPos[1, 1], this.m_dwCharPos[1, 0] + 1] != IloMiloLogic.CUBETYPE.TYPE_EMPTY && (this.m_dwCharPos[0, 0] != this.m_dwCharPos[1, 0] + 1 || this.m_dwCharPos[1, 1] != this.m_dwCharPos[0, 1]))
				{
					this.MoveChar(IloMiloLogic.CHAR.MILO, IloMiloLogic.FACE.DIR_LEFT, 1, bHID);
					flag2 = true;
					if (flag)
					{
						this.MoveChar(IloMiloLogic.CHAR.ILO, IloMiloLogic.FACE.DIR_LEFT, 1, bHID);
						flag2 = true;
					}
				}
			}
			if (bHID)
			{
				this.CheckForPickup();
			}
			if (bHID && flag2)
			{
				this.QueueGameAudio(this.GameScript.gameConfig.WalkSound);
			}
		}
	}

	// Token: 0x06001604 RID: 5636 RVA: 0x000C0CE0 File Offset: 0x000BEEE0
	private void Fire()
	{
		if (this.m_dwGameState != IloMiloLogic.GAMESTATES.STATE_SPLASH)
		{
			if (this.m_dwGameState == IloMiloLogic.GAMESTATES.STATE_GAMEOVER)
			{
				this.SetGameState(IloMiloLogic.GAMESTATES.STATE_SPLASH);
			}
			return;
		}
		IloMiloLogic.MenuOptionIndex selectedIndex = (IloMiloLogic.MenuOptionIndex)this.m_hMenuNavigator.GetSelectedIndex();
		if (selectedIndex == IloMiloLogic.MenuOptionIndex.StartGame)
		{
			this.SetGameState(IloMiloLogic.GAMESTATES.STATE_GAME_START);
			return;
		}
		if (selectedIndex != IloMiloLogic.MenuOptionIndex.Quit)
		{
			return;
		}
		this.m_bQuitGameRequested = true;
		this.QueueGameAudio(this.GameScript.gameConfig.MenuQuitGame);
	}

	// Token: 0x06001605 RID: 5637 RVA: 0x000C0D40 File Offset: 0x000BEF40
	private void CheckForPickup()
	{
		int dwScore = this.m_dwScore;
		for (int i = 0; i < 3; i++)
		{
			if (this.m_dwCharPos[0, 0] == this.m_nSafkaX[i] && this.m_dwCharPos[0, 1] == this.m_nSafkaY[i])
			{
				this.m_nSafkaX[i] = -1;
				this.m_nSafkaY[i] = -1;
				this.m_dwScore += this.m_dwSafkaScores[i];
				this.m_bSafkaAlive[i] = false;
				this.QueueGameAudio(this.GameScript.gameConfig.PickupSafkaSound);
				this.m_hMiniGameSafkasArray[i].hRenderer.enabled = false;
			}
			else if (this.m_dwCharPos[1, 0] == this.m_nSafkaX[i] && this.m_dwCharPos[1, 1] == this.m_nSafkaY[i])
			{
				this.m_nSafkaX[i] = -1;
				this.m_nSafkaY[i] = -1;
				this.m_dwScore += this.m_dwSafkaScores[i];
				this.QueueGameAudio(this.GameScript.gameConfig.PickupSafkaSound);
				this.m_hMiniGameSafkasArray[i].hRenderer.enabled = false;
			}
		}
		for (int j = 0; j < 10; j++)
		{
			if (this.m_dwCharPos[0, 0] == this.m_nPhotoX[j] && this.m_dwCharPos[0, 1] == this.m_nPhotoY[j])
			{
				this.m_nPhotoX[j] = -1;
				this.m_nPhotoY[j] = -1;
				this.m_dwScore++;
				this.m_bPhotoAlive[j] = false;
				this.QueueGameAudio(this.GameScript.gameConfig.PickupPhotoSound);
				this.m_hMiniGamePhotosArray[j].hRenderer.enabled = false;
			}
			else if (this.m_dwCharPos[1, 0] == this.m_nPhotoX[j] && this.m_dwCharPos[1, 1] == this.m_nPhotoY[j])
			{
				this.m_nPhotoX[j] = -1;
				this.m_nPhotoY[j] = -1;
				this.m_dwScore++;
				this.m_bPhotoAlive[j] = false;
				this.QueueGameAudio(this.GameScript.gameConfig.PickupPhotoSound);
				this.m_hMiniGamePhotosArray[j].hRenderer.enabled = false;
			}
		}
		if (this.m_dwScore > dwScore)
		{
			FuzzyAchievementHandler.ReportIlomiloScore(this.m_dwScore, true);
		}
	}

	// Token: 0x04001A38 RID: 6712
	private static readonly Color[] COLORSCHEME = new Color[]
	{
		new Color(0.39215687f, 0.39215687f, 0.39215687f),
		new Color(0.9019608f, 0.19607843f, 0.50980395f),
		new Color(0.39215687f, 0.88235295f, 0.5882353f),
		new Color(0f, 0.8039216f, 1f),
		new Color(0.8627451f, 0.78431374f, 0.11764706f)
	};

	// Token: 0x04001A39 RID: 6713
	private const int BIT_ROWS = 7;

	// Token: 0x04001A3A RID: 6714
	private const int BIT_COLS = 7;

	// Token: 0x04001A3B RID: 6715
	private const float CUBE_ANIM_TIME = 0.5f;

	// Token: 0x04001A3C RID: 6716
	private const float GRID_X = -57f;

	// Token: 0x04001A3D RID: 6717
	private const float SHAKE_STRENGTH = 2f;

	// Token: 0x04001A3E RID: 6718
	private const float SHAKE_FREQUENCY = 80f;

	// Token: 0x04001A3F RID: 6719
	private const float INITIAL_GRID_FILL_FACTOR = 0.7f;

	// Token: 0x04001A40 RID: 6720
	private const float DEFAULT_TILE_SPAWN_FACTOR = 0.5f;

	// Token: 0x04001A41 RID: 6721
	private const float DEFAULT_SAFKA_SPAWN_TIME = 10f;

	// Token: 0x04001A42 RID: 6722
	private const float DEFAULT_PHOTO_SPAWN_TIME = 0.5f;

	// Token: 0x04001A43 RID: 6723
	private const int DELTA_X = 19;

	// Token: 0x04001A44 RID: 6724
	private const int DELTA_Y = 12;

	// Token: 0x04001A45 RID: 6725
	private const int NUMBER_OF_SAFKAS = 3;

	// Token: 0x04001A46 RID: 6726
	private const int NUMBER_OF_PHOTOS = 10;

	// Token: 0x04001A47 RID: 6727
	private const float BLINK_FREQUENCY = 0.3f;

	// Token: 0x04001A48 RID: 6728
	private const float GAME_OVER_DELAY = 0f;

	// Token: 0x04001A49 RID: 6729
	private const float LEVEL_DURATION = 20f;

	// Token: 0x04001A4A RID: 6730
	private const int PHOTO_SCORE = 1;

	// Token: 0x04001A4B RID: 6731
	private const int SAFKA_SCORE_1 = 20;

	// Token: 0x04001A4C RID: 6732
	private const int SAFKA_SCORE_2 = 30;

	// Token: 0x04001A4D RID: 6733
	private const int SAFKA_SCORE_3 = 50;

	// Token: 0x04001A4E RID: 6734
	private static int m_dwRowFront = 0;

	// Token: 0x04001A4F RID: 6735
	private static int m_dwRowBack = 0;

	// Token: 0x04001A50 RID: 6736
	private static int m_dwFPS = 10;

	// Token: 0x04001A51 RID: 6737
	private static int m_dwRowSide = 0;

	// Token: 0x04001A52 RID: 6738
	private static float[] m_tShuffleDelays = new float[] { 3f, 2.5f, 2f, 1.5f, 1.25f, 1f, 0.75f, 0.6f, 0.5f, 0.5f };

	// Token: 0x04001A53 RID: 6739
	private static float[] m_rShuffleSpeeds = new float[] { 1f, 1f, 2f, 2f, 3f, 4f, 5f, 6f, 10f, 20f };

	// Token: 0x04001A54 RID: 6740
	private static int[] m_dwShuffleRowCount = new int[] { 1, 2, 3, 3, 3, 3, 4, 4, 4, 4 };

	// Token: 0x04001A55 RID: 6741
	private static int[] m_dwIloSeq = new int[] { 0, 1, 2, 3, 0, 4, 5, 6 };

	// Token: 0x04001A56 RID: 6742
	private static int[] m_dwMiloSeq = new int[] { 0, 1, 2, 3, 0, 4, 5, 6 };

	// Token: 0x04001A57 RID: 6743
	private static int[] m_dwIloMiloDeathSeq = new int[] { 0, 1, 2, 99 };

	// Token: 0x04001A58 RID: 6744
	private const int SAFKA_SPAWN_LENGTH = 4;

	// Token: 0x04001A59 RID: 6745
	private static int[] m_dwSafkaSpawnSeq = new int[] { 9, 9, 10, 10 };

	// Token: 0x04001A5A RID: 6746
	private const int SAFKA_IDLE_LENGTH = 4;

	// Token: 0x04001A5B RID: 6747
	private static int[] m_dwSafkaIdleSeq = new int[] { 0, 1, 0, 2 };

	// Token: 0x04001A5C RID: 6748
	private const int SAFKA_DEATH_LENGTH = 3;

	// Token: 0x04001A5D RID: 6749
	private static int[] m_dwSafkaDeathSeq = new int[] { 10, 10, 9 };

	// Token: 0x04001A5E RID: 6750
	private const int PHOTO_SPAWN_LENGTH = 2;

	// Token: 0x04001A5F RID: 6751
	private static int[] m_dwPhotoSpawnSeq = new int[] { 11, 11 };

	// Token: 0x04001A60 RID: 6752
	private const int PHOTO_IDLE_LENGTH = 6;

	// Token: 0x04001A61 RID: 6753
	private static int[] m_dwPhotoIdleSeq = new int[] { 15, 14, 13, 12, 13, 14 };

	// Token: 0x04001A62 RID: 6754
	private const int PHOTO_DEATH_LENGTH = 3;

	// Token: 0x04001A63 RID: 6755
	private static int[] m_dwPhotoDeathSeq = new int[] { 15, 11, 11 };

	// Token: 0x04001A64 RID: 6756
	private static int[] m_dwCubeKillSeq = new int[] { 0, 1, 2, 3, 99 };

	// Token: 0x04001A65 RID: 6757
	private static int[] m_dwCubeSpawnSeq = new int[] { 0, 1, 2, 99, 99 };

	// Token: 0x04001A66 RID: 6758
	private static int[] m_dwSebSeq = new int[] { 0, 1 };

	// Token: 0x04001A67 RID: 6759
	private bool m_bAllowInput;

	// Token: 0x04001A68 RID: 6760
	private float m_tInputTimer;

	// Token: 0x04001A69 RID: 6761
	private bool m_bFirePressed;

	// Token: 0x04001A6A RID: 6762
	private IloMiloLogic.GAMESTATES m_dwGameState;

	// Token: 0x04001A6B RID: 6763
	private float m_tStateTime;

	// Token: 0x04001A6C RID: 6764
	private int m_dwLevel;

	// Token: 0x04001A6D RID: 6765
	private IloMiloLogic.PLAYINGSTATES m_dwPlayingState;

	// Token: 0x04001A6E RID: 6766
	private IloMiloLogic.CUBETYPE[,] m_dwGrid = new IloMiloLogic.CUBETYPE[7, 7];

	// Token: 0x04001A6F RID: 6767
	private float[,] m_tGameOverTimeOffset = new float[7, 7];

	// Token: 0x04001A70 RID: 6768
	private int[,] m_dwCharPos = new int[2, 2];

	// Token: 0x04001A71 RID: 6769
	private int[,] m_dwOldCharPos = new int[2, 2];

	// Token: 0x04001A72 RID: 6770
	private IloMiloLogic.FACE[] m_dwCharDir = new IloMiloLogic.FACE[2];

	// Token: 0x04001A73 RID: 6771
	private IloMiloLogic.FACE[] m_dwOldCharDir = new IloMiloLogic.FACE[2];

	// Token: 0x04001A74 RID: 6772
	private float[] m_tTimeSinceMoveChar = new float[2];

	// Token: 0x04001A75 RID: 6773
	private int[] m_nSafkaX = new int[3];

	// Token: 0x04001A76 RID: 6774
	private int[] m_nSafkaY = new int[3];

	// Token: 0x04001A77 RID: 6775
	private int[] m_nPhotoX = new int[10];

	// Token: 0x04001A78 RID: 6776
	private int[] m_nPhotoY = new int[10];

	// Token: 0x04001A79 RID: 6777
	private bool m_bIloAlive;

	// Token: 0x04001A7A RID: 6778
	private bool m_bMiloAlive;

	// Token: 0x04001A7B RID: 6779
	private bool[] m_bSafkaAlive = new bool[3];

	// Token: 0x04001A7C RID: 6780
	private bool[] m_bPhotoAlive = new bool[10];

	// Token: 0x04001A7D RID: 6781
	private bool m_bAllowShuffleMove;

	// Token: 0x04001A7E RID: 6782
	private float m_tTimeSinceIloMiloAnimTick;

	// Token: 0x04001A7F RID: 6783
	private IloMiloLogic.ANIMS[] m_dwCharAnim = new IloMiloLogic.ANIMS[2];

	// Token: 0x04001A80 RID: 6784
	private int[] m_dwCharFrame = new int[2];

	// Token: 0x04001A81 RID: 6785
	private IloMiloLogic.SAFKA_ANIM[] m_dwSafkaAnim = new IloMiloLogic.SAFKA_ANIM[3];

	// Token: 0x04001A82 RID: 6786
	private int[] m_dwSafkaFrame = new int[3];

	// Token: 0x04001A83 RID: 6787
	private IloMiloLogic.PHOTO_ANIM[] m_dwPhotoAnim = new IloMiloLogic.PHOTO_ANIM[10];

	// Token: 0x04001A84 RID: 6788
	private int[] m_dwPhotoFrame = new int[10];

	// Token: 0x04001A85 RID: 6789
	private int m_dwSebFrame;

	// Token: 0x04001A86 RID: 6790
	private bool[] m_bAnimFlipped = new bool[2];

	// Token: 0x04001A87 RID: 6791
	private float[,] m_tTimeSinceCubeAnimTick = new float[7, 7];

	// Token: 0x04001A88 RID: 6792
	private int[,] m_dwCubeAnimFrame = new int[7, 7];

	// Token: 0x04001A89 RID: 6793
	private float m_tCubeDeathTime;

	// Token: 0x04001A8A RID: 6794
	private float m_tCubeSpawnTime;

	// Token: 0x04001A8B RID: 6795
	private IloMiloLogic.SHUFFLESTATES m_dwShuffleState;

	// Token: 0x04001A8C RID: 6796
	private IloMiloLogic.SHUFFLEMODES m_dwShuffleMode;

	// Token: 0x04001A8D RID: 6797
	private bool m_bSwitcheroo;

	// Token: 0x04001A8E RID: 6798
	private float[] m_rPosOffset = new float[7];

	// Token: 0x04001A8F RID: 6799
	private int[] m_nFakePosOffset = new int[7];

	// Token: 0x04001A90 RID: 6800
	private float m_rShuffleSpeed;

	// Token: 0x04001A91 RID: 6801
	private float m_tTimeSinceShuffle;

	// Token: 0x04001A92 RID: 6802
	private float m_tTimeBetweenShuffles;

	// Token: 0x04001A93 RID: 6803
	private float m_tLevelTimer;

	// Token: 0x04001A94 RID: 6804
	private int m_dwNumberOfShuffles;

	// Token: 0x04001A95 RID: 6805
	private IloMiloLogic.ROWSTATES[] m_dwShuffleRow = new IloMiloLogic.ROWSTATES[7];

	// Token: 0x04001A96 RID: 6806
	private IloMiloLogic.ROWSTATES[] m_dwShuffleCol = new IloMiloLogic.ROWSTATES[7];

	// Token: 0x04001A97 RID: 6807
	private float m_gridX;

	// Token: 0x04001A98 RID: 6808
	private float m_gridY;

	// Token: 0x04001A99 RID: 6809
	private float m_tBlinkFrequency;

	// Token: 0x04001A9A RID: 6810
	private float m_tBlinkTimer;

	// Token: 0x04001A9B RID: 6811
	private bool m_bBlink;

	// Token: 0x04001A9C RID: 6812
	private float m_tShakeTimer;

	// Token: 0x04001A9D RID: 6813
	private int m_dwScore;

	// Token: 0x04001A9E RID: 6814
	private string m_sCachedScoreString = "0";

	// Token: 0x04001A9F RID: 6815
	private int m_nCachedScoreNumber;

	// Token: 0x04001AA0 RID: 6816
	private int m_nHighScore;

	// Token: 0x04001AA1 RID: 6817
	private string m_sHighScore = "0";

	// Token: 0x04001AA2 RID: 6818
	private float m_tTimeUntilSafkaSpawn;

	// Token: 0x04001AA3 RID: 6819
	private float m_tTimeUntilPhotoSpawn;

	// Token: 0x04001AA4 RID: 6820
	private int m_dwShuffleSoundHandle;

	// Token: 0x04001AA5 RID: 6821
	private bool m_bSebLaughed;

	// Token: 0x04001AA6 RID: 6822
	private int[] m_dwSafkaScores = new int[3];

	// Token: 0x04001AA7 RID: 6823
	private bool m_bPaused;

	// Token: 0x04001AA8 RID: 6824
	private bool m_bInitiated;

	// Token: 0x04001AA9 RID: 6825
	private bool m_bQuitGameRequested;

	// Token: 0x04001AAA RID: 6826
	private int m_nLayerMask;

	// Token: 0x04001AAB RID: 6827
	private IloMiloGame GameScript;

	// Token: 0x04001AAC RID: 6828
	private float m_fMenuStateTimer;

	// Token: 0x04001AAD RID: 6829
	private IloMiloLogic.MENUSTATE m_nMenuState = IloMiloLogic.MENUSTATE.NONE;

	// Token: 0x04001AAE RID: 6830
	private IloMiloLogic.MENUSTATE m_nPrevMenuState = IloMiloLogic.MENUSTATE.NONE;

	// Token: 0x04001AAF RID: 6831
	private const int MAINMENU_GAMETITLE = 0;

	// Token: 0x04001AB0 RID: 6832
	private const int MAINMENU_STARTGAME = 1;

	// Token: 0x04001AB1 RID: 6833
	private const int MAINMENU_HIGHSCORE = 2;

	// Token: 0x04001AB2 RID: 6834
	private const int MAINMENU_QUITGAME = 3;

	// Token: 0x04001AB3 RID: 6835
	private const int MAINMENU_SELECTOR_LEFT = 4;

	// Token: 0x04001AB4 RID: 6836
	private const int MAINMENU_SELECTOR_RIGHT = 5;

	// Token: 0x04001AB5 RID: 6837
	private const int MAINMENU_COPYRIGHT = 6;

	// Token: 0x04001AB6 RID: 6838
	private const int MAINMENU_PARTCOUNT = 7;

	// Token: 0x04001AB7 RID: 6839
	private SGMenuNavigator m_hMenuNavigator = new SGMenuNavigator(SGMenuNavigator.SelectionWrapMode.Clamp);

	// Token: 0x04001AB8 RID: 6840
	private SGMenuNavigator m_hGameNavigator = new SGMenuNavigator(SGMenuNavigator.SelectionWrapMode.Free);

	// Token: 0x04001AB9 RID: 6841
	private IloMiloUtils.SGGameObject[] m_hMainMenuPartArray;

	// Token: 0x04001ABA RID: 6842
	private const int HOWTOPLAY_TEXT_AVOID_FALLING = 0;

	// Token: 0x04001ABB RID: 6843
	private const int HOWTOPLAY_TEXT_TO_WIN = 1;

	// Token: 0x04001ABC RID: 6844
	private const int HOWTOPLAY_PARTCOUNT = 2;

	// Token: 0x04001ABD RID: 6845
	private IloMiloUtils.SGGameObject[] m_hHowToPlayPartArray;

	// Token: 0x04001ABE RID: 6846
	private const int MINIGAME_BACKGROUND = 0;

	// Token: 0x04001ABF RID: 6847
	private const int MINIGAME_GAME_OVER_TEXT = 1;

	// Token: 0x04001AC0 RID: 6848
	private const int MINIGAME_SCORE_TEXT = 2;

	// Token: 0x04001AC1 RID: 6849
	private const int MINIGAME_PARTCOUNT = 3;

	// Token: 0x04001AC2 RID: 6850
	private const int SCORE_NUMBER_SIZE = 8;

	// Token: 0x04001AC3 RID: 6851
	private const int INGAMEMENU_CONTINUE = 0;

	// Token: 0x04001AC4 RID: 6852
	private const int INGAMEMENU_QUIT = 1;

	// Token: 0x04001AC5 RID: 6853
	private const int INGAMEMENU_SELECTOR_LEFT = 2;

	// Token: 0x04001AC6 RID: 6854
	private const int INGAMEMENU_SELECTOR_RIGHT = 3;

	// Token: 0x04001AC7 RID: 6855
	private const int INGAMEMENU_PARTCOUNT = 4;

	// Token: 0x04001AC8 RID: 6856
	private IloMiloUtils.SGGameObject[] m_hIngameMenuPartArray;

	// Token: 0x04001AC9 RID: 6857
	private IloMiloUtils.SGGameObject[] m_hMiniGamePartArray;

	// Token: 0x04001ACA RID: 6858
	private IloMiloUtils.SGGameObject[] m_hMiniGamePhotosArray = new IloMiloUtils.SGGameObject[10];

	// Token: 0x04001ACB RID: 6859
	private IloMiloUtils.SGGameObject[] m_hMiniGameSafkasArray = new IloMiloUtils.SGGameObject[3];

	// Token: 0x04001ACC RID: 6860
	private IloMiloUtils.SGGameObject[] m_hMiniGameIloMiloArray = new IloMiloUtils.SGGameObject[2];

	// Token: 0x04001ACD RID: 6861
	private IloMiloUtils.SGGameObject[] m_hMiniGameSebArray = new IloMiloUtils.SGGameObject[2];

	// Token: 0x04001ACE RID: 6862
	private IloMiloUtils.SGGameObject[] m_hScoreArray = new IloMiloUtils.SGGameObject[8];

	// Token: 0x04001ACF RID: 6863
	private IloMiloUtils.SGGameObject[,] m_hMiniGameGrid2DArray = new IloMiloUtils.SGGameObject[7, 7];

	// Token: 0x04001AD0 RID: 6864
	private const int GAMEMATERIAL_BACKGROUND = 0;

	// Token: 0x04001AD1 RID: 6865
	private const int GAMEMATERIAL_CHARACTERS = 1;

	// Token: 0x04001AD2 RID: 6866
	private const int GAMEMATERIAL_CUBES = 2;

	// Token: 0x04001AD3 RID: 6867
	private const int GAMEMATERIAL_MENU_BG = 4;

	// Token: 0x04001AD4 RID: 6868
	private const int GAMEMATERIAL_SELECTOR = 5;

	// Token: 0x04001AD5 RID: 6869
	private const int GAMEMATERIAL_COUNT = 3;

	// Token: 0x04001AD6 RID: 6870
	private Material[] m_hGameMaterialInstances;

	// Token: 0x04001AD7 RID: 6871
	private SGScriptAudio m_hIngameMusic = new SGScriptAudio();

	// Token: 0x04001AD8 RID: 6872
	private float m_fIngameMusicPauseTime = -1f;

	// Token: 0x04001AD9 RID: 6873
	private SGScriptAudio m_hMainMenuMusic = new SGScriptAudio();

	// Token: 0x04001ADA RID: 6874
	private float m_fTimeSinceTileMoveSound = float.MaxValue;

	// Token: 0x04001ADB RID: 6875
	private List<SGScriptAudio> m_hGameAudioPlaybackQueue = new List<SGScriptAudio>();

	// Token: 0x04001ADC RID: 6876
	private List<SGScriptAudio> m_hGameAudioPlaybackPriority = new List<SGScriptAudio>();

	// Token: 0x04001ADD RID: 6877
	private float m_fIngameCursorInputX;

	// Token: 0x04001ADE RID: 6878
	private float m_fIngameCursorInputY;

	// Token: 0x0200046C RID: 1132
	private class IloMiloSaveData : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06002033 RID: 8243 RVA: 0x000F8327 File Offset: 0x000F6527
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.m_nHighScore = hBinaryReader.ReadInt32();
		}

		// Token: 0x06002034 RID: 8244 RVA: 0x000F8335 File Offset: 0x000F6535
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.m_nHighScore);
		}

		// Token: 0x04002C1D RID: 11293
		public int m_nHighScore;
	}

	// Token: 0x0200046D RID: 1133
	public enum DIRECTION
	{
		// Token: 0x04002C1F RID: 11295
		UP,
		// Token: 0x04002C20 RID: 11296
		DOWN,
		// Token: 0x04002C21 RID: 11297
		LEFT,
		// Token: 0x04002C22 RID: 11298
		RIGHT
	}

	// Token: 0x0200046E RID: 1134
	private enum FACE
	{
		// Token: 0x04002C24 RID: 11300
		DIR_LEFT,
		// Token: 0x04002C25 RID: 11301
		DIR_RIGHT,
		// Token: 0x04002C26 RID: 11302
		DIR_UP,
		// Token: 0x04002C27 RID: 11303
		DIR_DOWN
	}

	// Token: 0x0200046F RID: 1135
	private enum GAMESTATES
	{
		// Token: 0x04002C29 RID: 11305
		STATE_SPLASH,
		// Token: 0x04002C2A RID: 11306
		STATE_GAME_START,
		// Token: 0x04002C2B RID: 11307
		STATE_PLAYING,
		// Token: 0x04002C2C RID: 11308
		STATE_GAMEOVER,
		// Token: 0x04002C2D RID: 11309
		STATE_COUNT
	}

	// Token: 0x02000470 RID: 1136
	private enum PLAYINGSTATES
	{
		// Token: 0x04002C2F RID: 11311
		PLAYING_PLAYING,
		// Token: 0x04002C30 RID: 11312
		PLAYING_MENU
	}

	// Token: 0x02000471 RID: 1137
	private enum SHUFFLESTATES
	{
		// Token: 0x04002C32 RID: 11314
		SHUFFLE_IDLE,
		// Token: 0x04002C33 RID: 11315
		SHUFFLE_INDICATE,
		// Token: 0x04002C34 RID: 11316
		SHUFFLE_PRESHUFFLE,
		// Token: 0x04002C35 RID: 11317
		SHUFFLE_SHUFFLE,
		// Token: 0x04002C36 RID: 11318
		SHUFFLE_POSTSHUFFLE
	}

	// Token: 0x02000472 RID: 1138
	private enum ROWSTATES
	{
		// Token: 0x04002C38 RID: 11320
		ROWSTATE_IDLE,
		// Token: 0x04002C39 RID: 11321
		ROWSTATE_RIGHT,
		// Token: 0x04002C3A RID: 11322
		ROWSTATE_LEFT,
		// Token: 0x04002C3B RID: 11323
		ROWSTATE_DOWN = 1,
		// Token: 0x04002C3C RID: 11324
		ROWSTATE_UP
	}

	// Token: 0x02000473 RID: 1139
	private enum SHUFFLEMODES
	{
		// Token: 0x04002C3E RID: 11326
		SHUFFLING_ROWS,
		// Token: 0x04002C3F RID: 11327
		SHUFFLING_COLS
	}

	// Token: 0x02000474 RID: 1140
	private enum CUBETYPE
	{
		// Token: 0x04002C41 RID: 11329
		TYPE_EMPTY,
		// Token: 0x04002C42 RID: 11330
		TYPE_CUBE,
		// Token: 0x04002C43 RID: 11331
		TYPE_COUNT
	}

	// Token: 0x02000475 RID: 1141
	private enum ANIMS
	{
		// Token: 0x04002C45 RID: 11333
		ANIM_FRONT,
		// Token: 0x04002C46 RID: 11334
		ANIM_LEFT,
		// Token: 0x04002C47 RID: 11335
		ANIM_BACK,
		// Token: 0x04002C48 RID: 11336
		ANIM_RIGHT,
		// Token: 0x04002C49 RID: 11337
		ANIM_DEATH,
		// Token: 0x04002C4A RID: 11338
		ANIM_COUNT
	}

	// Token: 0x02000476 RID: 1142
	private enum CUBE_ANIM
	{
		// Token: 0x04002C4C RID: 11340
		CUBE_ANIM_KILL,
		// Token: 0x04002C4D RID: 11341
		CUBE_ANIM_SPAWN = 3
	}

	// Token: 0x02000477 RID: 1143
	private enum SAFKA_ANIM
	{
		// Token: 0x04002C4F RID: 11343
		SAFKA_ANIM_SPAWN,
		// Token: 0x04002C50 RID: 11344
		SAFKA_ANIM_IDLE,
		// Token: 0x04002C51 RID: 11345
		SAFKA_ANIM_DEATH,
		// Token: 0x04002C52 RID: 11346
		SAFKA_ANIM_COUNT
	}

	// Token: 0x02000478 RID: 1144
	private enum PHOTO_ANIM
	{
		// Token: 0x04002C54 RID: 11348
		PHOTO_ANIM_SPAWN,
		// Token: 0x04002C55 RID: 11349
		PHOTO_ANIM_IDLE,
		// Token: 0x04002C56 RID: 11350
		PHOTO_ANIM_DEATH,
		// Token: 0x04002C57 RID: 11351
		PHOTO_ANIM_COUNT
	}

	// Token: 0x02000479 RID: 1145
	private enum CHAR
	{
		// Token: 0x04002C59 RID: 11353
		ILO,
		// Token: 0x04002C5A RID: 11354
		MILO
	}

	// Token: 0x0200047A RID: 1146
	private enum MENUSTATE
	{
		// Token: 0x04002C5C RID: 11356
		NONE = -1,
		// Token: 0x04002C5D RID: 11357
		TITLESCREEN,
		// Token: 0x04002C5E RID: 11358
		HOWTOPLAY,
		// Token: 0x04002C5F RID: 11359
		HIGHSCORES,
		// Token: 0x04002C60 RID: 11360
		MINIGAME
	}

	// Token: 0x0200047B RID: 1147
	private enum MenuOptionIndex
	{
		// Token: 0x04002C62 RID: 11362
		StartGame,
		// Token: 0x04002C63 RID: 11363
		Quit,
		// Token: 0x04002C64 RID: 11364
		Count
	}
}
