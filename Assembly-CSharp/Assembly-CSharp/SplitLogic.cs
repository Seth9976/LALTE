using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x020001B2 RID: 434
public class SplitLogic : MonoBehaviour
{
	// Token: 0x060016CF RID: 5839 RVA: 0x000CEF34 File Offset: 0x000CD134
	private void ShowExplodePreview(int nBlockID)
	{
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < 4; i++)
		{
			SplitLogic.ExplodePreview explodePreview = this.m_hExplodePreview[i];
			if (explodePreview.nBlockID == nBlockID)
			{
				num = i;
			}
			else if (explodePreview.nBlockID == -1)
			{
				num2 = i;
			}
			else if (explodePreview.nSpriteAnim == SplitLogic.ExplodePreview.SpriteAnim.Show)
			{
				explodePreview.nSpriteAnim = SplitLogic.ExplodePreview.SpriteAnim.Hide;
			}
		}
		if (num != -1)
		{
			num2 = num;
		}
		if (num2 != -1)
		{
			SplitLogic.ExplodePreview explodePreview2 = this.m_hExplodePreview[num2];
			explodePreview2.nSpriteAnim = SplitLogic.ExplodePreview.SpriteAnim.Show;
			if (explodePreview2.nBlockID != nBlockID)
			{
				explodePreview2.nBlockID = nBlockID;
				explodePreview2.fSpriteInterpolator = 0f;
				explodePreview2.hUI.hRenderer.enabled = true;
				explodePreview2.hUI.hTransitionData.vPosition.x = this.m_hBlockList[explodePreview2.nBlockID].fX + this.m_hBlockList[explodePreview2.nBlockID].fWidth * 0.5f - 4.5f;
				explodePreview2.hUI.hTransitionData.vPosition.y = this.m_hBlockList[explodePreview2.nBlockID].fY + this.m_hBlockList[explodePreview2.nBlockID].fHeight * 0.5f - 5.5f;
				explodePreview2.hUI.hTransform.localPosition = explodePreview2.hUI.hTransitionData.vPosition;
			}
		}
	}

	// Token: 0x060016D0 RID: 5840 RVA: 0x000CF09C File Offset: 0x000CD29C
	private void HideExplodePreviews(bool bImmediate = false)
	{
		if (bImmediate)
		{
			for (int i = 0; i < 4; i++)
			{
				SplitLogic.ExplodePreview explodePreview = this.m_hExplodePreview[i];
				explodePreview.nBlockID = -1;
				explodePreview.hUI.hRenderer.enabled = false;
				explodePreview.nSpriteAnim = SplitLogic.ExplodePreview.SpriteAnim.None;
			}
			return;
		}
		for (int j = 0; j < 4; j++)
		{
			SplitLogic.ExplodePreview explodePreview2 = this.m_hExplodePreview[j];
			if (explodePreview2.nSpriteAnim == SplitLogic.ExplodePreview.SpriteAnim.Show)
			{
				explodePreview2.nSpriteAnim = SplitLogic.ExplodePreview.SpriteAnim.Hide;
			}
		}
	}

	// Token: 0x060016D1 RID: 5841 RVA: 0x000CF104 File Offset: 0x000CD304
	public void Init()
	{
		if (this.m_bInitiated)
		{
			return;
		}
		this.m_bInitiated = true;
		this.m_hSaveDataHighScoreList.Clear();
		for (int i = 0; i < 7; i++)
		{
			this.m_hSaveDataHighScoreList.Add(new SplitLogic.SGScoreDesc());
		}
		this.m_hMenuNavigator.SetSelectionWrapMode(SGMenuNavigator.SelectionWrapMode.Free);
		this.m_hMenuNavigator.SetNumOptions(1, 1);
		this.m_nLayerMask = 1 << base.gameObject.layer;
		this.GameScript = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<SplitGame>(base.transform);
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
		SplitLogic.GameRuleSet.SetDefault();
		this.m_hGameMaterialInstances = new Material[15];
		this.m_hGameMaterialInstances[0] = this.GameScript.gameConfig.GAMEMATERIAL_CROSS;
		this.m_hGameMaterialInstances[1] = this.GameScript.gameConfig.GAMEMATERIAL_SPLIT;
		this.m_hGameMaterialInstances[2] = this.GameScript.gameConfig.GAMEMATERIAL_NOSPLIT;
		this.m_hGameMaterialInstances[3] = this.GameScript.gameConfig.GAMEMATERIAL_NOCROSS;
		this.m_hGameMaterialInstances[4] = this.GameScript.gameConfig.GAMEMATERIAL_DIRECTOR;
		this.m_hGameMaterialInstances[5] = this.GameScript.gameConfig.GAMEMATERIAL_TITLESCREEN;
		this.m_hGameMaterialInstances[6] = this.GameScript.gameConfig.GAMEMATERIAL_BLOCK;
		this.m_hGameMaterialInstances[7] = this.GameScript.gameConfig.GAMEMATERIAL_DIVIDER;
		this.m_hGameMaterialInstances[8] = this.GameScript.gameConfig.GAMEMATERIAL_SELECTOR;
		this.m_hGameMaterialInstances[9] = this.GameScript.gameConfig.GAMEMATERIAL_PREVIEWLINE;
		this.m_hGameMaterialInstances[10] = this.GameScript.gameConfig.GAMEMATERIAL_PREVIEWLINE_NOSPLIT;
		this.m_hGameMaterialInstances[11] = this.GameScript.gameConfig.GAMEMATERIAL_NUMBERS;
		this.m_hGameMaterialInstances[12] = this.GameScript.gameConfig.GAMEMATERIAL_MENU_BG;
		this.m_hGameMaterialInstances[13] = this.GameScript.gameConfig.GAMEMATERIAL_EXPLODEPREVIEW;
		this.m_hGameMaterialInstances[14] = this.GameScript.gameConfig.GAMEMATERIAL_EXPLODENOSPLIT;
		GameObject mainMenuParent = this.GameScript.mainMenuParent;
		this.m_hMainMenuPartArray = new SplitUtils.SGGameObject[7];
		this.m_hMainMenuPartArray[0] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.titleScreenTemplate, "title", new Vector3(0f, 32f, 0f), new Vector3(160f, 32f, 1f), Vector3.zero, mainMenuParent);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hMainMenuPartArray[0]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hMainMenuPartArray[0].hMesh, 1f, 0.2f, 0f, 0.8f);
		this.m_hMainMenuPartArray[1] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.titleScreenTemplate, "startgame", new Vector3(0f, -8f, 0f), new Vector3(160f, 8f, 1f), Vector3.zero, mainMenuParent);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hMainMenuPartArray[1]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hMainMenuPartArray[1].hMesh, 1f, 0.05f, 0f, 0.75f);
		this.m_hMainMenuPartArray[2] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.titleScreenTemplate, "highscores", new Vector3(0f, -20f, 0f), new Vector3(160f, 8f, 1f), Vector3.zero, mainMenuParent);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hMainMenuPartArray[2]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hMainMenuPartArray[2].hMesh, 1f, 0.05f, 0f, 0.7f);
		SplitUtils.GameObjectHandler.SetMeshVertexColorSingleValue(this.m_hMainMenuPartArray[2], 0.39215687f);
		this.m_hMainMenuPartArray[3] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.titleScreenTemplate, "quitgame", new Vector3(0f, -32f, 0f), new Vector3(160f, 8f, 1f), Vector3.zero, mainMenuParent);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hMainMenuPartArray[3]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hMainMenuPartArray[3].hMesh, 1f, 0.05f, 0f, 0.65f);
		SplitUtils.GameObjectHandler.SetMeshVertexColorSingleValue(this.m_hMainMenuPartArray[3], 0.39215687f);
		this.m_hMainMenuPartArray[4] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.titleScreenTemplate, "copyright", new Vector3(0f, -70f, 0f), new Vector3(160f, 8f, 1f), Vector3.zero, mainMenuParent);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hMainMenuPartArray[4]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hMainMenuPartArray[4].hMesh, 1f, 0.05f, 0f, 0.6f);
		SplitUtils.GameObjectHandler.SetMeshVertexColorSingleValue(this.m_hMainMenuPartArray[4], 0.39215687f);
		this.m_hMainMenuPartArray[5] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.titleScreenTemplate, "selector_top", new Vector3(0f, -3f, -1f), new Vector3(this.GameScript.gameConfig.GAMESCENE_WIDTH, 1f, 1f), Vector3.zero, mainMenuParent);
		this.m_hMainMenuPartArray[5].hRenderer.sharedMaterial = this.m_hGameMaterialInstances[8];
		this.m_hMainMenuPartArray[6] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.titleScreenTemplate, "selector_bottom", new Vector3(0f, -11f, -1f), new Vector3(this.GameScript.gameConfig.GAMESCENE_WIDTH, 1f, 1f), Vector3.zero, mainMenuParent);
		this.m_hMainMenuPartArray[6].hRenderer.sharedMaterial = this.m_hGameMaterialInstances[8];
		GameObject pauseMenuParent = this.GameScript.pauseMenuParent;
		this.m_hPauseMenuPartArray = new SplitUtils.SGGameObject[5];
		this.m_hPauseMenuPartArray[0] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "bg", new Vector3(0f, 0f, -10f), new Vector3(this.GameScript.gameConfig.GAMESCENE_WIDTH, this.GameScript.gameConfig.GAMESCENE_HEIGHT, 1f), Vector3.zero, pauseMenuParent);
		this.m_hPauseMenuPartArray[0].hRenderer.sharedMaterial = this.m_hGameMaterialInstances[12];
		this.m_hPauseMenuPartArray[1] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.titleScreenTemplate, "continue", new Vector3(0f, 4f, -11f), new Vector3(160f, 8f, 1f), Vector3.zero, pauseMenuParent);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hPauseMenuPartArray[1]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hPauseMenuPartArray[1].hMesh, 1f, 0.05f, 0f, 0.45f);
		this.m_hPauseMenuPartArray[2] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.titleScreenTemplate, "endgame", new Vector3(0f, -8f, -11f), new Vector3(160f, 8f, 1f), Vector3.zero, pauseMenuParent);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hPauseMenuPartArray[2]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hPauseMenuPartArray[2].hMesh, 1f, 0.05f, 0f, 0.4f);
		SplitUtils.GameObjectHandler.SetMeshVertexColorSingleValue(this.m_hPauseMenuPartArray[2], 0.39215687f);
		this.m_hPauseMenuPartArray[3] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.titleScreenTemplate, "selector_top", new Vector3(0f, 9f, -12f), new Vector3(this.GameScript.gameConfig.GAMESCENE_WIDTH, 1f, 1f), Vector3.zero, pauseMenuParent);
		this.m_hPauseMenuPartArray[3].hRenderer.sharedMaterial = this.m_hGameMaterialInstances[8];
		this.m_hPauseMenuPartArray[4] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.titleScreenTemplate, "selector_bottom", new Vector3(0f, 1f, -12f), new Vector3(this.GameScript.gameConfig.GAMESCENE_WIDTH, 1f, 1f), Vector3.zero, pauseMenuParent);
		this.m_hPauseMenuPartArray[4].hRenderer.sharedMaterial = this.m_hGameMaterialInstances[8];
		GameObject highScoresParent = this.GameScript.highScoresParent;
		this.m_hHighScoresPartArray = new SplitUtils.SGGameObject[25];
		this.m_hHighScoresPartArray[0] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "bg", Vector3.zero, new Vector3(this.GameScript.gameConfig.GAMESCENE_WIDTH, this.GameScript.gameConfig.GAMESCENE_HEIGHT, 1f), Vector3.zero, highScoresParent);
		this.m_hHighScoresPartArray[0].hRenderer.sharedMaterial = this.m_hGameMaterialInstances[0];
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hHighScoresPartArray[0]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hHighScoresPartArray[0].hMesh, this.GameScript.gameConfig.GAMESCENE_WIDTH / 16f, this.GameScript.gameConfig.GAMESCENE_HEIGHT / 16f, 0f, 0f);
		this.m_hHighScoresPartArray[1] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "banner", new Vector3(0f, 0f, -1f), new Vector3(this.GameScript.gameConfig.GAMESCENE_WIDTH, 128f, 1f), Vector3.zero, highScoresParent);
		this.m_hHighScoresPartArray[1].hRenderer.sharedMaterial = this.m_hGameMaterialInstances[12];
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hHighScoresPartArray[1]);
		this.m_hHighScoresPartArray[2] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "scoretitle", new Vector3(-8f, 44.5f, -2f), new Vector3(50f, 7f, 1f), Vector3.zero, highScoresParent);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hHighScoresPartArray[2]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hHighScoresPartArray[2].hMesh, 1f, 0.25f, 0f, 0.5f);
		this.m_hHighScoresPartArray[3] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "splitstitle", new Vector3(30f, 44.5f, -2f), new Vector3(50f, 7f, 1f), Vector3.zero, highScoresParent);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hHighScoresPartArray[3]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hHighScoresPartArray[3].hMesh, 1f, 0.25f, 0f, 0.25f);
		for (int j = 0; j < 7; j++)
		{
			this.m_hHighScoresPartArray[4 + j * 3] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "rank", new Vector3(-67f, 30.5f - (float)j * 12f, -2f), Vector3.one, Vector3.zero, highScoresParent);
			this.CreateNumberText(this.m_hHighScoresPartArray[4 + j * 3], (j + 1).ToString(), true);
			this.m_hHighScoresPartArray[5 + j * 3] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "score", new Vector3(-6f, 30.5f - (float)j * 12f, -2f), Vector3.one, Vector3.zero, highScoresParent);
			this.m_hHighScoresPartArray[6 + j * 3] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "splits", new Vector3(52f, 30.5f - (float)j * 12f, -2f), Vector3.one, Vector3.zero, highScoresParent);
		}
		this.UpdateHighScoreTexts();
		GameObject miniGameParent = this.GameScript.miniGameParent;
		this.m_hMiniGameLineParent = SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.GameScript.miniGameParent, "lineparent");
		this.m_hMiniGameBallPivot = SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.m_hMiniGameLineParent.hGameObject, "pivot");
		this.m_hMiniGamePartArray = new SplitUtils.SGGameObject[5];
		this.m_hMiniGamePartArray[0] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.m_hMiniGameLineParent.hGameObject, "line");
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hMiniGamePartArray[0]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hMiniGamePartArray[0].hMesh, 0.015625f, 0.015625f, 0.078125f, 0.328125f);
		this.m_hMiniGamePartArray[1] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "ball", new Vector3(0f, 24f, 0f), new Vector3(48f, 48f, 1f), Vector3.zero, miniGameParent);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hMiniGamePartArray[1]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hMiniGamePartArray[1].hMesh, 0.03125f, 0.03125f, 0f, 0.65625f);
		this.m_hMiniGamePartArray[2] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "text01", new Vector3(0f, this.GameScript.gameConfig.GAMESCENE_HALFHEIGHT - 56f, 0f), Vector3.one, Vector3.zero, miniGameParent);
		this.m_hMiniGamePartArray[3] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "text01", new Vector3(0f, -this.GameScript.gameConfig.GAMESCENE_HALFHEIGHT + 100f, 0f), Vector3.one, Vector3.zero, miniGameParent);
		this.m_hMiniGamePartArray[4] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "countdown", Vector3.zero, new Vector3(0.6666667f, 0.6666667f, 1f), Vector3.zero, this.m_hMiniGamePartArray[1].hGameObject);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hMiniGamePartArray[4]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hMiniGamePartArray[4].hMesh, 0.03125f, 0.03125f, 0f, 0.9375f);
		this.m_hMiniGameScoreParent = SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.GameScript.miniGameParent, "scorecounter");
		this.m_hMiniGameScoreParent.hTransitionData.vPosition.y = this.GameScript.gameConfig.GAMESCENE_HALFHEIGHT - 96f;
		this.m_hMiniGameScoreParent.hTransform.localPosition = this.m_hMiniGameScoreParent.hTransitionData.vPosition;
		this.m_hMiniGameScoreCounter = new SplitUtils.SGGameObject[8];
		for (int k = 0; k < 8; k++)
		{
			this.m_hMiniGameScoreCounter[k] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.m_hMiniGameScoreParent.hGameObject, string.Format("score_{0}", k));
			SplitUtils.GameObjectHandler.CloneMesh(this.m_hMiniGameScoreCounter[k]);
		}
		this.m_hMiniGameBestScoreParent = SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.GameScript.miniGameParent, "bestscorecounter");
		this.m_hMiniGameBestScoreParent.hTransitionData.vPosition.y = -this.GameScript.gameConfig.GAMESCENE_HALFHEIGHT + 60f;
		this.m_hMiniGameBestScoreParent.hTransform.localPosition = this.m_hMiniGameBestScoreParent.hTransitionData.vPosition;
		this.m_hMiniGameBestScoreCounter = new SplitUtils.SGGameObject[8];
		for (int l = 0; l < 8; l++)
		{
			this.m_hMiniGameBestScoreCounter[l] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.m_hMiniGameBestScoreParent.hGameObject, string.Format("score_{0}", l));
			SplitUtils.GameObjectHandler.CloneMesh(this.m_hMiniGameBestScoreCounter[l]);
		}
		this.m_hMainCameraParent = SplitUtils.GameObjectHandler.CreateSGGameObjectViaInstance(this.GameScript.gameCamera.gameObject);
		this.m_hBoard = SplitUtils.GameObjectHandler.CreateSGGameObjectViaInstance(this.GameScript.boardParent);
		this.m_hBorderArray = new SplitUtils.SGGameObject[4];
		this.m_hBorderArray[0] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "border_top", new Vector3(0f, 77f, -8f), new Vector3(this.GameScript.gameConfig.GAMESCENE_WIDTH, 35f, 1f), Vector3.zero, this.m_hBoard.hGameObject);
		this.m_hBorderArray[1] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "border_left", new Vector3(-77.5f, 0f, -8.1f), new Vector3(25f, this.GameScript.gameConfig.GAMESCENE_HEIGHT, 1f), Vector3.zero, this.m_hBoard.hGameObject);
		this.m_hBorderArray[2] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "border_right", new Vector3(77.5f, 0f, -8.1f), new Vector3(25f, this.GameScript.gameConfig.GAMESCENE_HEIGHT, 1f), Vector3.zero, this.m_hBoard.hGameObject);
		this.m_hBorderArray[3] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "border_bottom", new Vector3(0f, -82f, -8.1f), new Vector3(this.GameScript.gameConfig.GAMESCENE_WIDTH, 23f, 1f), Vector3.zero, this.m_hBoard.hGameObject);
		for (int m = 0; m < 4; m++)
		{
			this.m_hBorderArray[m].hRenderer.sharedMaterial = this.m_hGameMaterialInstances[12];
		}
		this.GameSession = new SplitLogic.SGGameSession();
		GameObject scoreCounterParent = this.GameScript.scoreCounterParent;
		GameObject splitCounterParent = this.GameScript.splitCounterParent;
		GameObject explodeCounterParent = this.GameScript.explodeCounterParent;
		scoreCounterParent.transform.localPosition = new Vector3(-53.5f, 68.5f, -9f);
		splitCounterParent.transform.localPosition = new Vector3(53.5f, 68.5f, -9f);
		explodeCounterParent.transform.localPosition = new Vector3(12f, 68.5f, -9f);
		this.m_hScoreCounterTitle = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "title", new Vector3(12.5f, 0f, 1f), new Vector3(50f, 7f, 1f), Vector3.zero, scoreCounterParent);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hScoreCounterTitle);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hScoreCounterTitle.hMesh, 1f, 0.25f, 0f, 0.5f);
		this.m_hSplitCounterTitle = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "title", new Vector3(-12.5f, 0f, 1f), new Vector3(50f, 7f, 1f), Vector3.zero, splitCounterParent);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hSplitCounterTitle);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hSplitCounterTitle.hMesh, 1f, 0.25f, 0f, 0.25f);
		this.m_hScoreCounter = new SplitUtils.SGGameObject[8];
		for (int n = 0; n < 8; n++)
		{
			this.m_hScoreCounter[n] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.GameScript.scoreCounterParent, string.Format("score_{0}", n));
			SplitUtils.GameObjectHandler.CloneMesh(this.m_hScoreCounter[n]);
		}
		this.m_hSplitCounter = new SplitUtils.SGGameObject[4];
		for (int num = 0; num < 4; num++)
		{
			this.m_hSplitCounter[num] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.GameScript.splitCounterParent, string.Format("split_{0}", num));
			SplitUtils.GameObjectHandler.CloneMesh(this.m_hSplitCounter[num]);
		}
		this.m_hExplodeCounter = new SplitLogic.ExlopdeUI[5];
		for (int num2 = 0; num2 < 5; num2++)
		{
			this.m_hExplodeCounter[num2] = new SplitLogic.ExlopdeUI();
			this.m_hExplodeCounter[num2].hUI = SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.GameScript.explodeCounterParent, string.Format("explode_{0}", num2));
			SplitUtils.GameObjectHandler.CloneMesh(this.m_hExplodeCounter[num2].hUI);
			this.m_hExplodeCounter[num2].SetSprite(1);
		}
		this.m_hExplodePreview = new SplitLogic.ExplodePreview[4];
		for (int num3 = 0; num3 < 4; num3++)
		{
			this.m_hExplodePreview[num3] = new SplitLogic.ExplodePreview();
			this.m_hExplodePreview[num3].hUI = SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.GameScript.explodePreviewParent, string.Format("explodepreview_{0}", num3));
			SplitUtils.GameObjectHandler.CloneMesh(this.m_hExplodePreview[num3].hUI);
			this.m_hExplodePreview[num3].hUI.hRenderer.enabled = false;
		}
		this.m_hPauseButton = new SplitLogic.PauseButtonUI();
		this.m_hPauseButton.Init(SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.GameScript.boardParent, "pausebutton"));
		this.m_hSplitDirector = SplitUtils.GameObjectHandler.CreateSGGameObjectViaInstance(this.GameScript.splitDirectorParent);
		this.m_hSplitDirector.hTransitionData.vPosition.x = 25f;
		this.m_hSplitDirector.hTransitionData.vPosition.y = 66f;
		this.m_hSplitDirector.hTransform.localPosition = (this.m_hSplitDirector.vTransitionInitialPos = this.m_hSplitDirector.hTransitionData.vPosition);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hSplitDirector);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hSplitDirector.hMesh, 0.5f, 0.25f, 0.5f, 0.75f);
		GameObject gameResultParent = this.GameScript.gameResultParent;
		this.m_hGameResultPartArray = new SplitUtils.SGGameObject[11];
		this.m_hGameResultPartArray[0] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "bg", Vector3.zero, new Vector3(this.GameScript.gameConfig.GAMESCENE_WIDTH, this.GameScript.gameConfig.GAMESCENE_HEIGHT, 1f), Vector3.zero, gameResultParent);
		this.m_hGameResultPartArray[0].hRenderer.sharedMaterial = this.m_hGameMaterialInstances[0];
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hGameResultPartArray[0]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hGameResultPartArray[0].hMesh, this.GameScript.gameConfig.GAMESCENE_WIDTH / 16f, this.GameScript.gameConfig.GAMESCENE_HEIGHT / 16f, 0f, 0f);
		for (int num4 = 0; num4 < 3; num4++)
		{
			int num5 = 1 + num4;
			float num6 = 0f;
			if (num4 != 1)
			{
				if (num4 == 2)
				{
					num6 = -33f;
				}
			}
			else
			{
				num6 = 32f;
			}
			this.m_hGameResultPartArray[num5] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "banner" + num4.ToString(), new Vector3(0f, num6, -1f), new Vector3(this.GameScript.gameConfig.GAMESCENE_WIDTH, 32f, 1f), Vector3.zero, gameResultParent);
			this.m_hGameResultPartArray[num5].hRenderer.sharedMaterial = this.m_hGameMaterialInstances[12];
			SplitUtils.GameObjectHandler.CloneMesh(this.m_hGameResultPartArray[num5]);
		}
		this.m_hGameResultPartArray[4] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.titleScreenTemplate, "nomoresplits", new Vector3(0f, 0f, -2f), new Vector3(160f, 8f, 1f), Vector3.zero, gameResultParent);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hGameResultPartArray[4]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hGameResultPartArray[4].hMesh, 1f, 0.05f, 0f, 0.55f);
		this.m_hGameResultPartArray[5] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "scoretitle", new Vector3(8f, 37.5f, -2f), new Vector3(50f, 7f, 1f), Vector3.zero, gameResultParent);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hGameResultPartArray[5]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hGameResultPartArray[5].hMesh, 1f, 0.25f, 0f, 0.5f);
		this.m_hGameResultPartArray[6] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "splitstitle", new Vector3(-9f, -27.5f, -2f), new Vector3(50f, 7f, 1f), Vector3.zero, gameResultParent);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hGameResultPartArray[6]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hGameResultPartArray[6].hMesh, 1f, 0.25f, 0f, 0.25f);
		this.m_hGameResultPartArray[7] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "scorevalue", new Vector3(0f, 26.5f, -2f), Vector3.one, Vector3.zero, gameResultParent);
		this.m_hGameResultPartArray[8] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "splitsvalue", new Vector3(0f, -38.5f, -2f), Vector3.one, Vector3.zero, gameResultParent);
		this.m_hGameResultPartArray[9] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.titleScreenTemplate, "newhighscore", new Vector3(0f, -1f, -2f), new Vector3(160f, 8f, 1f), Vector3.zero, gameResultParent);
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hGameResultPartArray[9]);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hGameResultPartArray[9].hMesh, 1f, 0.05f, 0f, 0.5f);
		this.m_hGameResultPartArray[10] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.numbersTemplate, "newhighscorebg", new Vector3(0f, -0.5f, -1f), new Vector3(this.GameScript.gameConfig.GAMESCENE_WIDTH, 13f, 1f), Vector3.zero, gameResultParent);
		this.m_hGameResultPartArray[10].hRenderer.sharedMaterial = this.m_hGameMaterialInstances[12];
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hGameResultPartArray[10]);
		this.m_hPreviewLine = SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.GameScript.boardParent, "preview");
		SplitUtils.GameObjectHandler.CloneMesh(this.m_hPreviewLine);
		Renderer[] componentsInChildren = this.GameScript.GetComponentsInChildren<Renderer>(true);
		Dictionary<Material, Material> dictionary = new Dictionary<Material, Material>();
		for (int num7 = 0; num7 < 15; num7++)
		{
			Material material = this.m_hGameMaterialInstances[num7];
			Material material2 = (this.m_hGameMaterialInstances[num7] = global::UnityEngine.Object.Instantiate<Material>(this.m_hGameMaterialInstances[num7]));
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
		this.m_hMainMenuMusic.CopyFrom(this.GameScript.gameConfig.MainMenuMusic);
		this.m_hIngameMusic.CopyFrom(this.GameScript.gameConfig.IngameMusic);
		this.m_hResultsMusic.CopyFrom(this.GameScript.gameConfig.ResultsMusic);
		this.m_hHighScoreMusic.CopyFrom(this.GameScript.gameConfig.HighScoreMusic);
		this.m_hGameAudioPlaybackPriority.Add(this.GameScript.gameConfig.GameOverSound);
		this.m_hGameAudioPlaybackPriority.Add(this.GameScript.gameConfig.IncreaseExplodeSound);
		this.m_hGameAudioPlaybackPriority.Add(this.GameScript.gameConfig.BlocksLandSound);
		this.m_hGameAudioPlaybackPriority.Add(this.GameScript.gameConfig.BlocksFallSound);
		this.m_hGameAudioPlaybackPriority.Add(this.GameScript.gameConfig.BlocksClearedSound);
		this.m_hGameAudioPlaybackPriority.Add(this.GameScript.gameConfig.NewPointBlocksSound);
		this.m_hGameAudioPlaybackPriority.Add(this.GameScript.gameConfig.SplitHorizontalSound);
		this.m_hGameAudioPlaybackPriority.Add(this.GameScript.gameConfig.SplitVerticalSound);
	}

	// Token: 0x060016D2 RID: 5842 RVA: 0x000D0F19 File Offset: 0x000CF119
	public void OnActivate()
	{
		if (!this.m_bInitiated)
		{
			this.Init();
		}
		this.m_bQuitGameRequested = false;
		this.GameScript.gameCamera.enabled = true;
		this.GotoMenuState(SplitLogic.MENUSTATE.TITLESCREEN);
	}

	// Token: 0x060016D3 RID: 5843 RVA: 0x000D0F48 File Offset: 0x000CF148
	public void OnDeactivate()
	{
		this.OnReset(true);
	}

	// Token: 0x060016D4 RID: 5844 RVA: 0x000D0F54 File Offset: 0x000CF154
	public void OnReset(bool bLoadState = false)
	{
		if (!this.m_bInitiated)
		{
			return;
		}
		this.GameScript.gameCamera.enabled = false;
		this.m_hGameAudioPlaybackQueue.Clear();
		this.m_fIngameMusicPauseTime = -1f;
		this.m_hIngameMusic.Stop(true, 0f, false);
		this.m_hResultsMusic.Stop(true, 0f, false);
		this.m_hMainMenuMusic.Stop(true, 0f, false);
		this.m_hHighScoreMusic.Stop(true, 0f, false);
		this.m_nSelectedBlockID = -1;
		this.m_nLastSplitBlockID = -1;
		this.m_nLastExplodeBlockID = -1;
		this.m_fExplodableSelectAnimTime = 0f;
		this.m_bExplodableSelectInProgress = false;
		this.m_nCurrentExplodeCount = this.GameScript.gameConfig.InitialExplodeCount;
		this.m_nNumberBlocksSinceExplodeIncrease = 0;
		this.m_bSilentSelection = false;
		this.m_bSplitLeftToRight = true;
		this.m_fTimeSinceBoardBounce = float.MaxValue;
		this.m_fFallingBlockDelay = 0f;
		this.m_bBlockFallInProgress = false;
		this.m_nActiveBlockCount = 0;
		this.m_nLastCreatedBlockType = 0;
		this.m_fPreviewLineTextureOffset = 0f;
		this.m_fMenuStateTimer = 0f;
		this.m_nMenuState = SplitLogic.MENUSTATE.NONE;
		this.m_nPrevMenuState = SplitLogic.MENUSTATE.NONE;
		this.m_nMainMenuSelectedIndex = 1;
		for (int i = 0; i < 7; i++)
		{
			this.m_hMainMenuPartArray[i].hRenderer.enabled = false;
		}
		this.m_hPauseButton.Reset();
		this.m_nPauseMenuSelectedIndex = 1;
		for (int j = 0; j < 5; j++)
		{
			this.m_hPauseMenuPartArray[j].hRenderer.enabled = false;
		}
		for (int k = 0; k < 25; k++)
		{
			this.m_hHighScoresPartArray[k].hRenderer.enabled = false;
		}
		this.m_nGameOverState = -1;
		this.m_fGameOverStateTimer = 0f;
		for (int l = 0; l < 11; l++)
		{
			this.m_hGameResultPartArray[l].hRenderer.enabled = false;
		}
		this.m_hPreviewLine.hRenderer.enabled = false;
		for (int m = 0; m < 4; m++)
		{
			this.m_hBorderArray[m].hRenderer.enabled = false;
		}
		this.m_fSplitDirectorTimer = 0f;
		this.m_bSplitDirectorInMotion = false;
		this.m_bRequestedVerticalDirector = false;
		this.m_hScoreCounterTitle.hRenderer.enabled = false;
		this.m_hSplitCounterTitle.hRenderer.enabled = false;
		this.m_hSplitDirector.hRenderer.enabled = false;
		for (int n = 0; n < 8; n++)
		{
			this.m_hScoreCounter[n].hRenderer.enabled = false;
		}
		for (int num = 0; num < 4; num++)
		{
			this.m_hSplitCounter[num].hRenderer.enabled = false;
		}
		this.HideExplodePreviews(true);
		for (int num2 = 0; num2 < 5; num2++)
		{
			this.m_hExplodeCounter[num2].hUI.hRenderer.enabled = false;
			this.m_hExplodeCounter[num2].nSpriteAnim = SplitLogic.ExlopdeUI.SpriteAnim.None;
		}
		for (int num3 = 0; num3 < this.m_nBlockCount; num3++)
		{
			this.m_hBlockList[num3].hBlockParent.hGameObject.SetActive(false);
		}
		this.m_nMiniGameState = -1;
		this.m_fMiniGameStateTimer = 0f;
		this.m_nMiniGameScore = 0;
		this.m_nMiniGameCountdown = -1;
		this.m_nMiniGameDifficulty = 0;
		this.m_nMiniGameStepAudioIndex = 0;
		this.m_nMiniGameDifficultyCounter = 0;
		this.m_fMiniGameSinusTimer = 0f;
		this.m_fMiniGameRandomSinus = 0f;
		this.m_fMiniGameLineRotation = 0f;
		this.m_fMiniGameLineHalfWidth = 200f;
		this.m_fMiniGameTimeSinceFreeFall = 0f;
		this.m_fMiniGameGyroInitialRotation = 0f;
		this.m_fMiniGameBallAngularVelocity = 0f;
		this.m_fMiniGameTimeSinceDifficultyCount = 0f;
		this.m_vMiniGameBallVelocity = Vector3.zero;
		for (int num4 = 0; num4 < 5; num4++)
		{
			this.m_hMiniGamePartArray[num4].hRenderer.enabled = false;
		}
		for (int num5 = 0; num5 < 8; num5++)
		{
			this.m_hMiniGameScoreCounter[num5].hRenderer.enabled = false;
			this.m_hMiniGameBestScoreCounter[num5].hRenderer.enabled = false;
		}
		if (!bLoadState)
		{
			this.m_nMiniGameBestScore = 0;
			for (int num6 = 0; num6 < this.m_hSaveDataHighScoreList.Count; num6++)
			{
				this.m_hSaveDataHighScoreList[num6].nScore = 0;
				this.m_hSaveDataHighScoreList[num6].nSplits = 0;
			}
			this.UpdateHighScoreTexts();
		}
	}

	// Token: 0x060016D5 RID: 5845 RVA: 0x000D13A4 File Offset: 0x000CF5A4
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			SplitLogic.SPLITSTATE splitstate = (SplitLogic.SPLITSTATE)objectstate;
			this.m_hSaveDataHighScoreList = new List<SplitLogic.SGScoreDesc>(splitstate.hHighScoreList);
			this.OnReset(true);
			this.UpdateHighScoreTexts();
		}
		int num = 0;
		int i = 0;
		int count = this.m_hSaveDataHighScoreList.Count;
		while (i < count)
		{
			num = Mathf.Max(this.m_hSaveDataHighScoreList[i].nSplits, num);
			i++;
		}
		FuzzyAchievementHandler.ReportSplit2Score(num, false);
	}

	// Token: 0x060016D6 RID: 5846 RVA: 0x000D1424 File Offset: 0x000CF624
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		SplitLogic.SPLITSTATE splitstate = new SplitLogic.SPLITSTATE();
		splitstate.hHighScoreList = new List<SplitLogic.SGScoreDesc>(this.m_hSaveDataHighScoreList);
		hSaveData.hObjectStates.Add(this, splitstate);
	}

	// Token: 0x060016D7 RID: 5847 RVA: 0x000D1458 File Offset: 0x000CF658
	private void UpdateHighScoreTexts()
	{
		for (int i = 0; i < 7; i++)
		{
			int nScore = this.m_hSaveDataHighScoreList[i].nScore;
			int nSplits = this.m_hSaveDataHighScoreList[i].nSplits;
			this.CreateNumberText(this.m_hHighScoresPartArray[5 + i * 3], nScore.ToString(), true);
			this.CreateNumberText(this.m_hHighScoresPartArray[6 + i * 3], nSplits.ToString(), true);
			SplitUtils.GameObjectHandler.SetMeshVertexColorSingleValue(this.m_hHighScoresPartArray[5 + i * 3], (nScore > 0) ? 1f : 0.39215687f);
			SplitUtils.GameObjectHandler.SetMeshVertexColorSingleValue(this.m_hHighScoresPartArray[6 + i * 3], (nScore > 0) ? 1f : 0.39215687f);
		}
	}

	// Token: 0x060016D8 RID: 5848 RVA: 0x000D1514 File Offset: 0x000CF714
	private void CreateNumberText(SplitUtils.SGGameObject hInst, string sText, bool bRightAligned = false)
	{
		hInst.hGameObject.GetComponent<MeshFilter>().sharedMesh = (hInst.hMesh = this.CreateTextMesh(sText, bRightAligned));
		hInst.hInitialColorData = new Color[hInst.hMesh.vertexCount];
		hInst.hCurrentColorData = new Color[hInst.hMesh.vertexCount];
		for (int i = 0; i < hInst.hMesh.vertexCount; i++)
		{
			hInst.hInitialColorData[i] = (hInst.hCurrentColorData[i] = Color.white);
		}
	}

	// Token: 0x060016D9 RID: 5849 RVA: 0x000D15A4 File Offset: 0x000CF7A4
	private Mesh CreateTextMesh(string sText, bool bRightAligned = false)
	{
		sText.Replace(" ", "");
		float num = 5f;
		float num2 = 7f;
		float num3 = 4f;
		int length = sText.Length;
		int length2 = sText.Length;
		float num4 = 0f;
		float num5 = (float)((int)(num * 0.5f));
		Color[] array = new Color[length2 * 4];
		Vector2[] array2 = new Vector2[length2 * 4];
		Vector3[] array3 = new Vector3[length2 * 4];
		int[] array4 = new int[length2 * 6];
		for (int i = 0; i < length; i++)
		{
			if (sText[i] == ' ')
			{
				num5 -= (float)((int)(num3 * 0.5f));
			}
			else
			{
				array4[i * 6] = i * 4 + 1;
				array4[i * 6 + 1] = i * 4;
				array4[i * 6 + 2] = i * 4 + 3;
				array4[i * 6 + 3] = i * 4 + 3;
				array4[i * 6 + 4] = i * 4;
				array4[i * 6 + 5] = i * 4 + 2;
				array3[i * 4] = new Vector3(0.5f * num5, 0.5f * num2, 0f) + new Vector3(num5 + (float)i * num3, 0f, 0f);
				array3[i * 4 + 1] = new Vector3(-0.5f * num5, 0.5f * num2, 0f) + new Vector3(num5 + (float)i * num3, 0f, 0f);
				array3[i * 4 + 2] = new Vector3(0.5f * num5, -0.5f * num2, 0f) + new Vector3(num5 + (float)i * num3, 0f, 0f);
				array3[i * 4 + 3] = new Vector3(-0.5f * num5, -0.5f * num2, 0f) + new Vector3(num5 + (float)i * num3, 0f, 0f);
				array[i * 4] = Color.white;
				array[i * 4 + 1] = Color.white;
				array[i * 4 + 2] = Color.white;
				array[i * 4 + 3] = Color.white;
				this.SetTextMeshUV(sText[i], ref array2, i * 4);
			}
		}
		float num6 = 0f;
		if (bRightAligned)
		{
			num4 += (float)((int)(array3[(length2 - 1) * 4].x - array3[1].x));
		}
		else
		{
			num4 = 2f + (float)length2 * 2f;
		}
		for (int j = 0; j < length2; j++)
		{
			Vector3[] array5 = array3;
			int num7 = j * 4 + 3;
			array5[num7].x = array5[num7].x + num6;
			Vector3[] array6 = array3;
			int num8 = j * 4 + 3;
			array6[num8].x = array6[num8].x - num4;
			array3[j * 4 + 3].x = (float)((int)array3[j * 4 + 3].x);
			array3[j * 4].x = array3[j * 4 + 3].x + num;
			array3[j * 4].y = array3[j * 4 + 3].y + num2;
			array3[j * 4 + 1].x = array3[j * 4 + 3].x;
			array3[j * 4 + 1].y = array3[j * 4 + 3].y + num2;
			array3[j * 4 + 2].x = array3[j * 4 + 3].x + num;
			array3[j * 4 + 2].y = array3[j * 4 + 3].y;
		}
		Mesh mesh = new Mesh();
		mesh.name = "text";
		mesh.vertices = array3;
		mesh.uv = array2;
		mesh.colors = array;
		mesh.triangles = array4;
		mesh.RecalculateBounds();
		return mesh;
	}

	// Token: 0x060016DA RID: 5850 RVA: 0x000D19D0 File Offset: 0x000CFBD0
	private void SetTextMeshUV(char c, ref Vector2[] uvs, int nOffset)
	{
		float num = 0.1f;
		float num2 = 0.25f;
		float num3 = 0f;
		float num4 = 0f;
		if (c >= '0' && c <= '9')
		{
			num4 = 0.75f;
			num3 += (float)(c - '0') * num;
		}
		uvs[nOffset] = new Vector2(num3 + num, num4 + num2);
		uvs[nOffset + 1] = new Vector2(num3, num4 + num2);
		uvs[nOffset + 2] = new Vector2(num3 + num, num4);
		uvs[nOffset + 3] = new Vector2(num3, num4);
	}

	// Token: 0x060016DB RID: 5851 RVA: 0x000D1A5E File Offset: 0x000CFC5E
	private void QueueGameAudio(SGScriptAudio hScriptAudio)
	{
		this.m_hGameAudioPlaybackQueue.AddUnique(hScriptAudio);
	}

	// Token: 0x060016DC RID: 5852 RVA: 0x000D1A70 File Offset: 0x000CFC70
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

	// Token: 0x060016DD RID: 5853 RVA: 0x000D1B34 File Offset: 0x000CFD34
	public void Restart()
	{
		this.m_fIngameCursorInputX = 0f;
		this.m_fIngameCursorInputY = 0f;
		this.m_nGameOverState = -1;
		this.m_fGameOverStateTimer = 0f;
		for (int i = 0; i < 11; i++)
		{
			this.m_hGameResultPartArray[i].hRenderer.enabled = false;
		}
		this.m_hBoard.hTransitionData.vPosition = this.m_hBoard.vTransitionInitialPos;
		this.m_hBoard.hTransform.localPosition = this.m_hBoard.hTransitionData.vPosition;
		this.GameSession.Restart();
		this.SetScoreCounter(0, this.m_hScoreCounter);
		this.SetSplitCounter(0);
		this.m_nSelectedBlockID = -1;
		this.m_nLastSplitBlockID = -1;
		this.m_nLastExplodeBlockID = -1;
		this.m_fExplodableSelectAnimTime = 0f;
		this.m_bExplodableSelectInProgress = false;
		this.m_nCurrentExplodeCount = this.GameScript.gameConfig.InitialExplodeCount;
		this.m_nNumberBlocksSinceExplodeIncrease = 0;
		this.m_bSilentSelection = false;
		this.m_fTimeSinceBoardBounce = float.MaxValue;
		this.m_fFallingBlockDelay = 0f;
		this.m_bBlockFallInProgress = false;
		this.m_nActiveBlockCount = 0;
		for (int j = 0; j < this.m_nBlockCount; j++)
		{
			this.m_hBlockList[j].bInPlay = false;
			this.m_hBlockList[j].bFalling = false;
			this.m_hBlockList[j].nInitialCountDown = -1;
			this.m_hBlockList[j].nCurrentCountDown = -1;
			this.m_hBlockList[j].nCurrentGameMaterialID = -1;
			this.m_hBlockList[j].hSameSizeNeighbours.Clear();
			this.m_hBlockList[j].hSelectionNeighbours.Clear();
			this.m_hBlockList[j].bActiveCollider = false;
			this.m_hBlockList[j].hBoxCollider.enabled = false;
		}
		this.m_bSplitLeftToRight = true;
		this.m_bRequestedVerticalDirector = !this.m_bSplitLeftToRight;
		this.SetSplitDirectorAnimFrame(this.m_bRequestedVerticalDirector, 0);
		this.AddBlock(0f, this.GameScript.gameConfig.BOARDOFFSETY, (float)this.GameScript.gameConfig.BOARDWIDTH, (float)this.GameScript.gameConfig.BOARDHEIGHT, 6, 1, 0);
	}

	// Token: 0x060016DE RID: 5854 RVA: 0x000D1D80 File Offset: 0x000CFF80
	private void StartNewGame()
	{
		this.m_bSilentSelection = true;
		this.m_hPauseButton.SetVisible(true);
		this.m_hScoreCounter[0].hRenderer.enabled = true;
		this.m_hSplitCounter[3].hRenderer.enabled = true;
		this.m_hScoreCounterTitle.hRenderer.enabled = true;
		this.m_hSplitCounterTitle.hRenderer.enabled = true;
		this.m_hSplitDirector.hRenderer.enabled = true;
		for (int i = 0; i < 5; i++)
		{
			this.m_hExplodeCounter[i].nSpriteAnim = SplitLogic.ExlopdeUI.SpriteAnim.None;
			this.m_hExplodeCounter[i].hUI.hRenderer.enabled = this.GameScript.gameConfig.ExplodeEnabled;
			this.m_hExplodeCounter[i].SetSprite((i < this.m_nCurrentExplodeCount) ? 0 : 1);
		}
		for (int j = 0; j < 4; j++)
		{
			this.m_hBorderArray[j].hRenderer.enabled = true;
		}
		this.m_fIngameMusicPauseTime = -1f;
		this.m_hMainMenuMusic.Stop(true, 0f, false);
		this.m_hIngameMusic.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
		this.m_hIngameMusic.PlayDedicated(0f, 0f);
		this.QueueGameAudio(this.GameScript.gameConfig.StartGameSound);
	}

	// Token: 0x060016DF RID: 5855 RVA: 0x000D1ECC File Offset: 0x000D00CC
	private void SetColorScheme(int nIndex)
	{
		nIndex = Mathf.Clamp(nIndex, 0, SplitLogic.COLORSCHEME.Length - 1);
		for (int i = 0; i < 15; i++)
		{
			this.m_hGameMaterialInstances[i].SetColor("_ColorScheme", SplitLogic.COLORSCHEME[nIndex]);
		}
		this.m_hGameMaterialInstances[11].SetColor("_ColorScheme", Color.white);
		this.m_hGameMaterialInstances[8].SetColor("_ColorScheme", Color.white);
		this.m_hGameMaterialInstances[4].SetColor("_ColorScheme", Color.white);
		this.m_hGameMaterialInstances[9].SetColor("_ColorScheme", Color.white);
		this.m_hGameMaterialInstances[5].SetColor("_ColorScheme", Color.white);
		this.m_hGameMaterialInstances[13].SetColor("_ColorScheme", Color.white);
		this.m_hGameMaterialInstances[10].SetColor("_ColorScheme", Color.white);
		this.GameScript.gameCamera.backgroundColor = ((this.m_nMenuState != SplitLogic.MENUSTATE.NONE) ? Color.black : SplitLogic.COLORSCHEME[nIndex]);
	}

	// Token: 0x060016E0 RID: 5856 RVA: 0x000D1FE8 File Offset: 0x000D01E8
	private void SetBlockMaterial(int nID, int nGameMaterialID)
	{
		if (this.m_hBlockList[nID].nCurrentGameMaterialID != nGameMaterialID)
		{
			this.m_hBlockList[nID].nCurrentGameMaterialID = nGameMaterialID;
			this.m_hBlockList[nID].hBlockInst.hRenderer.sharedMaterial = this.m_hGameMaterialInstances[nGameMaterialID];
		}
	}

	// Token: 0x060016E1 RID: 5857 RVA: 0x000D2040 File Offset: 0x000D0240
	private void SetBlockCounter(int nID, int nValue)
	{
		nValue = Mathf.Clamp(nValue, 0, 999);
		int num = ((nValue > 9) ? ((int)Mathf.Floor(Mathf.Log10((float)nValue) + 1f)) : 1);
		this.m_hBlockList[nID].hBlockDigitParent.hTransitionData.vPosition.x = this.m_hBlockList[nID].fWidth / 2f - 0.5f;
		this.m_hBlockList[nID].hBlockDigitParent.hTransitionData.vPosition.y = this.m_hBlockList[nID].fHeight / 2f - 0.5f;
		this.m_hBlockList[nID].hBlockDigitParent.hTransform.localPosition = this.m_hBlockList[nID].hBlockDigitParent.hTransitionData.vPosition;
		for (int i = 0; i < 3; i++)
		{
			this.m_hBlockList[nID].hBlockDigitArray[i].hRenderer.enabled = i + 1 <= num;
		}
		switch (num)
		{
		case 1:
			this.SetDigit(this.m_hBlockList[nID].hBlockDigitArray[0].hMesh, nValue);
			return;
		case 2:
			this.SetDigit(this.m_hBlockList[nID].hBlockDigitArray[1].hMesh, nValue / 10);
			nValue -= nValue / 10 * 10;
			this.SetDigit(this.m_hBlockList[nID].hBlockDigitArray[0].hMesh, nValue);
			return;
		case 3:
			this.SetDigit(this.m_hBlockList[nID].hBlockDigitArray[2].hMesh, nValue / 100);
			nValue -= nValue / 100 * 100;
			this.SetDigit(this.m_hBlockList[nID].hBlockDigitArray[1].hMesh, nValue / 10);
			nValue -= nValue / 10 * 10;
			this.SetDigit(this.m_hBlockList[nID].hBlockDigitArray[0].hMesh, nValue);
			return;
		default:
			return;
		}
	}

	// Token: 0x060016E2 RID: 5858 RVA: 0x000D2254 File Offset: 0x000D0454
	private int SetScoreCounter(int nValue, SplitUtils.SGGameObject[] hScoreCounter)
	{
		int num = ((nValue > 9) ? ((int)Mathf.Floor(Mathf.Log10((float)nValue) + 1f)) : 1);
		if (nValue > 9999999)
		{
			num = 8;
		}
		else if (nValue > 999999)
		{
			num = 7;
		}
		for (int i = 0; i < 8; i++)
		{
			hScoreCounter[i].hRenderer.enabled = i + 1 <= num;
		}
		switch (num)
		{
		case 1:
			this.SetDigit(hScoreCounter[0].hMesh, nValue);
			break;
		case 2:
			this.SetDigit(hScoreCounter[0].hMesh, nValue / 10);
			nValue -= nValue / 10 * 10;
			this.SetDigit(hScoreCounter[1].hMesh, nValue);
			break;
		case 3:
			this.SetDigit(hScoreCounter[0].hMesh, nValue / 100);
			nValue -= nValue / 100 * 100;
			this.SetDigit(hScoreCounter[1].hMesh, nValue / 10);
			nValue -= nValue / 10 * 10;
			this.SetDigit(hScoreCounter[2].hMesh, nValue);
			break;
		case 4:
			this.SetDigit(hScoreCounter[0].hMesh, nValue / 1000);
			nValue -= nValue / 1000 * 1000;
			this.SetDigit(hScoreCounter[1].hMesh, nValue / 100);
			nValue -= nValue / 100 * 100;
			this.SetDigit(hScoreCounter[2].hMesh, nValue / 10);
			nValue -= nValue / 10 * 10;
			this.SetDigit(hScoreCounter[3].hMesh, nValue);
			break;
		case 5:
			this.SetDigit(hScoreCounter[0].hMesh, nValue / 10000);
			nValue -= nValue / 10000 * 10000;
			this.SetDigit(hScoreCounter[1].hMesh, nValue / 1000);
			nValue -= nValue / 1000 * 1000;
			this.SetDigit(hScoreCounter[2].hMesh, nValue / 100);
			nValue -= nValue / 100 * 100;
			this.SetDigit(hScoreCounter[3].hMesh, nValue / 10);
			nValue -= nValue / 10 * 10;
			this.SetDigit(hScoreCounter[4].hMesh, nValue);
			break;
		case 6:
			this.SetDigit(hScoreCounter[0].hMesh, nValue / 100000);
			nValue -= nValue / 100000 * 100000;
			this.SetDigit(hScoreCounter[1].hMesh, nValue / 10000);
			nValue -= nValue / 10000 * 10000;
			this.SetDigit(hScoreCounter[2].hMesh, nValue / 1000);
			nValue -= nValue / 1000 * 1000;
			this.SetDigit(hScoreCounter[3].hMesh, nValue / 100);
			nValue -= nValue / 100 * 100;
			this.SetDigit(hScoreCounter[4].hMesh, nValue / 10);
			nValue -= nValue / 10 * 10;
			this.SetDigit(hScoreCounter[5].hMesh, nValue);
			break;
		case 7:
			this.SetDigit(hScoreCounter[0].hMesh, nValue / 1000000);
			nValue -= nValue / 1000000 * 1000000;
			this.SetDigit(hScoreCounter[1].hMesh, nValue / 100000);
			nValue -= nValue / 100000 * 100000;
			this.SetDigit(hScoreCounter[2].hMesh, nValue / 10000);
			nValue -= nValue / 10000 * 10000;
			this.SetDigit(hScoreCounter[3].hMesh, nValue / 1000);
			nValue -= nValue / 1000 * 1000;
			this.SetDigit(hScoreCounter[4].hMesh, nValue / 100);
			nValue -= nValue / 100 * 100;
			this.SetDigit(hScoreCounter[5].hMesh, nValue / 10);
			nValue -= nValue / 10 * 10;
			this.SetDigit(hScoreCounter[6].hMesh, nValue);
			break;
		case 8:
			this.SetDigit(hScoreCounter[0].hMesh, nValue / 10000000);
			nValue -= nValue / 10000000 * 10000000;
			this.SetDigit(hScoreCounter[1].hMesh, nValue / 1000000);
			nValue -= nValue / 1000000 * 1000000;
			this.SetDigit(hScoreCounter[2].hMesh, nValue / 100000);
			nValue -= nValue / 100000 * 100000;
			this.SetDigit(hScoreCounter[3].hMesh, nValue / 10000);
			nValue -= nValue / 10000 * 10000;
			this.SetDigit(hScoreCounter[4].hMesh, nValue / 1000);
			nValue -= nValue / 1000 * 1000;
			this.SetDigit(hScoreCounter[5].hMesh, nValue / 100);
			nValue -= nValue / 100 * 100;
			this.SetDigit(hScoreCounter[6].hMesh, nValue / 10);
			nValue -= nValue / 10 * 10;
			this.SetDigit(hScoreCounter[7].hMesh, nValue);
			break;
		}
		return num;
	}

	// Token: 0x060016E3 RID: 5859 RVA: 0x000D2734 File Offset: 0x000D0934
	private void SetSplitCounter(int nValue)
	{
		this.m_hSplitCounter[0].hRenderer.enabled = nValue > 999;
		this.m_hSplitCounter[1].hRenderer.enabled = nValue > 99;
		this.m_hSplitCounter[2].hRenderer.enabled = nValue > 9;
		this.SetDigit(this.m_hSplitCounter[0].hMesh, nValue / 1000);
		nValue -= nValue / 1000 * 1000;
		this.SetDigit(this.m_hSplitCounter[1].hMesh, nValue / 100);
		nValue -= nValue / 100 * 100;
		this.SetDigit(this.m_hSplitCounter[2].hMesh, nValue / 10);
		nValue -= nValue / 10 * 10;
		this.SetDigit(this.m_hSplitCounter[3].hMesh, nValue);
	}

	// Token: 0x060016E4 RID: 5860 RVA: 0x000D280C File Offset: 0x000D0A0C
	private void SetDigit(Mesh hMesh, int n0to9)
	{
		SplitUtils.GameObjectHandler.SetPolygonUV(hMesh, 0.1f, 0.25f, (float)n0to9 * 0.1f, 0.75f);
	}

	// Token: 0x060016E5 RID: 5861 RVA: 0x000D282C File Offset: 0x000D0A2C
	private bool IsFirstDigitOne(int nValue)
	{
		bool flag = false;
		int num = ((nValue > 9) ? ((int)Mathf.Floor(Mathf.Log10((float)nValue) + 1f)) : 1);
		if (nValue > 9999999)
		{
			num = 8;
		}
		else if (nValue > 999999)
		{
			num = 7;
		}
		switch (num)
		{
		case 1:
			flag = nValue == 1;
			break;
		case 2:
			flag = nValue / 10 == 1;
			break;
		case 3:
			flag = nValue / 100 == 1;
			break;
		case 4:
			flag = nValue / 1000 == 1;
			break;
		case 5:
			flag = nValue / 10000 == 1;
			break;
		case 6:
			flag = nValue / 100000 == 1;
			break;
		case 7:
			flag = nValue / 1000000 == 1;
			break;
		case 8:
			flag = nValue / 10000000 == 1;
			break;
		}
		return flag;
	}

	// Token: 0x060016E6 RID: 5862 RVA: 0x000D28F4 File Offset: 0x000D0AF4
	private int AddNewBlock(int nColumnIndex, float fFallHeight, int nGameMaterialID, int nDivideHorz, int nDivideVert)
	{
		float num = (float)this.GetDivideBlockCount(nDivideHorz) * this.GameScript.gameConfig.BLOCK_COLUMN_WIDTH;
		float num2 = (float)this.GetDivideBlockCount(nDivideVert) * this.GameScript.gameConfig.BLOCK_ROW_HEIGHT;
		float num3 = (float)this.GameScript.gameConfig.BOARDWIDTH * -0.5f + (float)nColumnIndex * this.GameScript.gameConfig.BLOCK_COLUMN_WIDTH + num / 2f;
		float num4 = this.GameScript.gameConfig.GROUNDLEVEL + (float)this.GameScript.gameConfig.BOARDHEIGHT + num2 / 2f;
		int num5 = this.AddBlock(num3, num4, num, num2, nGameMaterialID, nDivideHorz, nDivideVert);
		this.m_hBlockList[num5].bFalling = true;
		this.m_hBlockList[num5].fFallDist = fFallHeight;
		this.QueueGameAudio(this.GameScript.gameConfig.BlocksFallSound);
		return num5;
	}

	// Token: 0x060016E7 RID: 5863 RVA: 0x000D29E8 File Offset: 0x000D0BE8
	private int AddBlock(float fX, float fY, float fWidth, float fHeight, int nGameMaterialID, int nDivideHorz, int nDivideVert)
	{
		int num = -1;
		bool flag = true;
		if (this.m_hBlockList == null)
		{
			num = 0;
			this.m_nBlockCount = 1;
			this.m_hBlockList = new SplitLogic.BLOCKDESC[1];
			this.m_hSortedLookupTable = new int[1];
		}
		else
		{
			for (int i = 0; i < this.m_nBlockCount; i++)
			{
				if (!this.m_hBlockList[i].hBlockParent.hGameObject.activeSelf)
				{
					flag = false;
					num = i;
					this.m_hBlockList[num].hSameSizeNeighbours.Clear();
					this.m_hBlockList[num].hSelectionNeighbours.Clear();
					this.m_hBlockList[num].hBlockParent.hGameObject.SetActive(true);
					this.m_hBlockList[num].hBlockBackground.hRenderer.sharedMaterial = this.m_hGameMaterialInstances[6];
					break;
				}
			}
		}
		if (num == -1)
		{
			num = this.m_nBlockCount;
			int num2 = this.m_nBlockCount + 1;
			this.m_nBlockCount = num2;
			Array.Resize<SplitLogic.BLOCKDESC>(ref this.m_hBlockList, num2);
			Array.Resize<int>(ref this.m_hSortedLookupTable, this.m_nBlockCount);
			this.m_hSortedLookupTable[num] = num;
		}
		if (flag)
		{
			this.m_hBlockList[num] = default(SplitLogic.BLOCKDESC);
			this.m_hBlockList[num].hBlockParent = SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(this.GameScript.gameConfig.blockTemplate);
			this.m_hBlockList[num].hBlockParent.hGameObject.name = num.ToString();
			this.m_hBlockList[num].hBlockParent.hTransform.parent = this.m_hBoard.hTransform;
			this.m_hBlockList[num].hBlockInst = SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.m_hBlockList[num].hBlockParent.hGameObject, "sprite");
			SplitUtils.GameObjectHandler.CloneMesh(this.m_hBlockList[num].hBlockInst);
			SplitUtils.GameObjectHandler.OptimizeMeshForFrequentUpdate(this.m_hBlockList[num].hBlockInst.hMesh);
			this.m_hBlockList[num].hBlockBackground = SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.m_hBlockList[num].hBlockParent.hGameObject, "bg");
			this.m_hBlockList[num].hWorldRect = default(Rect);
			this.m_hBlockList[num].hAdjacentRectH = default(Rect);
			this.m_hBlockList[num].hAdjacentRectV = default(Rect);
			this.m_hBlockList[num].hSameSizeNeighbours = default(SplitLogic.BLOCKNEIGHBOURS);
			this.m_hBlockList[num].hSelectionNeighbours = default(SplitLogic.BLOCKNEIGHBOURS);
			this.m_hBlockList[num].hBoxCollider = this.m_hBlockList[num].hBlockParent.hGameObject.GetComponent<BoxCollider>();
			this.m_hBlockList[num].hBlockDigitParent = SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.m_hBlockList[num].hBlockParent.hGameObject, "digits");
			this.m_hBlockList[num].hBlockDigitArray = new SplitUtils.SGGameObject[3];
			for (int j = 0; j < 3; j++)
			{
				this.m_hBlockList[num].hBlockDigitArray[j] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.m_hBlockList[num].hBlockDigitParent.hGameObject, j.ToString());
				this.m_hBlockList[num].hBlockDigitArray[j].hRenderer.sharedMaterial = this.m_hGameMaterialInstances[11];
				SplitUtils.GameObjectHandler.CloneMesh(this.m_hBlockList[num].hBlockDigitArray[j]);
				SplitUtils.GameObjectHandler.OptimizeMeshForFrequentUpdate(this.m_hBlockList[num].hBlockDigitArray[j].hMesh);
			}
			this.m_hBlockList[num].hBlockLineArray = new SplitUtils.SGGameObject[4];
			for (int k = 0; k < 4; k++)
			{
				this.m_hBlockList[num].hBlockLineArray[k] = SplitUtils.GameObjectHandler.CreateSGGameObjectViaFindChildInGameObject(this.m_hBlockList[num].hBlockParent.hGameObject, string.Format("line{0}", k));
				this.m_hBlockList[num].hBlockLineArray[k].hRenderer.sharedMaterial = this.m_hGameMaterialInstances[7];
			}
			this.m_hBlockList[num].hBlockLineArray[0].hTransitionData.vScale.x = this.GameScript.gameConfig.BLOCK_LINE_WIDTH;
			this.m_hBlockList[num].hBlockLineArray[1].hTransitionData.vScale.x = this.GameScript.gameConfig.BLOCK_LINE_WIDTH;
			this.m_hBlockList[num].hBlockLineArray[2].hTransitionData.vScale.y = this.GameScript.gameConfig.BLOCK_LINE_WIDTH;
			this.m_hBlockList[num].hBlockLineArray[3].hTransitionData.vScale.y = this.GameScript.gameConfig.BLOCK_LINE_WIDTH;
		}
		fX = (float)((int)(fX * 2f + Mathf.Sign(fX) * 0.25f)) * 0.5f;
		fY = (float)((int)(fY * 2f + Mathf.Sign(fY) * 0.25f)) * 0.5f;
		fWidth = (float)((int)(fWidth * 2f + 0.25f)) * 0.5f;
		fHeight = (float)((int)(fHeight * 2f + 0.25f)) * 0.5f;
		this.m_hBlockList[num].hBoxCollider.size = new Vector3(fWidth, fHeight, 1f);
		this.m_hBlockList[num].hBlockParent.hTransform.localPosition = new Vector3(fX, fY, 0f);
		for (int l = 0; l < 3; l++)
		{
			this.m_hBlockList[num].hBlockDigitArray[l].hRenderer.enabled = false;
		}
		this.m_hBlockList[num].fX = fX;
		this.m_hBlockList[num].fY = fY;
		this.m_hBlockList[num].fWidth = fWidth;
		this.m_hBlockList[num].fHeight = fHeight;
		this.m_hBlockList[num].UpdateBlockRects();
		this.m_hBlockList[num].fVelocity = 0f;
		this.m_hBlockList[num].fFallDist = 0f;
		this.m_hBlockList[num].fPulseTime = 0.5f;
		this.m_hBlockList[num].bInPlay = true;
		this.m_hBlockList[num].bFalling = false;
		this.m_hBlockList[num].nInitialCountDown = -1;
		this.m_hBlockList[num].nCurrentCountDown = -1;
		this.m_hBlockList[num].nDivideHorz = nDivideHorz;
		this.m_hBlockList[num].nDivideVert = nDivideVert;
		this.m_hBlockList[num].nCurrentGameMaterialID = -1;
		this.m_hBlockList[num].hSameSizeNeighbours.Clear();
		this.m_hBlockList[num].hSelectionNeighbours.Clear();
		this.m_hBlockList[num].bActiveCollider = true;
		this.m_hBlockList[num].hBoxCollider.enabled = false;
		this.m_hBlockList[num].hBlockInst.hRenderer.enabled = true;
		this.m_hBlockList[num].hBlockBackground.hRenderer.enabled = true;
		this.SetBlockMaterial(num, nGameMaterialID);
		this.m_hBlockList[num].hBlockLineArray[0].hTransitionData.vScale.y = fHeight;
		this.m_hBlockList[num].hBlockLineArray[0].hTransitionData.vPosition.x = fWidth / 2f - 0.5f;
		this.m_hBlockList[num].hBlockLineArray[1].hTransitionData.vScale.y = fHeight;
		this.m_hBlockList[num].hBlockLineArray[1].hTransitionData.vPosition.x = -(fWidth / 2f) + 0.5f;
		this.m_hBlockList[num].hBlockLineArray[2].hTransitionData.vScale.x = fWidth;
		this.m_hBlockList[num].hBlockLineArray[2].hTransitionData.vPosition.y = fHeight / 2f - 0.5f;
		this.m_hBlockList[num].hBlockLineArray[3].hTransitionData.vScale.x = fWidth;
		this.m_hBlockList[num].hBlockLineArray[3].hTransitionData.vPosition.y = -(fHeight / 2f) + 0.5f;
		for (int m = 0; m < 4; m++)
		{
			this.m_hBlockList[num].hBlockLineArray[m].hRenderer.enabled = true;
			this.m_hBlockList[num].hBlockLineArray[m].hRenderer.sharedMaterial = this.m_hGameMaterialInstances[7];
			this.m_hBlockList[num].hBlockLineArray[m].hTransform.localScale = this.m_hBlockList[num].hBlockLineArray[m].hTransitionData.vScale;
			this.m_hBlockList[num].hBlockLineArray[m].hTransform.localPosition = this.m_hBlockList[num].hBlockLineArray[m].hTransitionData.vPosition;
		}
		this.m_hBlockList[num].hBlockBackground.hTransform.localScale = new Vector3(fWidth, fHeight, 1f);
		this.m_hBlockList[num].hBlockInst.hTransform.localScale = new Vector3(fWidth - 4f, fHeight - 4f, 1f);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hBlockList[num].hBlockInst.hMesh, (fWidth - 4f) / 16f, (fHeight - 4f) / 16f, 0f, 0f);
		return num;
	}

	// Token: 0x060016E8 RID: 5864 RVA: 0x000D3464 File Offset: 0x000D1664
	private void OnSelectBlock(int nID)
	{
		this.m_hBlockList[nID].fPulseTime = 0f;
		for (int i = 0; i < 4; i++)
		{
			this.m_hBlockList[nID].hBlockLineArray[i].hRenderer.sharedMaterial = this.m_hGameMaterialInstances[8];
		}
	}

	// Token: 0x060016E9 RID: 5865 RVA: 0x000D34B8 File Offset: 0x000D16B8
	private void OnDeselectBlock(int nID)
	{
		this.m_hBlockList[nID].fPulseTime = 0f;
		for (int i = 0; i < 4; i++)
		{
			this.m_hBlockList[nID].hBlockLineArray[i].hRenderer.sharedMaterial = this.m_hGameMaterialInstances[7];
		}
	}

	// Token: 0x060016EA RID: 5866 RVA: 0x000D350C File Offset: 0x000D170C
	private void SplitBlock(int nID, bool bHorizontal)
	{
		if (bHorizontal)
		{
			SplitLogic.BLOCKDESC[] hBlockList = this.m_hBlockList;
			hBlockList[nID].nDivideVert = hBlockList[nID].nDivideVert + 1;
			int num = this.AddBlock(this.m_hBlockList[nID].fX, this.m_hBlockList[nID].fY + this.m_hBlockList[nID].fHeight / 4f, this.m_hBlockList[nID].fWidth, this.m_hBlockList[nID].fHeight / 2f, 6, this.m_hBlockList[nID].nDivideHorz, this.m_hBlockList[nID].nDivideVert);
			this.m_hBlockList[num].fPulseTime = 0f;
			SplitLogic.BLOCKDESC[] hBlockList2 = this.m_hBlockList;
			hBlockList2[nID].fY = hBlockList2[nID].fY - this.m_hBlockList[nID].fHeight / 4f;
			SplitLogic.BLOCKDESC[] hBlockList3 = this.m_hBlockList;
			hBlockList3[nID].fHeight = hBlockList3[nID].fHeight / 2f;
			this.m_nLastSplitBlockID = num;
		}
		else
		{
			SplitLogic.BLOCKDESC[] hBlockList4 = this.m_hBlockList;
			hBlockList4[nID].nDivideHorz = hBlockList4[nID].nDivideHorz + 1;
			int num2 = this.AddBlock(this.m_hBlockList[nID].fX + this.m_hBlockList[nID].fWidth / 4f, this.m_hBlockList[nID].fY, this.m_hBlockList[nID].fWidth / 2f, this.m_hBlockList[nID].fHeight, 6, this.m_hBlockList[nID].nDivideHorz, this.m_hBlockList[nID].nDivideVert);
			this.m_hBlockList[num2].fPulseTime = 0f;
			SplitLogic.BLOCKDESC[] hBlockList5 = this.m_hBlockList;
			hBlockList5[nID].fX = hBlockList5[nID].fX - this.m_hBlockList[nID].fWidth / 4f;
			SplitLogic.BLOCKDESC[] hBlockList6 = this.m_hBlockList;
			hBlockList6[nID].fWidth = hBlockList6[nID].fWidth / 2f;
			this.m_nLastSplitBlockID = nID;
		}
		this.m_hBlockList[nID].fX = (float)((int)(this.m_hBlockList[nID].fX * 2f + Mathf.Sign(this.m_hBlockList[nID].fX) * 0.25f)) * 0.5f;
		this.m_hBlockList[nID].fY = (float)((int)(this.m_hBlockList[nID].fY * 2f + Mathf.Sign(this.m_hBlockList[nID].fY) * 0.25f)) * 0.5f;
		this.m_hBlockList[nID].fWidth = (float)((int)(this.m_hBlockList[nID].fWidth * 2f + 0.25f)) * 0.5f;
		this.m_hBlockList[nID].fHeight = (float)((int)(this.m_hBlockList[nID].fHeight * 2f + 0.25f)) * 0.5f;
		this.m_hBlockList[nID].UpdateBlockRects();
		this.m_hBlockList[nID].fPulseTime = 0f;
		this.m_hBlockList[nID].hBoxCollider.size = new Vector3(this.m_hBlockList[nID].fWidth, this.m_hBlockList[nID].fHeight, 1f);
		this.m_hBlockList[nID].hBlockParent.hTransform.localPosition = new Vector3(this.m_hBlockList[nID].fX, this.m_hBlockList[nID].fY, 0f);
		this.m_hBlockList[nID].hBlockLineArray[0].hTransitionData.vScale.y = this.m_hBlockList[nID].fHeight;
		this.m_hBlockList[nID].hBlockLineArray[0].hTransitionData.vPosition.x = this.m_hBlockList[nID].fWidth / 2f - 0.5f;
		this.m_hBlockList[nID].hBlockLineArray[1].hTransitionData.vScale.y = this.m_hBlockList[nID].fHeight;
		this.m_hBlockList[nID].hBlockLineArray[1].hTransitionData.vPosition.x = -(this.m_hBlockList[nID].fWidth / 2f) + 0.5f;
		this.m_hBlockList[nID].hBlockLineArray[2].hTransitionData.vScale.x = this.m_hBlockList[nID].fWidth;
		this.m_hBlockList[nID].hBlockLineArray[2].hTransitionData.vPosition.y = this.m_hBlockList[nID].fHeight / 2f - 0.5f;
		this.m_hBlockList[nID].hBlockLineArray[3].hTransitionData.vScale.x = this.m_hBlockList[nID].fWidth;
		this.m_hBlockList[nID].hBlockLineArray[3].hTransitionData.vPosition.y = -(this.m_hBlockList[nID].fHeight / 2f) + 0.5f;
		for (int i = 0; i < 4; i++)
		{
			this.m_hBlockList[nID].hBlockLineArray[i].hRenderer.enabled = true;
			this.m_hBlockList[nID].hBlockLineArray[i].hTransform.localScale = this.m_hBlockList[nID].hBlockLineArray[i].hTransitionData.vScale;
			this.m_hBlockList[nID].hBlockLineArray[i].hTransform.localPosition = this.m_hBlockList[nID].hBlockLineArray[i].hTransitionData.vPosition;
		}
		this.m_hBlockList[nID].hBlockBackground.hTransform.localScale = new Vector3(this.m_hBlockList[nID].fWidth, this.m_hBlockList[nID].fHeight, 1f);
		this.m_hBlockList[nID].hBlockInst.hTransform.localScale = new Vector3(this.m_hBlockList[nID].fWidth - 4f, this.m_hBlockList[nID].fHeight - 4f, 1f);
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hBlockList[nID].hBlockInst.hMesh, (this.m_hBlockList[nID].fWidth - 4f) / 16f, (this.m_hBlockList[nID].fHeight - 4f) / 16f, 0f, 0f);
	}

	// Token: 0x060016EB RID: 5867 RVA: 0x000D3C4C File Offset: 0x000D1E4C
	private void ActivateColliders()
	{
		for (int i = 0; i < this.m_nBlockCount; i++)
		{
			if (this.m_hBlockList[i].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[i].bActiveCollider)
			{
				this.m_hBlockList[i].hBoxCollider.enabled = true;
			}
		}
	}

	// Token: 0x060016EC RID: 5868 RVA: 0x000D3CB4 File Offset: 0x000D1EB4
	private void DeactivateColliders()
	{
		for (int i = 0; i < this.m_nBlockCount; i++)
		{
			this.m_hBlockList[i].hBoxCollider.enabled = false;
		}
	}

	// Token: 0x060016ED RID: 5869 RVA: 0x000D3CEC File Offset: 0x000D1EEC
	private void IdentifySameSizeNeighbours()
	{
		for (int i = 0; i < this.m_nBlockCount; i++)
		{
			this.m_hBlockList[i].hSameSizeNeighbours.nU = this.GetSameSizeNeighbourID(i, SplitLogic.DIRECTION.UP);
			this.m_hBlockList[i].hSameSizeNeighbours.nD = this.GetSameSizeNeighbourID(i, SplitLogic.DIRECTION.DOWN);
			this.m_hBlockList[i].hSameSizeNeighbours.nL = this.GetSameSizeNeighbourID(i, SplitLogic.DIRECTION.LEFT);
			this.m_hBlockList[i].hSameSizeNeighbours.nR = this.GetSameSizeNeighbourID(i, SplitLogic.DIRECTION.RIGHT);
		}
	}

	// Token: 0x060016EE RID: 5870 RVA: 0x000D3D88 File Offset: 0x000D1F88
	private void IdentifySelectionNeighbours()
	{
		for (int i = 0; i < this.m_nBlockCount; i++)
		{
			this.m_hBlockList[i].hSelectionNeighbours.nU = this.RaycastBlockForSelectionNeighbours(i, SplitLogic.DIRECTION.UP);
			this.m_hBlockList[i].hSelectionNeighbours.nD = this.RaycastBlockForSelectionNeighbours(i, SplitLogic.DIRECTION.DOWN);
			this.m_hBlockList[i].hSelectionNeighbours.nL = this.RaycastBlockForSelectionNeighbours(i, SplitLogic.DIRECTION.LEFT);
			this.m_hBlockList[i].hSelectionNeighbours.nR = this.RaycastBlockForSelectionNeighbours(i, SplitLogic.DIRECTION.RIGHT);
		}
	}

	// Token: 0x060016EF RID: 5871 RVA: 0x000D3E24 File Offset: 0x000D2024
	private void IdentifyCrosses(bool bPlaySounds = true)
	{
		if (!SplitLogic.GameRuleSet.IdentifyCrosses())
		{
			return;
		}
		for (int i = 0; i < this.m_nBlockCount; i++)
		{
			if (this.m_hBlockList[i].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[i].bInPlay)
			{
				bool flag = false;
				if (this.IsBlockInPlay(this.m_hBlockList[i].hSameSizeNeighbours.nU))
				{
					if (this.IsBlockInPlay(this.m_hBlockList[this.m_hBlockList[i].hSameSizeNeighbours.nU].hSameSizeNeighbours.nR) && this.IsBlockInPlay(this.m_hBlockList[this.m_hBlockList[this.m_hBlockList[i].hSameSizeNeighbours.nU].hSameSizeNeighbours.nR].hSameSizeNeighbours.nD))
					{
						flag = true;
						this.SetBlockAsCross(i);
						this.SetBlockAsCross(this.m_hBlockList[i].hSameSizeNeighbours.nU);
						this.SetBlockAsCross(this.m_hBlockList[this.m_hBlockList[i].hSameSizeNeighbours.nU].hSameSizeNeighbours.nR);
						this.SetBlockAsCross(this.m_hBlockList[this.m_hBlockList[this.m_hBlockList[i].hSameSizeNeighbours.nU].hSameSizeNeighbours.nR].hSameSizeNeighbours.nD);
					}
					if (!flag && this.IsBlockInPlay(this.m_hBlockList[this.m_hBlockList[i].hSameSizeNeighbours.nU].hSameSizeNeighbours.nL) && this.IsBlockInPlay(this.m_hBlockList[this.m_hBlockList[this.m_hBlockList[i].hSameSizeNeighbours.nU].hSameSizeNeighbours.nL].hSameSizeNeighbours.nD))
					{
						flag = true;
						this.SetBlockAsCross(i);
						this.SetBlockAsCross(this.m_hBlockList[i].hSameSizeNeighbours.nU);
						this.SetBlockAsCross(this.m_hBlockList[this.m_hBlockList[i].hSameSizeNeighbours.nU].hSameSizeNeighbours.nL);
						this.SetBlockAsCross(this.m_hBlockList[this.m_hBlockList[this.m_hBlockList[i].hSameSizeNeighbours.nU].hSameSizeNeighbours.nL].hSameSizeNeighbours.nD);
					}
				}
				if (!flag && this.IsBlockInPlay(this.m_hBlockList[i].hSameSizeNeighbours.nD))
				{
					if (this.IsBlockInPlay(this.m_hBlockList[this.m_hBlockList[i].hSameSizeNeighbours.nD].hSameSizeNeighbours.nR) && this.IsBlockInPlay(this.m_hBlockList[this.m_hBlockList[this.m_hBlockList[i].hSameSizeNeighbours.nD].hSameSizeNeighbours.nR].hSameSizeNeighbours.nU))
					{
						flag = true;
						this.SetBlockAsCross(i);
						this.SetBlockAsCross(this.m_hBlockList[i].hSameSizeNeighbours.nD);
						this.SetBlockAsCross(this.m_hBlockList[this.m_hBlockList[i].hSameSizeNeighbours.nD].hSameSizeNeighbours.nR);
						this.SetBlockAsCross(this.m_hBlockList[this.m_hBlockList[this.m_hBlockList[i].hSameSizeNeighbours.nD].hSameSizeNeighbours.nR].hSameSizeNeighbours.nU);
					}
					if (!flag && this.IsBlockInPlay(this.m_hBlockList[this.m_hBlockList[i].hSameSizeNeighbours.nD].hSameSizeNeighbours.nL) && this.IsBlockInPlay(this.m_hBlockList[this.m_hBlockList[this.m_hBlockList[i].hSameSizeNeighbours.nD].hSameSizeNeighbours.nL].hSameSizeNeighbours.nU))
					{
						flag = true;
						this.SetBlockAsCross(i);
						this.SetBlockAsCross(this.m_hBlockList[i].hSameSizeNeighbours.nD);
						this.SetBlockAsCross(this.m_hBlockList[this.m_hBlockList[i].hSameSizeNeighbours.nD].hSameSizeNeighbours.nL);
						this.SetBlockAsCross(this.m_hBlockList[this.m_hBlockList[this.m_hBlockList[i].hSameSizeNeighbours.nD].hSameSizeNeighbours.nL].hSameSizeNeighbours.nU);
					}
				}
				if (flag)
				{
					if (this.GameScript.gameConfig.ExplodeEnabled && this.GameScript.gameConfig.ExplodeIncreaseRuleSet == SplitConfig.ExplodeIncreaseRules.NumberBlockCreate)
					{
						this.m_nNumberBlocksSinceExplodeIncrease++;
						if (this.m_nNumberBlocksSinceExplodeIncrease >= this.GameScript.gameConfig.NumberBlocksToIncreaseExplode)
						{
							this.m_nNumberBlocksSinceExplodeIncrease = 0;
							if (this.m_nCurrentExplodeCount < this.GameScript.gameConfig.MaxExplodeCount)
							{
								this.m_hExplodeCounter[this.m_nCurrentExplodeCount].fAnimTime = 0f;
								this.m_hExplodeCounter[this.m_nCurrentExplodeCount].nSpriteAnim = SplitLogic.ExlopdeUI.SpriteAnim.Added;
								this.m_nCurrentExplodeCount++;
								bPlaySounds = false;
								this.QueueGameAudio(this.GameScript.gameConfig.IncreaseExplodeSound);
							}
						}
					}
					if (bPlaySounds)
					{
						this.QueueGameAudio(this.GameScript.gameConfig.NewPointBlocksSound);
					}
				}
			}
		}
	}

	// Token: 0x060016F0 RID: 5872 RVA: 0x000D4430 File Offset: 0x000D2630
	private bool IsBlockInPlay(int nID)
	{
		return nID != -1 && (this.m_hBlockList[nID].bInPlay || (!this.m_hBlockList[nID].bInPlay && this.m_hBlockList[nID].nCurrentCountDown > 0 && this.m_hBlockList[nID].nCurrentCountDown == this.m_hBlockList[nID].nInitialCountDown));
	}

	// Token: 0x060016F1 RID: 5873 RVA: 0x000D44A8 File Offset: 0x000D26A8
	private int GetDivideBlockCount(int nDivide)
	{
		int num = 0;
		switch (nDivide)
		{
		case 0:
			num = 16;
			break;
		case 1:
			num = 8;
			break;
		case 2:
			num = 4;
			break;
		case 3:
			num = 2;
			break;
		case 4:
			num = 1;
			break;
		}
		return num;
	}

	// Token: 0x060016F2 RID: 5874 RVA: 0x000D44E8 File Offset: 0x000D26E8
	private int GetValidBlockSize(int nValue)
	{
		for (int i = 0; i <= 3; i++)
		{
			if (nValue >= this.GetDivideBlockCount(i))
			{
				return this.GetDivideBlockCount(i);
			}
		}
		return 0;
	}

	// Token: 0x060016F3 RID: 5875 RVA: 0x000D4514 File Offset: 0x000D2714
	private int GetDivideCountFromBlockSize(int nBlockSize)
	{
		int num = -1;
		switch (nBlockSize)
		{
		case 1:
			num = 4;
			break;
		case 2:
			num = 3;
			break;
		case 3:
			break;
		case 4:
			num = 2;
			break;
		default:
			if (nBlockSize != 8)
			{
				if (nBlockSize == 16)
				{
					num = 0;
				}
			}
			else
			{
				num = 1;
			}
			break;
		}
		return num;
	}

	// Token: 0x060016F4 RID: 5876 RVA: 0x000D455C File Offset: 0x000D275C
	private void SetBlockAsCross(int nID)
	{
		if (this.m_hBlockList[nID].bInPlay)
		{
			this.GameSession.ReportGameEvent(1);
		}
		int splitCount = this.GameSession.GetSplitCount();
		this.m_hBlockList[nID].bInPlay = false;
		this.m_hBlockList[nID].fPulseTime = 0f;
		this.m_hBlockList[nID].nInitialCountDown = (this.m_hBlockList[nID].nCurrentCountDown = splitCount);
		this.SetBlockMaterial(nID, 0);
		this.SetBlockCounter(nID, this.m_hBlockList[nID].nCurrentCountDown);
	}

	// Token: 0x060016F5 RID: 5877 RVA: 0x000D4604 File Offset: 0x000D2804
	private int RaycastBlockForSelectionNeighbours(int nID, SplitLogic.DIRECTION nDir)
	{
		float block_COLUMN_WIDTH = this.GameScript.gameConfig.BLOCK_COLUMN_WIDTH;
		float block_ROW_HEIGHT = this.GameScript.gameConfig.BLOCK_ROW_HEIGHT;
		float fX = this.m_hBlockList[nID].fX;
		float fY = this.m_hBlockList[nID].fY;
		float num = this.m_hBlockList[nID].fWidth * 0.5f;
		float num2 = this.m_hBlockList[nID].fHeight * 0.5f;
		RaycastHit raycastHit = default(RaycastHit);
		Vector3 position = this.GameScript.boardParent.transform.position;
		this.m_hHitBlockIDCache.Clear();
		switch (nDir)
		{
		case SplitLogic.DIRECTION.UP:
		{
			int num3 = (int)((this.m_hBlockList[nID].fWidth + 1f) / block_COLUMN_WIDTH);
			Vector3 vector = new Vector3(fX - num + block_COLUMN_WIDTH * 0.5f, fY + num2 - this.GameScript.gameConfig.BLOCK_LINE_WIDTH, 0f);
			for (int i = 0; i < num3; i++)
			{
				if (Physics.Raycast(position + vector, Vector3.up, out raycastHit, (float)this.GameScript.gameConfig.BOARDHEIGHT, this.m_nLayerMask))
				{
					this.m_hHitBlockIDCache.AddUnique(Convert.ToInt32(raycastHit.collider.gameObject.name));
				}
				vector.x += block_COLUMN_WIDTH;
			}
			break;
		}
		case SplitLogic.DIRECTION.DOWN:
		{
			int num4 = (int)((this.m_hBlockList[nID].fWidth + 1f) / block_COLUMN_WIDTH);
			Vector3 vector2 = new Vector3(fX + num - block_COLUMN_WIDTH * 0.5f, fY - num2 + this.GameScript.gameConfig.BLOCK_LINE_WIDTH, 0f);
			for (int j = 0; j < num4; j++)
			{
				if (Physics.Raycast(position + vector2, Vector3.down, out raycastHit, (float)this.GameScript.gameConfig.BOARDHEIGHT, this.m_nLayerMask))
				{
					this.m_hHitBlockIDCache.AddUnique(Convert.ToInt32(raycastHit.collider.gameObject.name));
				}
				vector2.x -= block_COLUMN_WIDTH;
			}
			break;
		}
		case SplitLogic.DIRECTION.LEFT:
		{
			int num5 = (int)((this.m_hBlockList[nID].fHeight + 1f) / block_ROW_HEIGHT);
			Vector3 vector3 = new Vector3(fX - num + this.GameScript.gameConfig.BLOCK_LINE_WIDTH, fY + num2 - block_ROW_HEIGHT * 0.5f, 0f);
			for (int k = 0; k < num5; k++)
			{
				if (Physics.Raycast(position + vector3, Vector3.left, out raycastHit, (float)this.GameScript.gameConfig.BOARDWIDTH, this.m_nLayerMask))
				{
					this.m_hHitBlockIDCache.AddUnique(Convert.ToInt32(raycastHit.collider.gameObject.name));
				}
				vector3.y -= block_ROW_HEIGHT;
			}
			break;
		}
		case SplitLogic.DIRECTION.RIGHT:
		{
			int num6 = (int)((this.m_hBlockList[nID].fHeight + 1f) / block_ROW_HEIGHT);
			Vector3 vector4 = new Vector3(fX + num - this.GameScript.gameConfig.BLOCK_LINE_WIDTH, fY + num2 - block_ROW_HEIGHT * 0.5f, 0f);
			for (int l = 0; l < num6; l++)
			{
				if (Physics.Raycast(position + vector4, Vector3.right, out raycastHit, (float)this.GameScript.gameConfig.BOARDWIDTH, this.m_nLayerMask))
				{
					this.m_hHitBlockIDCache.AddUnique(Convert.ToInt32(raycastHit.collider.gameObject.name));
				}
				vector4.y -= block_ROW_HEIGHT;
			}
			break;
		}
		}
		int num7 = -1;
		float num8 = float.MaxValue;
		Vector2 zero = Vector2.zero;
		Vector2 vector5 = new Vector2(this.m_hBlockList[nID].fX, this.m_hBlockList[nID].fY);
		for (int m = 0; m < this.m_hHitBlockIDCache.Count; m++)
		{
			zero.x = this.m_hBlockList[this.m_hHitBlockIDCache[m]].fX;
			zero.y = this.m_hBlockList[this.m_hHitBlockIDCache[m]].fY;
			float magnitude = (vector5 - zero).magnitude;
			if (magnitude < num8)
			{
				num7 = this.m_hHitBlockIDCache[m];
				num8 = magnitude;
			}
		}
		return num7;
	}

	// Token: 0x060016F6 RID: 5878 RVA: 0x000D4A84 File Offset: 0x000D2C84
	private int RaycastBlockForSameSizeNeighbours(int nID, SplitLogic.DIRECTION nDir, SplitLogic.DIRECTION nAlign)
	{
		int num = -1;
		float num2 = this.m_hBlockList[nID].fX;
		float num3 = this.m_hBlockList[nID].fY;
		float num4 = this.m_hBlockList[nID].fWidth * 0.5f;
		float num5 = this.m_hBlockList[nID].fHeight * 0.5f;
		RaycastHit raycastHit = default(RaycastHit);
		Vector3 position = this.GameScript.boardParent.transform.position;
		switch (nDir)
		{
		case SplitLogic.DIRECTION.UP:
			if (nAlign == SplitLogic.DIRECTION.LEFT)
			{
				num2 -= num4 - this.GameScript.gameConfig.BLOCK_LINE_WIDTH;
			}
			else
			{
				num2 += num4 - this.GameScript.gameConfig.BLOCK_LINE_WIDTH;
			}
			if (Physics.Raycast(position + new Vector3(num2, num3 + num5 - this.GameScript.gameConfig.BLOCK_LINE_WIDTH, 0f), Vector3.up, out raycastHit, 3f, this.m_nLayerMask))
			{
				num = Convert.ToInt32(raycastHit.collider.gameObject.name);
			}
			break;
		case SplitLogic.DIRECTION.DOWN:
			if (nAlign == SplitLogic.DIRECTION.LEFT)
			{
				num2 -= num4 - this.GameScript.gameConfig.BLOCK_LINE_WIDTH;
			}
			else
			{
				num2 += num4 - this.GameScript.gameConfig.BLOCK_LINE_WIDTH;
			}
			if (Physics.Raycast(position + new Vector3(num2, num3 - num5 + this.GameScript.gameConfig.BLOCK_LINE_WIDTH, 0f), Vector3.down, out raycastHit, 3f, this.m_nLayerMask))
			{
				num = Convert.ToInt32(raycastHit.collider.gameObject.name);
			}
			break;
		case SplitLogic.DIRECTION.LEFT:
			if (nAlign == SplitLogic.DIRECTION.DOWN)
			{
				num3 -= num5 - this.GameScript.gameConfig.BLOCK_LINE_WIDTH;
			}
			else
			{
				num3 += num5 - this.GameScript.gameConfig.BLOCK_LINE_WIDTH;
			}
			if (Physics.Raycast(position + new Vector3(num2 - num4 + this.GameScript.gameConfig.BLOCK_LINE_WIDTH, num3, 0f), Vector3.left, out raycastHit, 3f, this.m_nLayerMask))
			{
				num = Convert.ToInt32(raycastHit.collider.gameObject.name);
			}
			break;
		case SplitLogic.DIRECTION.RIGHT:
			if (nAlign == SplitLogic.DIRECTION.DOWN)
			{
				num3 -= num5 - this.GameScript.gameConfig.BLOCK_LINE_WIDTH;
			}
			else
			{
				num3 += num5 - this.GameScript.gameConfig.BLOCK_LINE_WIDTH;
			}
			if (Physics.Raycast(position + new Vector3(num2 + num4 - this.GameScript.gameConfig.BLOCK_LINE_WIDTH, num3, 0f), Vector3.right, out raycastHit, 3f, this.m_nLayerMask))
			{
				num = Convert.ToInt32(raycastHit.collider.gameObject.name);
			}
			break;
		}
		return num;
	}

	// Token: 0x060016F7 RID: 5879 RVA: 0x000D4D5C File Offset: 0x000D2F5C
	private int GetSameSizeNeighbourID(int nID, SplitLogic.DIRECTION nDir)
	{
		int num = -1;
		if (this.m_hBlockList[nID].hBlockParent.hGameObject.activeSelf)
		{
			if (nDir > SplitLogic.DIRECTION.DOWN)
			{
				if (nDir - SplitLogic.DIRECTION.LEFT <= 1)
				{
					int num2 = this.RaycastBlockForSameSizeNeighbours(nID, nDir, SplitLogic.DIRECTION.UP);
					int num3 = this.RaycastBlockForSameSizeNeighbours(nID, nDir, SplitLogic.DIRECTION.DOWN);
					if (num2 != -1 && num2 == num3 && this.m_hBlockList[num2].bInPlay && this.IsSameSizeBlock(nID, num2))
					{
						num = num2;
					}
				}
			}
			else
			{
				int num4 = this.RaycastBlockForSameSizeNeighbours(nID, nDir, SplitLogic.DIRECTION.LEFT);
				int num5 = this.RaycastBlockForSameSizeNeighbours(nID, nDir, SplitLogic.DIRECTION.RIGHT);
				if (num4 != -1 && num4 == num5 && this.m_hBlockList[num4].bInPlay && this.IsSameSizeBlock(nID, num4))
				{
					num = num4;
				}
			}
		}
		return num;
	}

	// Token: 0x060016F8 RID: 5880 RVA: 0x000D4E14 File Offset: 0x000D3014
	private bool IsSameSizeBlock(int nIDA, int nIDB)
	{
		return this.m_hBlockList[nIDA].nDivideHorz == this.m_hBlockList[nIDB].nDivideHorz && this.m_hBlockList[nIDA].nDivideVert == this.m_hBlockList[nIDB].nDivideVert;
	}

	// Token: 0x060016F9 RID: 5881 RVA: 0x000D4E70 File Offset: 0x000D3070
	private bool GetAdjacentNumberBlocks(int nBlockID, out List<int> hResult)
	{
		hResult = new List<int>();
		for (int i = 0; i < this.m_nBlockCount; i++)
		{
			if (i != nBlockID && this.m_hBlockList[i].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[i].bActiveCollider && (this.m_hBlockList[nBlockID].hAdjacentRectH.Overlaps(this.m_hBlockList[i].hWorldRect) || this.m_hBlockList[nBlockID].hAdjacentRectV.Overlaps(this.m_hBlockList[i].hWorldRect)) && !this.m_hBlockList[i].bInPlay && this.m_hBlockList[i].nCurrentCountDown > 0)
			{
				hResult.AddUnique(i);
			}
		}
		return hResult.Count > 0;
	}

	// Token: 0x060016FA RID: 5882 RVA: 0x000D4F64 File Offset: 0x000D3164
	private void SortBottomToTop()
	{
		for (int i = 0; i < this.m_nBlockCount; i++)
		{
			for (int j = 0; j < this.m_nBlockCount - 1; j++)
			{
				if (this.m_hBlockList[this.m_hSortedLookupTable[j]].fY - this.m_hBlockList[this.m_hSortedLookupTable[j]].fHeight * 0.5f > this.m_hBlockList[this.m_hSortedLookupTable[j + 1]].fY - this.m_hBlockList[this.m_hSortedLookupTable[j + 1]].fHeight * 0.5f)
				{
					int num = this.m_hSortedLookupTable[j];
					this.m_hSortedLookupTable[j] = this.m_hSortedLookupTable[j + 1];
					this.m_hSortedLookupTable[j + 1] = num;
				}
			}
		}
	}

	// Token: 0x060016FB RID: 5883 RVA: 0x000D5040 File Offset: 0x000D3240
	private bool IsBlockFalling(int nID)
	{
		float num = this.m_hBlockList[nID].fY - this.m_hBlockList[nID].fHeight * 0.5f;
		if (num - 0.5f < this.GameScript.gameConfig.GROUNDLEVEL)
		{
			this.m_hBlockList[nID].fFallDist = 0f;
			return false;
		}
		RaycastHit raycastHit = default(RaycastHit);
		Vector3 position = this.GameScript.boardParent.transform.position;
		int divideBlockCount = this.GetDivideBlockCount(this.m_hBlockList[nID].nDivideHorz);
		float num2 = this.m_hBlockList[nID].fX - (float)(divideBlockCount - 1) / 2f * this.GameScript.gameConfig.BLOCK_COLUMN_WIDTH;
		this.m_hBlockList[nID].fFallDist = num - this.GameScript.gameConfig.GROUNDLEVEL;
		for (int i = 0; i < divideBlockCount; i++)
		{
			if (Physics.Raycast(position + new Vector3(num2 + (float)i * this.GameScript.gameConfig.BLOCK_COLUMN_WIDTH, num + this.GameScript.gameConfig.BLOCK_LINE_WIDTH, 0f), Vector3.down, out raycastHit, num - this.GameScript.gameConfig.GROUNDLEVEL, this.m_nLayerMask))
			{
				int num3 = Convert.ToInt32(raycastHit.collider.gameObject.name);
				if (!this.m_hBlockList[num3].bFalling)
				{
					this.m_hBlockList[nID].fFallDist = Mathf.Min(this.m_hBlockList[nID].fFallDist, raycastHit.distance - this.GameScript.gameConfig.BLOCK_LINE_WIDTH);
					if (this.m_hBlockList[nID].fFallDist < 0.5f)
					{
						this.m_hBlockList[nID].fFallDist = 0f;
						return false;
					}
				}
				else
				{
					this.m_hBlockList[nID].fFallDist = Mathf.Min(this.m_hBlockList[nID].fFallDist, num - (this.m_hBlockList[num3].fY + this.m_hBlockList[num3].fHeight * 0.5f - this.m_hBlockList[num3].fFallDist));
				}
			}
		}
		return true;
	}

	// Token: 0x060016FC RID: 5884 RVA: 0x000D52AC File Offset: 0x000D34AC
	private int GetFirstFreeBlockColumn(int nMaxDivide, int nWidth, int nHeight, ref int[] hFreeBlockValidHeight)
	{
		int num = -1;
		for (int i = 0; i < nMaxDivide - nWidth + 1; i++)
		{
			bool flag = true;
			for (int j = 0; j < nWidth; j++)
			{
				if (hFreeBlockValidHeight[i + j] < nHeight)
				{
					flag = false;
				}
			}
			if (flag)
			{
				num = i;
				break;
			}
		}
		return num;
	}

	// Token: 0x060016FD RID: 5885 RVA: 0x000D52F0 File Offset: 0x000D34F0
	private bool CreateNewBlocks()
	{
		if (SplitLogic.GameRuleSet.GetNewBlockSize(false) == 0 || !SplitLogic.GameRuleSet.UseGravity())
		{
			return false;
		}
		RaycastHit raycastHit = default(RaycastHit);
		Vector3 position = this.GameScript.boardParent.transform.position;
		int divideBlockCount = this.GetDivideBlockCount(1);
		int[] array = new int[divideBlockCount];
		int[] array2 = new int[divideBlockCount];
		float num = -((float)(divideBlockCount - 1) / 2f * this.GameScript.gameConfig.BLOCK_COLUMN_WIDTH);
		bool flag = true;
		for (int i = 0; i < divideBlockCount; i++)
		{
			if (Physics.Raycast(position + new Vector3(num + (float)i * this.GameScript.gameConfig.BLOCK_COLUMN_WIDTH, this.GameScript.gameConfig.GROUNDLEVEL + (float)this.GameScript.gameConfig.BOARDHEIGHT + this.GameScript.gameConfig.BLOCK_LINE_WIDTH, 0f), Vector3.down, out raycastHit, (float)this.GameScript.gameConfig.BOARDHEIGHT, this.m_nLayerMask))
			{
				flag = false;
				array[i] = (int)(raycastHit.distance / this.GameScript.gameConfig.BLOCK_ROW_HEIGHT);
				array2[i] = this.GetValidBlockSize(array[i]);
			}
			else
			{
				array[i] = (array2[i] = 16);
			}
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = -1;
		int newBlockSize = SplitLogic.GameRuleSet.GetNewBlockSize(false);
		if (newBlockSize <= 4)
		{
			if (newBlockSize != 2)
			{
				if (newBlockSize == 4)
				{
					int firstFreeBlockColumn = this.GetFirstFreeBlockColumn(divideBlockCount, 4, 4, ref array2);
					int firstFreeBlockColumn2 = this.GetFirstFreeBlockColumn(divideBlockCount, 4, 8, ref array2);
					int firstFreeBlockColumn3 = this.GetFirstFreeBlockColumn(divideBlockCount, 8, 4, ref array2);
					switch (this.m_nLastCreatedBlockType)
					{
					case 0:
						if (firstFreeBlockColumn2 != -1)
						{
							num4 = firstFreeBlockColumn2;
							num2 = 4;
							num3 = 8;
						}
						else if (firstFreeBlockColumn3 != -1)
						{
							num4 = firstFreeBlockColumn3;
							num2 = 8;
							num3 = 4;
						}
						break;
					case 1:
						if (firstFreeBlockColumn3 != -1)
						{
							num4 = firstFreeBlockColumn3;
							num2 = 8;
							num3 = 4;
						}
						else if (firstFreeBlockColumn != -1)
						{
							num4 = firstFreeBlockColumn;
							num2 = 4;
							num3 = 4;
						}
						break;
					case 2:
						if (firstFreeBlockColumn != -1)
						{
							num4 = firstFreeBlockColumn;
							num2 = 4;
							num3 = 4;
						}
						else if (firstFreeBlockColumn2 != -1)
						{
							num4 = firstFreeBlockColumn2;
							num2 = 4;
							num3 = 8;
						}
						break;
					}
				}
			}
			else
			{
				int firstFreeBlockColumn4 = this.GetFirstFreeBlockColumn(divideBlockCount, 2, 2, ref array2);
				int firstFreeBlockColumn5 = this.GetFirstFreeBlockColumn(divideBlockCount, 2, 4, ref array2);
				int firstFreeBlockColumn6 = this.GetFirstFreeBlockColumn(divideBlockCount, 4, 2, ref array2);
				switch (this.m_nLastCreatedBlockType)
				{
				case 0:
					if (firstFreeBlockColumn5 != -1)
					{
						num4 = firstFreeBlockColumn5;
						num2 = 2;
						num3 = 4;
					}
					else if (firstFreeBlockColumn6 != -1)
					{
						num4 = firstFreeBlockColumn6;
						num2 = 4;
						num3 = 2;
					}
					break;
				case 1:
					if (firstFreeBlockColumn6 != -1)
					{
						num4 = firstFreeBlockColumn6;
						num2 = 4;
						num3 = 2;
					}
					else if (firstFreeBlockColumn4 != -1)
					{
						num4 = firstFreeBlockColumn4;
						num2 = 2;
						num3 = 2;
					}
					break;
				case 2:
					if (firstFreeBlockColumn4 != -1)
					{
						num4 = firstFreeBlockColumn4;
						num2 = 2;
						num3 = 2;
					}
					else if (firstFreeBlockColumn5 != -1)
					{
						num4 = firstFreeBlockColumn5;
						num2 = 2;
						num3 = 4;
					}
					break;
				}
			}
		}
		else if (newBlockSize != 8)
		{
			if (newBlockSize == 99)
			{
				for (int j = 16; j >= 2; j /= 2)
				{
					num4 = this.GetFirstFreeBlockColumn(divideBlockCount, 1, j, ref array2);
					if (num4 != -1)
					{
						break;
					}
				}
				if (num4 != -1)
				{
					num2 = 1;
					num3 = array2[num4];
					for (int k = num4 + 1; k < num4 + num2; k++)
					{
						num3 = Mathf.Min(num3, array2[k]);
					}
					bool flag2 = true;
					while (flag2)
					{
						if (num4 + num2 * 2 - 1 < divideBlockCount)
						{
							for (int l = num4 + num2; l < num4 + num2 * 2; l++)
							{
								if (array2[l] < num3)
								{
									flag2 = false;
									break;
								}
							}
							if (flag2)
							{
								num2 *= 2;
							}
						}
						else
						{
							flag2 = false;
						}
					}
				}
			}
		}
		else if (flag)
		{
			num4 = 0;
			num2 = 8;
			num3 = 16;
		}
		else
		{
			num4 = this.GetFirstFreeBlockColumn(divideBlockCount, 8, 8, ref array2);
			if (num4 != -1)
			{
				num2 = 8;
				num3 = 8;
			}
		}
		if (num4 != -1)
		{
			int num5 = 16;
			for (int m = num4; m < num4 + num2; m++)
			{
				if (array[m] < num5)
				{
					num5 = array[m];
				}
			}
			if (num2 > 1 || num5 > 2)
			{
				this.AddNewBlock(num4, (float)num5 * this.GameScript.gameConfig.BLOCK_ROW_HEIGHT, 6, this.GetDivideCountFromBlockSize(num2), this.GetDivideCountFromBlockSize(num3));
				if (num2 == num3)
				{
					this.m_nLastCreatedBlockType = 0;
				}
				else
				{
					this.m_nLastCreatedBlockType = ((num2 > num3) ? 2 : 1);
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x060016FE RID: 5886 RVA: 0x000D5768 File Offset: 0x000D3968
	private void SetSplitDirectorAnimFrame(bool bVertical, int nAnimFrame)
	{
		if (nAnimFrame == 0)
		{
			SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hSplitDirector.hMesh, 0.5f, 0.25f, bVertical ? 0.5f : 0f, 0.75f);
			return;
		}
		if (nAnimFrame - 1 > 2)
		{
			return;
		}
		SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hSplitDirector.hMesh, 0.5f, 0.25f, bVertical ? 0.5f : 0f, (float)nAnimFrame * 0.25f);
	}

	// Token: 0x060016FF RID: 5887 RVA: 0x000D57E4 File Offset: 0x000D39E4
	private void OnMainMenuSelectionChange(bool bSilent = false)
	{
		float num = (float)(this.m_nMainMenuSelectedIndex - 1) * -12f;
		this.m_hMainMenuPartArray[5].hTransitionData.vPosition.y = this.m_hMainMenuPartArray[5].vTransitionInitialPos.y + num;
		this.m_hMainMenuPartArray[5].hTransform.localPosition = this.m_hMainMenuPartArray[5].hTransitionData.vPosition;
		this.m_hMainMenuPartArray[6].hTransitionData.vPosition.y = this.m_hMainMenuPartArray[6].vTransitionInitialPos.y + num;
		this.m_hMainMenuPartArray[6].hTransform.localPosition = this.m_hMainMenuPartArray[6].hTransitionData.vPosition;
		if (!bSilent)
		{
			this.QueueGameAudio(this.GameScript.gameConfig.MenuOptionSelectSound);
		}
	}

	// Token: 0x06001700 RID: 5888 RVA: 0x000D58B8 File Offset: 0x000D3AB8
	private void OnPauseMenuSelectionChange(bool bSilent = false)
	{
		float num = (float)(this.m_nPauseMenuSelectedIndex - 1) * -12f;
		this.m_hPauseMenuPartArray[3].hTransitionData.vPosition.y = this.m_hPauseMenuPartArray[3].vTransitionInitialPos.y + num;
		this.m_hPauseMenuPartArray[3].hTransform.localPosition = this.m_hPauseMenuPartArray[3].hTransitionData.vPosition;
		this.m_hPauseMenuPartArray[4].hTransitionData.vPosition.y = this.m_hPauseMenuPartArray[4].vTransitionInitialPos.y + num;
		this.m_hPauseMenuPartArray[4].hTransform.localPosition = this.m_hPauseMenuPartArray[4].hTransitionData.vPosition;
		if (!bSilent)
		{
			this.QueueGameAudio(this.GameScript.gameConfig.MenuOptionSelectSound);
		}
	}

	// Token: 0x06001701 RID: 5889 RVA: 0x000D598C File Offset: 0x000D3B8C
	private void GotoMenuState(SplitLogic.MENUSTATE nState)
	{
		switch (nState)
		{
		case SplitLogic.MENUSTATE.NONE:
		{
			for (int i = 0; i < 7; i++)
			{
				this.m_hMainMenuPartArray[i].hRenderer.enabled = false;
			}
			for (int j = 0; j < 5; j++)
			{
				this.m_hPauseMenuPartArray[j].hRenderer.enabled = false;
			}
			break;
		}
		case SplitLogic.MENUSTATE.TITLESCREEN:
		{
			this.m_hMenuNavigator.Reset();
			for (int k = 0; k < 25; k++)
			{
				this.m_hHighScoresPartArray[k].hRenderer.enabled = false;
			}
			for (int l = 0; l < 11; l++)
			{
				this.m_hGameResultPartArray[l].hRenderer.enabled = false;
			}
			for (int m = 0; m < 5; m++)
			{
				this.m_hMiniGamePartArray[m].hRenderer.enabled = false;
			}
			for (int n = 0; n < 8; n++)
			{
				this.m_hMiniGameScoreCounter[n].hRenderer.enabled = false;
				this.m_hMiniGameBestScoreCounter[n].hRenderer.enabled = false;
			}
			if (this.m_nMenuState != SplitLogic.MENUSTATE.HIGHSCORES)
			{
				this.m_nMainMenuSelectedIndex = 1;
				this.m_hMainMenuMusic.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
				this.m_hMainMenuMusic.PlayDedicated(0f, 0f);
			}
			for (int num = 0; num < 7; num++)
			{
				this.m_hMainMenuPartArray[num].hRenderer.enabled = true;
			}
			this.m_hPauseButton.Reset();
			this.m_nPauseMenuSelectedIndex = 1;
			for (int num2 = 0; num2 < 5; num2++)
			{
				this.m_hPauseMenuPartArray[num2].hRenderer.enabled = false;
			}
			for (int num3 = 1; num3 <= 3; num3++)
			{
				SplitUtils.GameObjectHandler.SetMeshVertexColorSingleValue(this.m_hMainMenuPartArray[num3], (num3 == this.m_nMainMenuSelectedIndex) ? 1f : 0.39215687f);
			}
			this.OnMainMenuSelectionChange(true);
			break;
		}
		case SplitLogic.MENUSTATE.HIGHSCORES:
		{
			this.QueueGameAudio(this.GameScript.gameConfig.HighscoreMenuSound);
			for (int num4 = 0; num4 < 7; num4++)
			{
				this.m_hMainMenuPartArray[num4].hRenderer.enabled = false;
			}
			for (int num5 = 0; num5 < 25; num5++)
			{
				this.m_hHighScoresPartArray[num5].hRenderer.enabled = true;
			}
			break;
		}
		case SplitLogic.MENUSTATE.PAUSE:
		{
			this.m_fIngameMusicPauseTime = this.m_hIngameMusic.GetCurrentTime();
			this.m_hIngameMusic.Stop(true, 0.1f, false);
			this.QueueGameAudio(this.GameScript.gameConfig.PauseGameSound);
			this.m_nPauseMenuSelectedIndex = 1;
			for (int num6 = 0; num6 < 5; num6++)
			{
				this.m_hPauseMenuPartArray[num6].hRenderer.enabled = true;
			}
			for (int num7 = 1; num7 <= 2; num7++)
			{
				SplitUtils.GameObjectHandler.SetMeshVertexColorSingleValue(this.m_hPauseMenuPartArray[num7], (num7 == this.m_nPauseMenuSelectedIndex) ? 1f : 0.39215687f);
			}
			this.OnPauseMenuSelectionChange(true);
			break;
		}
		}
		this.m_nPrevMenuState = this.m_nMenuState;
		this.m_nMenuState = nState;
		this.m_fMenuStateTimer = 0f;
		this.SetColorScheme(0);
	}

	// Token: 0x06001702 RID: 5890 RVA: 0x000D5C9C File Offset: 0x000D3E9C
	private bool IgnoreInputBasedOnMenuState()
	{
		bool flag = false;
		SplitLogic.MENUSTATE nMenuState = this.m_nMenuState;
		if (nMenuState != SplitLogic.MENUSTATE.TITLESCREEN)
		{
			if (nMenuState == SplitLogic.MENUSTATE.MINIGAME)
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

	// Token: 0x06001703 RID: 5891 RVA: 0x000D5CD0 File Offset: 0x000D3ED0
	private bool IsGameOver()
	{
		if (this.m_nCurrentExplodeCount > 0)
		{
			if (this.GameScript.gameConfig.ExplodeRuleSet == SplitConfig.ExplodeRules.SingleNonSplitBlock)
			{
				for (int i = 0; i < this.m_nBlockCount; i++)
				{
					if (this.m_hBlockList[i].hBlockParent.hGameObject.activeSelf && this.m_hBlockList[i].bInPlay)
					{
						return false;
					}
				}
			}
			else
			{
				for (int j = 0; j < this.m_nBlockCount; j++)
				{
					if (this.m_hBlockList[j].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[j].bActiveCollider && !this.m_hBlockList[j].bInPlay && this.m_hBlockList[j].nCurrentCountDown > 0)
					{
						return false;
					}
				}
			}
		}
		for (int k = 0; k < this.m_nBlockCount; k++)
		{
			if (this.m_hBlockList[k].hBlockParent.hGameObject.activeSelf && this.m_hBlockList[k].bInPlay && ((this.m_bSplitLeftToRight && this.m_hBlockList[k].nDivideVert < 3) || (!this.m_bSplitLeftToRight && this.m_hBlockList[k].nDivideHorz < 4)))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001704 RID: 5892 RVA: 0x000D5E27 File Offset: 0x000D4027
	public bool IsQuitGameRequested()
	{
		return this.m_bQuitGameRequested;
	}

	// Token: 0x06001705 RID: 5893 RVA: 0x000D5E30 File Offset: 0x000D4030
	private void GotoGameOverState(int nState)
	{
		switch (nState)
		{
		case 0:
			this.m_nSelectedBlockID = -1;
			this.m_nLastSplitBlockID = -1;
			this.m_nLastExplodeBlockID = -1;
			this.m_hPreviewLine.hRenderer.enabled = false;
			this.CreateNumberText(this.m_hGameResultPartArray[7], this.GameSession.GetCurrentScore().ToString(), false);
			this.CreateNumberText(this.m_hGameResultPartArray[8], this.GameSession.GetSplitCount().ToString(), false);
			this.m_hIngameMusic.Stop(true, 0f, false);
			this.QueueGameAudio(this.GameScript.gameConfig.GameOverSound);
			break;
		case 1:
		{
			this.m_hPauseButton.Reset();
			this.m_hPreviewLine.hRenderer.enabled = false;
			for (int i = 0; i < 4; i++)
			{
				this.m_hBorderArray[i].hRenderer.enabled = false;
			}
			this.m_hScoreCounterTitle.hRenderer.enabled = false;
			this.m_hSplitCounterTitle.hRenderer.enabled = false;
			this.m_hSplitDirector.hRenderer.enabled = false;
			for (int j = 0; j < 8; j++)
			{
				this.m_hScoreCounter[j].hRenderer.enabled = false;
			}
			for (int k = 0; k < 4; k++)
			{
				this.m_hSplitCounter[k].hRenderer.enabled = false;
			}
			this.HideExplodePreviews(true);
			for (int l = 0; l < 5; l++)
			{
				this.m_hExplodeCounter[l].hUI.hRenderer.enabled = false;
			}
			for (int m = 0; m < this.m_nBlockCount; m++)
			{
				this.m_hBlockList[m].hBlockParent.hGameObject.SetActive(false);
			}
			this.m_hGameResultPartArray[0].hRenderer.enabled = true;
			this.m_hGameResultPartArray[1].hRenderer.enabled = true;
			this.m_hGameResultPartArray[4].hRenderer.enabled = true;
			this.QueueGameAudio(this.GameScript.gameConfig.NoMoreSplitsSound);
			break;
		}
		case 2:
			this.m_hGameResultPartArray[1].hRenderer.enabled = false;
			this.m_hGameResultPartArray[2].hRenderer.enabled = true;
			this.m_hGameResultPartArray[3].hRenderer.enabled = true;
			this.m_hGameResultPartArray[5].hRenderer.enabled = true;
			this.m_hGameResultPartArray[6].hRenderer.enabled = true;
			this.m_hGameResultPartArray[7].hRenderer.enabled = true;
			this.m_hGameResultPartArray[8].hRenderer.enabled = true;
			this.m_hGameResultPartArray[4].hRenderer.enabled = false;
			break;
		case 3:
		{
			SplitLogic.SGScoreDesc sgscoreDesc = new SplitLogic.SGScoreDesc();
			sgscoreDesc.nScore = this.GameSession.GetCurrentScore();
			sgscoreDesc.nSplits = this.GameSession.GetSplitCount();
			this.m_hSaveDataHighScoreList.Insert(0, sgscoreDesc);
			this.m_hSaveDataHighScoreList.RemoveAt(this.m_hSaveDataHighScoreList.Count - 1);
			this.UpdateHighScoreTexts();
			this.m_hGameResultPartArray[9].hRenderer.enabled = true;
			this.m_hGameResultPartArray[10].hRenderer.enabled = true;
			this.m_hHighScoreMusic.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
			this.m_hHighScoreMusic.PlayDedicated(0f, 0f);
			break;
		}
		case 4:
		{
			SplitLogic.SGScoreDesc sgscoreDesc2 = new SplitLogic.SGScoreDesc();
			sgscoreDesc2.nScore = this.GameSession.GetCurrentScore();
			sgscoreDesc2.nSplits = this.GameSession.GetSplitCount();
			this.m_hSaveDataHighScoreList.Add(sgscoreDesc2);
			this.m_hSaveDataHighScoreList.Sort(new SplitLogic.ScoreDescComparer());
			this.m_hSaveDataHighScoreList.RemoveAt(this.m_hSaveDataHighScoreList.Count - 1);
			this.UpdateHighScoreTexts();
			this.m_hResultsMusic.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
			this.m_hResultsMusic.PlayDedicated(0f, 0f);
			break;
		}
		}
		this.m_nGameOverState = nState;
		this.m_fGameOverStateTimer = 0f;
	}

	// Token: 0x06001706 RID: 5894 RVA: 0x000D6234 File Offset: 0x000D4434
	public void OnUpdate(float fDeltaTime)
	{
		if (!this.m_bInitiated)
		{
			return;
		}
		SGGameInput gameInput = SGFW.GameInput;
		bool actionDown = FuzzyGameState.LoreleiState.l_hLoreleiInput.GetActionDown(LoreleiInput.Action.Interact);
		this.m_fMenuStateTimer += fDeltaTime;
		SGMenuNavigator.INPUTDIR inputdir;
		this.m_hMenuNavigator.Update(fDeltaTime, out inputdir);
		bool flag = false;
		int num;
		switch (this.m_nMenuState)
		{
		case SplitLogic.MENUSTATE.TITLESCREEN:
			if (inputdir != SGMenuNavigator.INPUTDIR.UP)
			{
				if (inputdir == SGMenuNavigator.INPUTDIR.DOWN)
				{
					if (this.m_nMainMenuSelectedIndex < 3)
					{
						SplitUtils.SGGameObject[] hMainMenuPartArray = this.m_hMainMenuPartArray;
						num = this.m_nMainMenuSelectedIndex;
						this.m_nMainMenuSelectedIndex = num + 1;
						SplitUtils.GameObjectHandler.SetMeshVertexColorSingleValue(hMainMenuPartArray[num], 0.39215687f);
						SplitUtils.GameObjectHandler.SetMeshVertexColorSingleValue(this.m_hMainMenuPartArray[this.m_nMainMenuSelectedIndex], 1f);
						this.OnMainMenuSelectionChange(false);
					}
				}
			}
			else if (this.m_nMainMenuSelectedIndex > 1)
			{
				SplitUtils.SGGameObject[] hMainMenuPartArray2 = this.m_hMainMenuPartArray;
				num = this.m_nMainMenuSelectedIndex;
				this.m_nMainMenuSelectedIndex = num - 1;
				SplitUtils.GameObjectHandler.SetMeshVertexColorSingleValue(hMainMenuPartArray2[num], 0.39215687f);
				SplitUtils.GameObjectHandler.SetMeshVertexColorSingleValue(this.m_hMainMenuPartArray[this.m_nMainMenuSelectedIndex], 1f);
				this.OnMainMenuSelectionChange(false);
			}
			if (this.m_fMenuStateTimer > 0.5f && actionDown)
			{
				switch (this.m_nMainMenuSelectedIndex)
				{
				case 1:
					this.Restart();
					this.StartNewGame();
					this.GotoMenuState(SplitLogic.MENUSTATE.NONE);
					break;
				case 2:
					this.GotoMenuState(SplitLogic.MENUSTATE.HIGHSCORES);
					break;
				case 3:
					this.m_bQuitGameRequested = true;
					this.QueueGameAudio(this.GameScript.gameConfig.QuitGameSound);
					break;
				}
			}
			break;
		case SplitLogic.MENUSTATE.HIGHSCORES:
			if (this.m_fMenuStateTimer > 0.5f && actionDown)
			{
				this.QueueGameAudio(this.GameScript.gameConfig.HighscoreMenuBack);
				this.GotoMenuState(SplitLogic.MENUSTATE.TITLESCREEN);
			}
			break;
		case SplitLogic.MENUSTATE.PAUSE:
			if (inputdir != SGMenuNavigator.INPUTDIR.UP)
			{
				if (inputdir == SGMenuNavigator.INPUTDIR.DOWN)
				{
					if (this.m_nPauseMenuSelectedIndex < 2)
					{
						SplitUtils.SGGameObject[] hPauseMenuPartArray = this.m_hPauseMenuPartArray;
						num = this.m_nPauseMenuSelectedIndex;
						this.m_nPauseMenuSelectedIndex = num + 1;
						SplitUtils.GameObjectHandler.SetMeshVertexColorSingleValue(hPauseMenuPartArray[num], 0.39215687f);
						SplitUtils.GameObjectHandler.SetMeshVertexColorSingleValue(this.m_hPauseMenuPartArray[this.m_nPauseMenuSelectedIndex], 1f);
						this.OnPauseMenuSelectionChange(false);
					}
				}
			}
			else if (this.m_nPauseMenuSelectedIndex > 1)
			{
				SplitUtils.SGGameObject[] hPauseMenuPartArray2 = this.m_hPauseMenuPartArray;
				num = this.m_nPauseMenuSelectedIndex;
				this.m_nPauseMenuSelectedIndex = num - 1;
				SplitUtils.GameObjectHandler.SetMeshVertexColorSingleValue(hPauseMenuPartArray2[num], 0.39215687f);
				SplitUtils.GameObjectHandler.SetMeshVertexColorSingleValue(this.m_hPauseMenuPartArray[this.m_nPauseMenuSelectedIndex], 1f);
				this.OnPauseMenuSelectionChange(false);
			}
			if (this.m_fMenuStateTimer > 0.5f && actionDown)
			{
				num = this.m_nPauseMenuSelectedIndex;
				if (num != 1)
				{
					if (num == 2)
					{
						this.m_nSelectedBlockID = -1;
						this.m_nLastSplitBlockID = -1;
						this.m_nLastExplodeBlockID = -1;
						this.m_fIngameMusicPauseTime = -1f;
						this.QueueGameAudio(this.GameScript.gameConfig.EndGameSound);
						this.m_hPauseButton.Reset();
						this.m_hPreviewLine.hRenderer.enabled = false;
						for (int i = 0; i < 4; i++)
						{
							this.m_hBorderArray[i].hRenderer.enabled = false;
						}
						this.m_hScoreCounterTitle.hRenderer.enabled = false;
						this.m_hSplitCounterTitle.hRenderer.enabled = false;
						this.m_hSplitDirector.hRenderer.enabled = false;
						for (int j = 0; j < 8; j++)
						{
							this.m_hScoreCounter[j].hRenderer.enabled = false;
						}
						for (int k = 0; k < 4; k++)
						{
							this.m_hSplitCounter[k].hRenderer.enabled = false;
						}
						this.HideExplodePreviews(true);
						for (int l = 0; l < 5; l++)
						{
							this.m_hExplodeCounter[l].hUI.hRenderer.enabled = false;
						}
						for (int m = 0; m < this.m_nBlockCount; m++)
						{
							this.m_hBlockList[m].hBlockParent.hGameObject.SetActive(false);
						}
						this.GotoMenuState(SplitLogic.MENUSTATE.TITLESCREEN);
					}
				}
				else
				{
					flag = true;
					this.m_hIngameMusic.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
					this.m_hIngameMusic.PlayDedicated(0.1f, (this.m_fIngameMusicPauseTime > 0f) ? this.m_fIngameMusicPauseTime : 0f);
					this.m_fIngameMusicPauseTime = -1f;
					this.QueueGameAudio(this.GameScript.gameConfig.ContinueGameSound);
					this.GotoMenuState(SplitLogic.MENUSTATE.NONE);
				}
			}
			break;
		}
		if (this.m_nMenuState != SplitLogic.MENUSTATE.NONE)
		{
			this.ProcessPlaybackQueue();
			return;
		}
		this.m_fPreviewLineTextureOffset -= fDeltaTime;
		if (this.m_fPreviewLineTextureOffset < -1f)
		{
			this.m_fPreviewLineTextureOffset += 1f;
		}
		float num2 = Mathf.Floor(this.m_fPreviewLineTextureOffset * 8f) / 8f;
		this.m_hGameMaterialInstances[9].SetFloat("_TextureOffsetX", num2);
		this.m_hGameMaterialInstances[10].SetFloat("_TextureOffsetX", num2);
		int currentScore = this.GameSession.GetCurrentScore();
		bool flag2 = this.IgnoreInputBasedOnMenuState() || this.m_nGameOverState != -1;
		float gamescene_HEIGHT = this.GameScript.gameConfig.GAMESCENE_HEIGHT;
		float gamescene_WIDTH = this.GameScript.gameConfig.GAMESCENE_WIDTH;
		if (!flag2)
		{
			this.m_fIngameCursorInputX += gameInput.GetAxis("HInput_MOVE", false) * this.GameScript.gameConfig.GAMESCENE_WIDTH * fDeltaTime;
			this.m_fIngameCursorInputX = Mathf.Clamp(this.m_fIngameCursorInputX, -((float)this.GameScript.gameConfig.BOARDWIDTH / 2f) + 1f, (float)this.GameScript.gameConfig.BOARDWIDTH / 2f - 1f);
			this.m_fIngameCursorInputY += gameInput.GetAxis("VInput_MOVE", false) * this.GameScript.gameConfig.GAMESCENE_HEIGHT * fDeltaTime;
			this.m_fIngameCursorInputY = Mathf.Clamp(this.m_fIngameCursorInputY, -((float)this.GameScript.gameConfig.BOARDHEIGHT / 2f) + 1f, (float)this.GameScript.gameConfig.BOARDHEIGHT / 2f - 1f);
			float fIngameCursorInputX = this.m_fIngameCursorInputX;
			float boardoffsety = this.GameScript.gameConfig.BOARDOFFSETY;
			float fIngameCursorInputY = this.m_fIngameCursorInputY;
		}
		bool flag3 = false;
		bool flag4 = false;
		if (this.m_nSelectedBlockID != -1)
		{
			flag3 = !this.m_hPreviewLine.hRenderer.enabled || this.m_hPreviewLine.hRenderer.sharedMaterial == this.m_hGameMaterialInstances[10];
			if (this.GameScript.gameConfig.ExplodeEnabled && this.m_nCurrentExplodeCount > 0)
			{
				if (this.GameScript.gameConfig.ExplodeRuleSet == SplitConfig.ExplodeRules.SingleNonSplitBlock)
				{
					flag4 = flag3 && this.m_hBlockList[this.m_nSelectedBlockID].bInPlay;
				}
				else
				{
					flag4 = flag3 && this.m_hBlockList[this.m_nSelectedBlockID].nCurrentCountDown > 0;
				}
			}
			for (int n = 0; n < 5; n++)
			{
				if (this.m_hExplodeCounter[n].nSpriteAnim == SplitLogic.ExlopdeUI.SpriteAnim.None)
				{
					if (n == this.m_nCurrentExplodeCount)
					{
						this.m_hExplodeCounter[n].SetSprite(8 + this.m_nNumberBlocksSinceExplodeIncrease);
					}
					else if (n > this.m_nCurrentExplodeCount)
					{
						this.m_hExplodeCounter[n].SetSprite(1);
					}
				}
			}
			if (this.m_nCurrentExplodeCount > 0 && flag4)
			{
				if (!this.m_bExplodableSelectInProgress)
				{
					this.m_fExplodableSelectAnimTime = 0f;
					this.m_bExplodableSelectInProgress = true;
				}
				this.m_fExplodableSelectAnimTime += fDeltaTime;
				SplitLogic.ExlopdeUI exlopdeUI = this.m_hExplodeCounter[this.m_nCurrentExplodeCount - 1];
				exlopdeUI.nSpriteAnim = SplitLogic.ExlopdeUI.SpriteAnim.None;
				if ((int)(this.m_fExplodableSelectAnimTime / 0.15f) % 2 != 0)
				{
					exlopdeUI.SetSprite(15);
				}
				else
				{
					exlopdeUI.SetSprite(0);
				}
				this.ShowExplodePreview(this.m_nSelectedBlockID);
			}
			else if (this.m_bExplodableSelectInProgress)
			{
				this.m_bExplodableSelectInProgress = false;
				for (int num3 = 0; num3 < 5; num3++)
				{
					if (this.m_hExplodeCounter[num3].nSpriteAnim == SplitLogic.ExlopdeUI.SpriteAnim.None)
					{
						if (num3 < this.m_nCurrentExplodeCount)
						{
							this.m_hExplodeCounter[num3].SetSprite(0);
						}
						else if (num3 == this.m_nCurrentExplodeCount)
						{
							this.m_hExplodeCounter[num3].SetSprite(8 + this.m_nNumberBlocksSinceExplodeIncrease);
						}
						else
						{
							this.m_hExplodeCounter[num3].SetSprite(1);
						}
					}
				}
				this.HideExplodePreviews(false);
			}
		}
		else if (this.m_bExplodableSelectInProgress)
		{
			this.m_bExplodableSelectInProgress = false;
			for (int num4 = 0; num4 < 5; num4++)
			{
				if (this.m_hExplodeCounter[num4].nSpriteAnim == SplitLogic.ExlopdeUI.SpriteAnim.None)
				{
					if (num4 < this.m_nCurrentExplodeCount)
					{
						this.m_hExplodeCounter[num4].SetSprite(0);
					}
					else if (num4 == this.m_nCurrentExplodeCount)
					{
						this.m_hExplodeCounter[num4].SetSprite(8 + this.m_nNumberBlocksSinceExplodeIncrease);
					}
					else
					{
						this.m_hExplodeCounter[num4].SetSprite(1);
					}
				}
			}
			this.HideExplodePreviews(false);
		}
		if (!flag2 && this.m_nSelectedBlockID != -1 && !this.m_bBlockFallInProgress && this.m_hSplitDirector.hRenderer.enabled && actionDown)
		{
			int nSelectedBlockID = this.m_nSelectedBlockID;
			if (this.m_hBlockList[nSelectedBlockID].bInPlay && !flag3)
			{
				if ((this.m_bSplitLeftToRight && this.m_hBlockList[nSelectedBlockID].nDivideVert < 3) || (!this.m_bSplitLeftToRight && this.m_hBlockList[nSelectedBlockID].nDivideHorz < 4))
				{
					this.OnDeselectBlock(nSelectedBlockID);
					this.m_nSelectedBlockID = -1;
					this.SplitBlock(nSelectedBlockID, this.m_bSplitLeftToRight);
					int num5 = this.GameSession.GetSplitCount() / Mathf.Max(this.GameScript.gameConfig.SplitsToIncreaseExplode, 1);
					this.GameSession.ReportGameEvent(0);
					this.SetSplitCounter(this.GameSession.GetSplitCount());
					bool flag5 = true;
					if (this.GameScript.gameConfig.ExplodeEnabled && this.GameScript.gameConfig.ExplodeIncreaseRuleSet == SplitConfig.ExplodeIncreaseRules.Splits && this.m_nCurrentExplodeCount < this.GameScript.gameConfig.MaxExplodeCount && this.GameSession.GetSplitCount() / Mathf.Max(this.GameScript.gameConfig.SplitsToIncreaseExplode, 1) > num5)
					{
						this.m_hExplodeCounter[this.m_nCurrentExplodeCount].fAnimTime = 0f;
						this.m_hExplodeCounter[this.m_nCurrentExplodeCount].nSpriteAnim = SplitLogic.ExlopdeUI.SpriteAnim.Added;
						this.m_nCurrentExplodeCount++;
						flag5 = false;
						this.QueueGameAudio(this.GameScript.gameConfig.IncreaseExplodeSound);
					}
					if (flag5)
					{
						this.QueueGameAudio(this.m_bSplitLeftToRight ? this.GameScript.gameConfig.SplitHorizontalSound : this.GameScript.gameConfig.SplitVerticalSound);
					}
					this.m_bSilentSelection = true;
					this.m_bSplitLeftToRight = !this.m_bSplitLeftToRight;
					this.m_hPreviewLine.hRenderer.enabled = false;
					bool flag6 = false;
					for (int num6 = 0; num6 < this.m_nBlockCount; num6++)
					{
						if (this.m_hBlockList[num6].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[num6].bActiveCollider && !this.m_hBlockList[num6].bInPlay && this.m_hBlockList[num6].nCurrentCountDown > 0)
						{
							this.GameSession.ReportGameEvent(2);
							SplitLogic.BLOCKDESC[] hBlockList = this.m_hBlockList;
							int num7 = num6;
							hBlockList[num7].nCurrentCountDown = hBlockList[num7].nCurrentCountDown - 1;
							if (this.m_hBlockList[num6].nCurrentCountDown > 0)
							{
								this.SetBlockCounter(num6, this.m_hBlockList[num6].nCurrentCountDown);
							}
							else
							{
								flag6 = true;
								this.m_hBlockList[num6].fPulseTime = 0f;
								this.m_hBlockList[num6].bActiveCollider = false;
								this.m_hBlockList[num6].hBoxCollider.enabled = false;
								this.SetBlockCounter(num6, 0);
								this.GameSession.ReportGameEvent(4, this.GetDivideBlockCount(this.m_hBlockList[num6].nDivideHorz) * this.GetDivideBlockCount(this.m_hBlockList[num6].nDivideVert));
							}
						}
					}
					this.m_nActiveBlockCount = 0;
					for (int num8 = 0; num8 < this.m_nBlockCount; num8++)
					{
						if (this.m_hBlockList[num8].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[num8].bActiveCollider)
						{
							this.m_nActiveBlockCount++;
						}
					}
					this.ActivateColliders();
					this.IdentifySameSizeNeighbours();
					this.IdentifyCrosses(flag5);
					for (int num9 = 0; num9 < this.m_nBlockCount; num9++)
					{
						if (this.m_hBlockList[num9].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[num9].bActiveCollider && !this.m_hBlockList[num9].bInPlay && this.m_hBlockList[num9].nInitialCountDown == 0)
						{
							flag6 = true;
							this.m_hBlockList[num9].fPulseTime = 0f;
							this.m_hBlockList[num9].bActiveCollider = false;
							this.m_hBlockList[num9].hBoxCollider.enabled = false;
							this.GameSession.ReportGameEvent(4, this.GetDivideBlockCount(this.m_hBlockList[num9].nDivideHorz) * this.GetDivideBlockCount(this.m_hBlockList[num9].nDivideVert));
						}
					}
					if (flag6 && flag5)
					{
						this.QueueGameAudio(this.GameScript.gameConfig.BlocksClearedSound);
					}
					this.SortBottomToTop();
					if (SplitLogic.GameRuleSet.UseGravity())
					{
						int num10 = 0;
						for (int num11 = 0; num11 < this.m_nBlockCount; num11++)
						{
							if (this.m_hBlockList[this.m_hSortedLookupTable[num11]].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[this.m_hSortedLookupTable[num11]].bActiveCollider && this.IsBlockFalling(this.m_hSortedLookupTable[num11]))
							{
								num10++;
								this.m_hBlockList[this.m_hSortedLookupTable[num11]].bFalling = true;
							}
						}
						if (flag6 || num10 > 0)
						{
							this.m_bBlockFallInProgress = true;
							this.m_fFallingBlockDelay = (flag6 ? 0.5f : 0.1f);
						}
					}
					if (!this.m_bBlockFallInProgress)
					{
						this.IdentifySelectionNeighbours();
					}
					this.DeactivateColliders();
				}
				else
				{
					this.QueueGameAudio(this.GameScript.gameConfig.SplitDeniedSound);
				}
			}
			else if (this.GameScript.gameConfig.ExplodeEnabled && this.m_nCurrentExplodeCount > 0 && flag4)
			{
				this.m_nCurrentExplodeCount--;
				this.HideExplodePreviews(true);
				this.m_hExplodeCounter[this.m_nCurrentExplodeCount].fAnimTime = 0f;
				this.m_hExplodeCounter[this.m_nCurrentExplodeCount].nSpriteAnim = SplitLogic.ExlopdeUI.SpriteAnim.Used;
				int num12 = (this.m_nLastExplodeBlockID = nSelectedBlockID);
				this.m_hLastExplodeBlockCenter.x = this.m_hBlockList[this.m_nLastExplodeBlockID].fX;
				this.m_hLastExplodeBlockCenter.y = this.m_hBlockList[this.m_nLastExplodeBlockID].fY;
				this.m_fTimeSinceBoardBounce = 0f;
				this.OnDeselectBlock(num12);
				this.m_nSelectedBlockID = -1;
				this.m_bSilentSelection = true;
				this.m_hPreviewLine.hRenderer.enabled = false;
				if (this.GameScript.gameConfig.ExplodeChangesDirection)
				{
					this.m_bSplitLeftToRight = !this.m_bSplitLeftToRight;
				}
				this.m_hBlockList[num12].fPulseTime = 0f;
				this.m_hBlockList[num12].bActiveCollider = false;
				this.m_hBlockList[num12].hBoxCollider.enabled = false;
				this.SetBlockCounter(num12, 0);
				SplitConfig.ExplodeRules explodeRuleSet = this.GameScript.gameConfig.ExplodeRuleSet;
				if (explodeRuleSet != SplitConfig.ExplodeRules.NumberBlockCountdown)
				{
					if (explodeRuleSet - SplitConfig.ExplodeRules.ConnectedNumberBlocks <= 1)
					{
						for (int num13 = 0; num13 < this.m_nBlockCount; num13++)
						{
							if (this.m_hBlockList[num13].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[num13].bActiveCollider)
							{
								this.m_hBlockList[num13].UpdateBlockRects();
							}
						}
						List<int> list = new List<int>();
						List<int> list2 = new List<int>();
						list.Add(num12);
						int nCurrentCountDown = this.m_hBlockList[num12].nCurrentCountDown;
						while (list.Count > 0)
						{
							int num14 = list.PopAtIndex(0);
							list2.Add(num14);
							List<int> list3;
							if (this.GetAdjacentNumberBlocks(num14, out list3))
							{
								for (int num15 = 0; num15 < list3.Count; num15++)
								{
									int num16 = list3[num15];
									if (this.GameScript.gameConfig.ExplodeRuleSet != SplitConfig.ExplodeRules.ConnectedSameNumberBlocks || this.m_hBlockList[num16].nCurrentCountDown == nCurrentCountDown)
									{
										this.m_hBlockList[num16].fPulseTime = 0f;
										this.m_hBlockList[num16].bActiveCollider = false;
										this.m_hBlockList[num16].hBoxCollider.enabled = false;
										this.GameSession.ReportGameEvent(4, this.m_hBlockList[num16].nCurrentCountDown);
										this.SetBlockCounter(num16, 0);
										if (!list2.Contains(num16))
										{
											list.AddUnique(num16);
										}
									}
								}
							}
						}
					}
				}
				else
				{
					for (int num17 = 0; num17 < this.m_nBlockCount; num17++)
					{
						if (this.m_hBlockList[num17].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[num17].bActiveCollider && !this.m_hBlockList[num17].bInPlay && this.m_hBlockList[num17].nCurrentCountDown > 0)
						{
							this.GameSession.ReportGameEvent(2);
							SplitLogic.BLOCKDESC[] hBlockList2 = this.m_hBlockList;
							int num18 = num17;
							hBlockList2[num18].nCurrentCountDown = hBlockList2[num18].nCurrentCountDown - 1;
							if (this.m_hBlockList[num17].nCurrentCountDown > 0)
							{
								this.SetBlockCounter(num17, this.m_hBlockList[num17].nCurrentCountDown);
							}
							else
							{
								this.m_hBlockList[num17].fPulseTime = 0f;
								this.m_hBlockList[num17].bActiveCollider = false;
								this.m_hBlockList[num17].hBoxCollider.enabled = false;
								this.SetBlockCounter(num17, 0);
								this.GameSession.ReportGameEvent(4, this.GetDivideBlockCount(this.m_hBlockList[num17].nDivideHorz) * this.GetDivideBlockCount(this.m_hBlockList[num17].nDivideVert));
							}
						}
					}
				}
				if (this.GameScript.gameConfig.NumberBlockHalfRuleSet == SplitConfig.NumberBlockHalfRules.Explode)
				{
					for (int num19 = 0; num19 < this.m_nBlockCount; num19++)
					{
						if (this.m_hBlockList[num19].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[num19].bActiveCollider && !this.m_hBlockList[num19].bInPlay && this.m_hBlockList[num19].nCurrentCountDown > 0)
						{
							if (this.GameScript.gameConfig.ExplodeRemovesOneCountBlocks && this.m_hBlockList[num19].nCurrentCountDown == 1)
							{
								this.m_hBlockList[num19].nCurrentCountDown = 0;
								this.m_hBlockList[num19].fPulseTime = 0f;
								this.m_hBlockList[num19].bActiveCollider = false;
								this.m_hBlockList[num19].hBoxCollider.enabled = false;
								this.GameSession.ReportGameEvent(4, this.GetDivideBlockCount(this.m_hBlockList[num19].nDivideHorz) * this.GetDivideBlockCount(this.m_hBlockList[num19].nDivideVert));
							}
							else
							{
								int nCurrentCountDown2 = this.m_hBlockList[num19].nCurrentCountDown;
								if (this.m_hBlockList[num19].nCurrentCountDown > 1)
								{
									SplitLogic.BLOCKDESC[] hBlockList3 = this.m_hBlockList;
									int num20 = num19;
									hBlockList3[num20].nCurrentCountDown = hBlockList3[num20].nCurrentCountDown / 2;
								}
								this.SetBlockCounter(num19, this.m_hBlockList[num19].nCurrentCountDown);
								this.GameSession.ReportGameEvent(2, nCurrentCountDown2 - this.m_hBlockList[num19].nCurrentCountDown);
							}
						}
					}
				}
				this.m_nActiveBlockCount = 0;
				for (int num21 = 0; num21 < this.m_nBlockCount; num21++)
				{
					if (this.m_hBlockList[num21].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[num21].bActiveCollider)
					{
						this.m_nActiveBlockCount++;
					}
				}
				this.ActivateColliders();
				for (int num22 = 0; num22 < this.m_nBlockCount; num22++)
				{
					if (this.m_hBlockList[num22].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[num22].bActiveCollider && !this.m_hBlockList[num22].bInPlay && this.m_hBlockList[num22].nInitialCountDown == 0)
					{
						this.m_hBlockList[num22].fPulseTime = 0f;
						this.m_hBlockList[num22].bActiveCollider = false;
						this.m_hBlockList[num22].hBoxCollider.enabled = false;
						this.GameSession.ReportGameEvent(4, this.GetDivideBlockCount(this.m_hBlockList[num22].nDivideHorz) * this.GetDivideBlockCount(this.m_hBlockList[num22].nDivideVert));
					}
				}
				this.QueueGameAudio(this.GameScript.gameConfig.ExplodeBlockSound);
				this.SortBottomToTop();
				if (SplitLogic.GameRuleSet.UseGravity())
				{
					int num23 = 0;
					for (int num24 = 0; num24 < this.m_nBlockCount; num24++)
					{
						if (this.m_hBlockList[this.m_hSortedLookupTable[num24]].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[this.m_hSortedLookupTable[num24]].bActiveCollider && this.IsBlockFalling(this.m_hSortedLookupTable[num24]))
						{
							num23++;
							this.m_hBlockList[this.m_hSortedLookupTable[num24]].bFalling = true;
						}
					}
					this.m_bBlockFallInProgress = true;
					this.m_fFallingBlockDelay = 0.5f;
				}
				this.DeactivateColliders();
			}
			else
			{
				this.QueueGameAudio(this.GameScript.gameConfig.SplitDeniedSound);
			}
		}
		else if (!flag2 && !this.m_bBlockFallInProgress && this.m_hSplitDirector.hRenderer.enabled)
		{
			int num25 = -1;
			if (this.m_nSelectedBlockID != -1)
			{
				switch (inputdir)
				{
				case SGMenuNavigator.INPUTDIR.UP:
					num25 = this.m_hBlockList[this.m_nSelectedBlockID].hSelectionNeighbours.nU;
					break;
				case SGMenuNavigator.INPUTDIR.RIGHT:
					num25 = this.m_hBlockList[this.m_nSelectedBlockID].hSelectionNeighbours.nR;
					if (num25 == -1)
					{
						this.m_hPauseButton.Select(this.m_nSelectedBlockID);
						this.QueueGameAudio(this.m_bSplitLeftToRight ? this.GameScript.gameConfig.SelectHorizontalSound : this.GameScript.gameConfig.SelectVerticalSound);
					}
					break;
				case SGMenuNavigator.INPUTDIR.DOWN:
					num25 = this.m_hBlockList[this.m_nSelectedBlockID].hSelectionNeighbours.nD;
					break;
				case SGMenuNavigator.INPUTDIR.LEFT:
					num25 = this.m_hBlockList[this.m_nSelectedBlockID].hSelectionNeighbours.nL;
					break;
				}
				if (num25 == -1 && !this.m_hPauseButton.IsSelected())
				{
					num25 = this.m_nSelectedBlockID;
				}
			}
			else if (this.m_hPauseButton.IsSelected())
			{
				if (inputdir == SGMenuNavigator.INPUTDIR.LEFT)
				{
					num25 = this.m_hPauseButton.Deselect();
				}
				else if (!flag && actionDown)
				{
					this.GotoMenuState(SplitLogic.MENUSTATE.PAUSE);
				}
			}
			else if (this.m_nLastExplodeBlockID != -1)
			{
				int num26 = -1;
				float num27 = float.MaxValue;
				for (int num28 = 0; num28 < this.m_nBlockCount; num28++)
				{
					if (this.m_hBlockList[num28].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[num28].bActiveCollider)
					{
						float magnitude = (this.m_hLastExplodeBlockCenter - new Vector2(this.m_hBlockList[num28].fX, this.m_hBlockList[num28].fY)).magnitude;
						if (magnitude < num27)
						{
							num26 = num28;
							num27 = magnitude;
						}
					}
				}
				num25 = num26;
				this.m_nLastExplodeBlockID = -1;
			}
			else
			{
				num25 = ((this.m_nLastSplitBlockID != -1) ? this.m_nLastSplitBlockID : 0);
			}
			if (num25 != -1)
			{
				bool flag7 = false;
				if (this.m_hBlockList[num25].bInPlay)
				{
					this.m_hPreviewLine.hRenderer.enabled = true;
					if ((this.m_bSplitLeftToRight && this.m_hBlockList[num25].nDivideVert < 3) || (!this.m_bSplitLeftToRight && this.m_hBlockList[num25].nDivideHorz < 4))
					{
						this.m_hPreviewLine.hRenderer.sharedMaterial = this.m_hGameMaterialInstances[9];
					}
					else
					{
						flag7 = true;
						this.m_hPreviewLine.hRenderer.sharedMaterial = this.m_hGameMaterialInstances[10];
					}
					this.m_hPreviewLine.hTransitionData.vPosition.x = this.m_hBlockList[num25].fX;
					this.m_hPreviewLine.hTransitionData.vPosition.y = this.m_hBlockList[num25].fY;
					this.m_hPreviewLine.hTransform.localPosition = this.m_hPreviewLine.hTransitionData.vPosition;
					if (!this.m_bSplitLeftToRight)
					{
						this.m_hPreviewLine.hTransitionData.vScale.x = this.m_hBlockList[num25].fHeight - 2f;
						this.m_hPreviewLine.hTransform.localScale = this.m_hPreviewLine.hTransitionData.vScale;
						this.m_hPreviewLine.hTransform.localRotation = Quaternion.Euler(0f, 0f, -90f);
					}
					else
					{
						this.m_hPreviewLine.hTransitionData.vScale.x = this.m_hBlockList[num25].fWidth - 2f;
						this.m_hPreviewLine.hTransform.localScale = this.m_hPreviewLine.hTransitionData.vScale;
						this.m_hPreviewLine.hTransform.localRotation = Quaternion.identity;
					}
					SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hPreviewLine.hMesh, this.m_hPreviewLine.hTransitionData.vScale.x / 8f, 1f, 0f, 0f);
				}
				else
				{
					flag7 = true;
					this.m_hPreviewLine.hRenderer.enabled = false;
				}
				if (this.m_nSelectedBlockID != num25)
				{
					if (this.m_nSelectedBlockID != -1)
					{
						this.OnDeselectBlock(this.m_nSelectedBlockID);
					}
					this.m_nSelectedBlockID = num25;
					this.OnSelectBlock(this.m_nSelectedBlockID);
					if (!this.m_bSilentSelection)
					{
						if (!flag7)
						{
							this.QueueGameAudio(this.m_bSplitLeftToRight ? this.GameScript.gameConfig.SelectHorizontalSound : this.GameScript.gameConfig.SelectVerticalSound);
						}
						else if (!this.m_hPreviewLine.hRenderer.enabled || this.m_hPreviewLine.hRenderer.sharedMaterial == this.m_hGameMaterialInstances[10])
						{
							if (this.GameScript.gameConfig.ExplodeEnabled && this.m_nCurrentExplodeCount > 0)
							{
								if (this.GameScript.gameConfig.ExplodeRuleSet == SplitConfig.ExplodeRules.SingleNonSplitBlock)
								{
									if (this.m_hBlockList[this.m_nSelectedBlockID].bInPlay)
									{
										this.QueueGameAudio(this.GameScript.gameConfig.SelectExplodeSound);
									}
									else
									{
										this.QueueGameAudio(this.GameScript.gameConfig.SelectDeniedSound);
									}
								}
								else if (this.m_hBlockList[this.m_nSelectedBlockID].nCurrentCountDown > 0)
								{
									this.QueueGameAudio(this.GameScript.gameConfig.SelectExplodeSound);
								}
								else
								{
									this.QueueGameAudio(this.GameScript.gameConfig.SelectDeniedSound);
								}
							}
							else
							{
								this.QueueGameAudio(this.GameScript.gameConfig.SelectDeniedSound);
							}
						}
						else
						{
							this.QueueGameAudio(this.GameScript.gameConfig.SelectDeniedSound);
						}
					}
				}
				else if (flag3 && actionDown)
				{
					this.QueueGameAudio(this.GameScript.gameConfig.SelectDeniedSound);
				}
			}
			else
			{
				if (this.m_nSelectedBlockID != -1)
				{
					this.OnDeselectBlock(this.m_nSelectedBlockID);
				}
				this.m_nSelectedBlockID = -1;
				this.m_hPreviewLine.hRenderer.enabled = false;
			}
			this.m_bSilentSelection = false;
		}
		else if (this.m_bBlockFallInProgress)
		{
			this.m_bSilentSelection = false;
		}
		for (int num29 = 0; num29 < this.m_nBlockCount; num29++)
		{
			if (this.m_hBlockList[num29].hBlockParent.hGameObject.activeSelf && this.m_hBlockList[num29].fPulseTime <= 0.5f)
			{
				SplitLogic.BLOCKDESC[] hBlockList4 = this.m_hBlockList;
				int num30 = num29;
				hBlockList4[num30].fPulseTime = hBlockList4[num30].fPulseTime + fDeltaTime;
				if (!this.m_hBlockList[num29].bActiveCollider)
				{
					int num31 = Mathf.Clamp((int)(this.m_hBlockList[num29].fPulseTime / 0.1f), 0, 5);
					if (num29 == this.m_nLastExplodeBlockID)
					{
						this.m_hBlockList[num29].hBlockInst.hRenderer.enabled = false;
						if (this.m_hBlockList[num29].fPulseTime > 0.5f)
						{
							this.m_hBlockList[num29].hBlockParent.hGameObject.SetActive(false);
							this.m_hBlockList[num29].hBlockBackground.hRenderer.sharedMaterial = this.m_hGameMaterialInstances[6];
						}
						else if (num31 % 2 == 0)
						{
							this.m_hBlockList[num29].hBlockInst.hRenderer.enabled = false;
							this.m_hBlockList[num29].hBlockDigitArray[0].hRenderer.enabled = false;
							this.m_hBlockList[num29].hBlockBackground.hRenderer.sharedMaterial = this.m_hGameMaterialInstances[8];
						}
						else
						{
							this.m_hBlockList[num29].hBlockInst.hRenderer.enabled = true;
							this.m_hBlockList[num29].hBlockDigitArray[0].hRenderer.enabled = this.GameScript.gameConfig.ExplodeRuleSet != SplitConfig.ExplodeRules.SingleNonSplitBlock;
							this.m_hBlockList[num29].hBlockBackground.hRenderer.sharedMaterial = this.m_hGameMaterialInstances[6];
						}
					}
					else
					{
						if (num31 % 2 == 0)
						{
							this.m_hBlockList[num29].hBlockInst.hRenderer.enabled = true;
							this.m_hBlockList[num29].hBlockBackground.hRenderer.enabled = true;
							this.m_hBlockList[num29].hBlockDigitArray[0].hRenderer.enabled = true;
						}
						else
						{
							this.m_hBlockList[num29].hBlockInst.hRenderer.enabled = false;
							this.m_hBlockList[num29].hBlockBackground.hRenderer.enabled = false;
							this.m_hBlockList[num29].hBlockDigitArray[0].hRenderer.enabled = false;
						}
						if (this.m_hBlockList[num29].fPulseTime > 0.5f)
						{
							this.m_hBlockList[num29].hBlockParent.hGameObject.SetActive(false);
						}
					}
				}
				else if (num29 != this.m_nSelectedBlockID)
				{
					this.SetBlockMaterial(num29, this.m_hBlockList[num29].bInPlay ? 6 : 0);
				}
				else if (!this.m_hBlockList[num29].bInPlay)
				{
					this.SetBlockMaterial(num29, 3);
				}
				else if (this.m_hPreviewLine.hRenderer.enabled)
				{
					if (this.m_hPreviewLine.hRenderer.sharedMaterial == this.m_hGameMaterialInstances[10])
					{
						this.SetBlockMaterial(num29, flag4 ? 14 : 2);
					}
					else
					{
						this.SetBlockMaterial(num29, 1);
					}
				}
				else
				{
					this.SetBlockMaterial(num29, flag4 ? 14 : 2);
				}
			}
		}
		if (this.m_bBlockFallInProgress)
		{
			bool flag8 = false;
			this.m_fFallingBlockDelay -= fDeltaTime;
			if (this.m_fFallingBlockDelay < 0f)
			{
				int num32 = 0;
				float num33 = this.GameScript.gameConfig.GAMESCENE_HEIGHT / 1136f;
				for (int num34 = 0; num34 < this.m_nBlockCount; num34++)
				{
					if (this.m_hBlockList[num34].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[num34].bFalling)
					{
						num32++;
						SplitLogic.BLOCKDESC[] hBlockList5 = this.m_hBlockList;
						int num35 = num34;
						hBlockList5[num35].fVelocity = hBlockList5[num35].fVelocity - fDeltaTime * 8000f * num33;
						this.m_hBlockList[num34].fVelocity = Mathf.Max(this.m_hBlockList[num34].fVelocity, -2000f * num33);
						float num36 = fDeltaTime * this.m_hBlockList[num34].fVelocity;
						SplitLogic.BLOCKDESC[] hBlockList6 = this.m_hBlockList;
						int num37 = num34;
						hBlockList6[num37].fY = hBlockList6[num37].fY + num36;
						SplitLogic.BLOCKDESC[] hBlockList7 = this.m_hBlockList;
						int num38 = num34;
						hBlockList7[num38].fFallDist = hBlockList7[num38].fFallDist + num36;
						if (this.m_hBlockList[num34].fFallDist < 0f)
						{
							this.m_fTimeSinceBoardBounce = 0f;
							this.m_hBlockList[num34].bFalling = false;
							this.m_hBlockList[num34].fVelocity = 0f;
							SplitLogic.BLOCKDESC[] hBlockList8 = this.m_hBlockList;
							int num39 = num34;
							hBlockList8[num39].fY = hBlockList8[num39].fY - this.m_hBlockList[num34].fFallDist;
							this.m_hBlockList[num34].fY = (float)((int)(this.m_hBlockList[num34].fY * 2f + Mathf.Sign(this.m_hBlockList[num34].fY) * 0.25f)) * 0.5f;
							this.m_hBlockList[num34].UpdateBlockRects();
							if (!this.m_hBlockList[num34].bInPlay && this.m_hBlockList[num34].nCurrentCountDown > 0)
							{
								int nCurrentCountDown3 = this.m_hBlockList[num34].nCurrentCountDown;
								if (this.m_hBlockList[num34].nCurrentCountDown > 1 && this.GameScript.gameConfig.NumberBlockHalfRuleSet == SplitConfig.NumberBlockHalfRules.Fall)
								{
									SplitLogic.BLOCKDESC[] hBlockList9 = this.m_hBlockList;
									int num40 = num34;
									hBlockList9[num40].nCurrentCountDown = hBlockList9[num40].nCurrentCountDown / 2;
								}
								if (this.m_hBlockList[num34].nCurrentCountDown == 0)
								{
									flag8 = true;
									this.m_hBlockList[num34].nCurrentCountDown = 0;
									this.m_hBlockList[num34].fPulseTime = 0f;
									this.m_hBlockList[num34].bActiveCollider = false;
									this.m_hBlockList[num34].hBoxCollider.enabled = false;
									this.GameSession.ReportGameEvent(4, this.GetDivideBlockCount(this.m_hBlockList[num34].nDivideHorz) * this.GetDivideBlockCount(this.m_hBlockList[num34].nDivideVert));
								}
								this.SetBlockCounter(num34, this.m_hBlockList[num34].nCurrentCountDown);
								this.GameSession.ReportGameEvent(3, nCurrentCountDown3 - this.m_hBlockList[num34].nCurrentCountDown);
							}
							this.QueueGameAudio(this.GameScript.gameConfig.BlocksLandSound);
						}
						this.m_hBlockList[num34].hBlockParent.hTransform.localPosition = new Vector3(this.m_hBlockList[num34].fX, this.m_hBlockList[num34].fY, 0f);
					}
				}
				if (num32 == 0)
				{
					this.ActivateColliders();
					this.IdentifySameSizeNeighbours();
					this.IdentifyCrosses(true);
					this.m_bBlockFallInProgress = this.CreateNewBlocks();
					if (!this.m_bBlockFallInProgress)
					{
						for (int num41 = 0; num41 < this.m_nBlockCount; num41++)
						{
							if (this.m_hBlockList[num41].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[num41].bActiveCollider && !this.m_hBlockList[num41].bInPlay && this.m_hBlockList[num41].nInitialCountDown == 0)
							{
								flag8 = true;
								this.m_hBlockList[num41].fPulseTime = 0f;
								this.m_hBlockList[num41].bActiveCollider = false;
								this.m_hBlockList[num41].hBoxCollider.enabled = false;
								this.GameSession.ReportGameEvent(4, this.GetDivideBlockCount(this.m_hBlockList[num41].nDivideHorz) * this.GetDivideBlockCount(this.m_hBlockList[num41].nDivideVert));
							}
						}
						this.m_nActiveBlockCount = 0;
						for (int num42 = 0; num42 < this.m_nBlockCount; num42++)
						{
							if (this.m_hBlockList[num42].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[num42].bActiveCollider)
							{
								this.m_nActiveBlockCount++;
							}
						}
						this.SortBottomToTop();
						if (SplitLogic.GameRuleSet.UseGravity())
						{
							int num43 = 0;
							for (int num44 = 0; num44 < this.m_nBlockCount; num44++)
							{
								if (this.m_hBlockList[this.m_hSortedLookupTable[num44]].hBlockInst.hGameObject.activeSelf && this.m_hBlockList[this.m_hSortedLookupTable[num44]].bActiveCollider && this.IsBlockFalling(this.m_hSortedLookupTable[num44]))
								{
									num43++;
									this.m_hBlockList[this.m_hSortedLookupTable[num44]].bFalling = true;
								}
							}
							if (flag8 || num43 > 0)
							{
								this.m_bBlockFallInProgress = true;
								this.m_fFallingBlockDelay = (flag8 ? 0.5f : 0.1f);
							}
						}
					}
					if (!this.m_bBlockFallInProgress)
					{
						this.IdentifySelectionNeighbours();
					}
					this.DeactivateColliders();
				}
				if (flag8)
				{
					this.QueueGameAudio(this.GameScript.gameConfig.BlocksClearedSound);
				}
			}
		}
		this.m_fTimeSinceBoardBounce += fDeltaTime;
		num = (int)(this.m_fTimeSinceBoardBounce / 0.016666668f);
		if (num != 0)
		{
			if (num - 1 <= 1)
			{
				this.m_hMainCameraParent.hTransitionData.vPosition.y = this.m_hMainCameraParent.vTransitionInitialPos.y + 2f;
				this.m_hMainCameraParent.hTransform.localPosition = this.m_hMainCameraParent.hTransitionData.vPosition;
			}
			else
			{
				this.m_hMainCameraParent.hTransitionData.vPosition.y = this.m_hMainCameraParent.vTransitionInitialPos.y;
				this.m_hMainCameraParent.hTransform.localPosition = this.m_hMainCameraParent.hTransitionData.vPosition;
			}
		}
		if (this.m_hSplitDirector.hRenderer.enabled)
		{
			if (this.m_nGameOverState == -1)
			{
				this.GameSession.Update(fDeltaTime);
			}
			if (this.GameSession.GetCurrentScore() != currentScore)
			{
				this.SetScoreCounter(this.GameSession.GetCurrentScore(), this.m_hScoreCounter);
			}
		}
		for (int num45 = 0; num45 < 5; num45++)
		{
			SplitLogic.ExlopdeUI exlopdeUI2 = this.m_hExplodeCounter[num45];
			SplitLogic.ExlopdeUI.SpriteAnim nSpriteAnim = exlopdeUI2.nSpriteAnim;
			if (nSpriteAnim != SplitLogic.ExlopdeUI.SpriteAnim.Used)
			{
				if (nSpriteAnim == SplitLogic.ExlopdeUI.SpriteAnim.Added)
				{
					exlopdeUI2.fAnimTime += fDeltaTime;
					switch (Mathf.Clamp((int)(exlopdeUI2.fAnimTime / 0.1f), 0, 6))
					{
					case 0:
						exlopdeUI2.SetSprite(2);
						break;
					case 1:
						exlopdeUI2.SetSprite(1);
						break;
					case 2:
						exlopdeUI2.SetSprite(2);
						break;
					case 3:
						exlopdeUI2.SetSprite(1);
						break;
					case 4:
						exlopdeUI2.SetSprite(2);
						break;
					case 5:
						exlopdeUI2.SetSprite(1);
						break;
					case 6:
						exlopdeUI2.SetSprite(0);
						exlopdeUI2.nSpriteAnim = SplitLogic.ExlopdeUI.SpriteAnim.None;
						break;
					}
				}
			}
			else
			{
				exlopdeUI2.fAnimTime += fDeltaTime;
				switch (Mathf.Clamp((int)(exlopdeUI2.fAnimTime / 0.1f), 0, 8))
				{
				case 0:
					exlopdeUI2.SetSprite(2);
					break;
				case 1:
					exlopdeUI2.SetSprite(3);
					break;
				case 2:
					exlopdeUI2.SetSprite(4);
					break;
				case 3:
					exlopdeUI2.SetSprite(5);
					break;
				case 4:
					exlopdeUI2.SetSprite(7);
					break;
				case 5:
					exlopdeUI2.SetSprite(7);
					break;
				case 6:
					exlopdeUI2.SetSprite(7);
					break;
				case 7:
					exlopdeUI2.SetSprite(6);
					break;
				case 8:
					exlopdeUI2.SetSprite(1);
					exlopdeUI2.nSpriteAnim = SplitLogic.ExlopdeUI.SpriteAnim.None;
					break;
				}
			}
		}
		for (int num46 = 0; num46 < 4; num46++)
		{
			SplitLogic.ExplodePreview explodePreview = this.m_hExplodePreview[num46];
			if (explodePreview.nBlockID != -1)
			{
				SplitLogic.ExplodePreview.SpriteAnim nSpriteAnim2 = explodePreview.nSpriteAnim;
				if (nSpriteAnim2 != SplitLogic.ExplodePreview.SpriteAnim.Show)
				{
					if (nSpriteAnim2 == SplitLogic.ExplodePreview.SpriteAnim.Hide)
					{
						explodePreview.fSpriteInterpolator -= fDeltaTime / 0.2f;
						if (explodePreview.fSpriteInterpolator > 0f)
						{
							explodePreview.SetSprite(Mathf.Clamp((int)(explodePreview.fSpriteInterpolator * 4f), 0, 3));
						}
						else
						{
							explodePreview.nBlockID = -1;
							explodePreview.hUI.hRenderer.enabled = false;
							explodePreview.nSpriteAnim = SplitLogic.ExplodePreview.SpriteAnim.None;
						}
					}
				}
				else
				{
					explodePreview.fSpriteInterpolator += fDeltaTime / 0.2f;
					explodePreview.fSpriteInterpolator = Mathf.Min(1f, explodePreview.fSpriteInterpolator);
					explodePreview.SetSprite(Mathf.Clamp((int)(explodePreview.fSpriteInterpolator * 4f), 0, 3));
				}
			}
		}
		if (this.m_nGameOverState != -1)
		{
			this.m_fGameOverStateTimer += fDeltaTime;
			switch (this.m_nGameOverState)
			{
			case 0:
			{
				bool bSplitDirectorInMotion = this.m_bSplitDirectorInMotion;
				int num47 = Mathf.Clamp((int)(this.m_fGameOverStateTimer / 0.04f), 0, 8);
				this.m_hMainCameraParent.hTransitionData.vPosition.y = this.m_hMainCameraParent.vTransitionInitialPos.y + ((num47 % 2 == 0) ? 0f : 2f);
				this.m_hMainCameraParent.hTransform.localPosition = this.m_hMainCameraParent.hTransitionData.vPosition;
				if (this.m_fGameOverStateTimer > 1.5f)
				{
					this.GotoGameOverState(1);
				}
				break;
			}
			case 1:
				if (this.m_fGameOverStateTimer > 2f)
				{
					this.GotoGameOverState(2);
				}
				break;
			case 2:
			{
				SplitLogic.SGScoreDesc sgscoreDesc = this.m_hSaveDataHighScoreList[0];
				if (sgscoreDesc.nScore > 0 && (this.GameSession.GetCurrentScore() > sgscoreDesc.nScore || (this.GameSession.GetCurrentScore() == sgscoreDesc.nScore && this.GameSession.GetSplitCount() < sgscoreDesc.nSplits)))
				{
					this.GotoGameOverState(3);
				}
				else
				{
					this.GotoGameOverState(4);
				}
				break;
			}
			case 3:
				if (this.m_fGameOverStateTimer > 2f && actionDown)
				{
					this.GotoMenuState(SplitLogic.MENUSTATE.TITLESCREEN);
					this.m_hHighScoreMusic.Stop(true, 0f, false);
					this.QueueGameAudio(this.GameScript.gameConfig.ReturnToMenuSound);
				}
				break;
			case 4:
				if (this.m_fGameOverStateTimer > 2f && actionDown)
				{
					this.GotoMenuState(SplitLogic.MENUSTATE.TITLESCREEN);
					this.m_hResultsMusic.Stop(true, 0f, false);
					this.QueueGameAudio(this.GameScript.gameConfig.ReturnToMenuSound);
				}
				break;
			}
		}
		else if (!this.m_bBlockFallInProgress && this.m_hSplitDirector.hRenderer.enabled && this.IsGameOver())
		{
			this.GotoGameOverState(0);
		}
		if (this.m_hSplitDirector.hRenderer.enabled)
		{
			if (this.m_bSplitDirectorInMotion)
			{
				this.m_fSplitDirectorTimer += fDeltaTime;
				int num48 = Mathf.Clamp((int)(this.m_fSplitDirectorTimer / 0.04f), 0, 2);
				this.SetSplitDirectorAnimFrame(this.m_bRequestedVerticalDirector, num48 + 1);
				if (this.m_fSplitDirectorTimer > 0.2f)
				{
					this.m_fSplitDirectorTimer = 0f;
					this.m_bSplitDirectorInMotion = false;
					this.SetSplitDirectorAnimFrame(this.m_bRequestedVerticalDirector, 0);
				}
			}
			if (this.m_nGameOverState == -1 && !this.m_bSplitDirectorInMotion && this.m_bSplitLeftToRight == this.m_bRequestedVerticalDirector)
			{
				this.m_fSplitDirectorTimer = 0f;
				this.m_bSplitDirectorInMotion = true;
				this.m_bRequestedVerticalDirector = !this.m_bRequestedVerticalDirector;
			}
		}
		this.ProcessPlaybackQueue();
	}

	// Token: 0x04001C37 RID: 7223
	private const int MAX_H_DIVIDE = 4;

	// Token: 0x04001C38 RID: 7224
	private const int MAX_V_DIVIDE = 3;

	// Token: 0x04001C39 RID: 7225
	private const float BLOCK_PULSE_TIME = 0.5f;

	// Token: 0x04001C3A RID: 7226
	private const float BLOCK_RAY_LENGTH = 3f;

	// Token: 0x04001C3B RID: 7227
	private static readonly Color[] COLORSCHEME = new Color[]
	{
		new Color(0.39215687f, 0.39215687f, 0.39215687f),
		new Color(0.9019608f, 0.19607843f, 0.50980395f),
		new Color(0.39215687f, 0.88235295f, 0.5882353f),
		new Color(0f, 0.8039216f, 1f),
		new Color(0.8627451f, 0.78431374f, 0.11764706f)
	};

	// Token: 0x04001C3C RID: 7228
	private bool m_bInitiated;

	// Token: 0x04001C3D RID: 7229
	private bool m_bQuitGameRequested;

	// Token: 0x04001C3E RID: 7230
	private int m_nLayerMask;

	// Token: 0x04001C3F RID: 7231
	private int m_nSelectedBlockID = -1;

	// Token: 0x04001C40 RID: 7232
	private int m_nLastSplitBlockID = -1;

	// Token: 0x04001C41 RID: 7233
	private int m_nLastExplodeBlockID = -1;

	// Token: 0x04001C42 RID: 7234
	private int m_nCurrentExplodeCount;

	// Token: 0x04001C43 RID: 7235
	private int m_nNumberBlocksSinceExplodeIncrease;

	// Token: 0x04001C44 RID: 7236
	private float m_fExplodableSelectAnimTime;

	// Token: 0x04001C45 RID: 7237
	private bool m_bExplodableSelectInProgress;

	// Token: 0x04001C46 RID: 7238
	private Vector2 m_hLastExplodeBlockCenter = Vector2.zero;

	// Token: 0x04001C47 RID: 7239
	private bool m_bSilentSelection;

	// Token: 0x04001C48 RID: 7240
	private bool m_bSplitLeftToRight = true;

	// Token: 0x04001C49 RID: 7241
	private float m_fTimeSinceBoardBounce = float.MaxValue;

	// Token: 0x04001C4A RID: 7242
	private float m_fFallingBlockDelay;

	// Token: 0x04001C4B RID: 7243
	private bool m_bBlockFallInProgress;

	// Token: 0x04001C4C RID: 7244
	private int m_nBlockCount;

	// Token: 0x04001C4D RID: 7245
	private int m_nActiveBlockCount;

	// Token: 0x04001C4E RID: 7246
	private int m_nLastCreatedBlockType;

	// Token: 0x04001C4F RID: 7247
	private SplitLogic.BLOCKDESC[] m_hBlockList;

	// Token: 0x04001C50 RID: 7248
	private int[] m_hSortedLookupTable;

	// Token: 0x04001C51 RID: 7249
	private SplitGame GameScript;

	// Token: 0x04001C52 RID: 7250
	private SplitLogic.SGGameSession GameSession;

	// Token: 0x04001C53 RID: 7251
	private SplitUtils.SGGameObject m_hBoard;

	// Token: 0x04001C54 RID: 7252
	private SplitUtils.SGGameObject[] m_hBorderArray;

	// Token: 0x04001C55 RID: 7253
	private SplitUtils.SGGameObject m_hMainCameraParent;

	// Token: 0x04001C56 RID: 7254
	private float m_fPreviewLineTextureOffset;

	// Token: 0x04001C57 RID: 7255
	private SplitUtils.SGGameObject m_hPreviewLine;

	// Token: 0x04001C58 RID: 7256
	private List<SplitLogic.SGScoreDesc> m_hSaveDataHighScoreList = new List<SplitLogic.SGScoreDesc>();

	// Token: 0x04001C59 RID: 7257
	private float m_fIngameMusicPauseTime = -1f;

	// Token: 0x04001C5A RID: 7258
	private float m_fMenuStateTimer;

	// Token: 0x04001C5B RID: 7259
	private SplitLogic.MENUSTATE m_nMenuState = SplitLogic.MENUSTATE.NONE;

	// Token: 0x04001C5C RID: 7260
	private SplitLogic.MENUSTATE m_nPrevMenuState = SplitLogic.MENUSTATE.NONE;

	// Token: 0x04001C5D RID: 7261
	private const int MAINMENU_GAMETITLE = 0;

	// Token: 0x04001C5E RID: 7262
	private const int MAINMENU_STARTGAME = 1;

	// Token: 0x04001C5F RID: 7263
	private const int MAINMENU_HIGHSCORES = 2;

	// Token: 0x04001C60 RID: 7264
	private const int MAINMENU_QUITGAME = 3;

	// Token: 0x04001C61 RID: 7265
	private const int MAINMENU_COPYRIGHT = 4;

	// Token: 0x04001C62 RID: 7266
	private const int MAINMENU_SELECTOR_TOP = 5;

	// Token: 0x04001C63 RID: 7267
	private const int MAINMENU_SELECTOR_BOTTOM = 6;

	// Token: 0x04001C64 RID: 7268
	private const int MAINMENU_PARTCOUNT = 7;

	// Token: 0x04001C65 RID: 7269
	private int m_nMainMenuSelectedIndex = 1;

	// Token: 0x04001C66 RID: 7270
	private SGMenuNavigator m_hMenuNavigator = new SGMenuNavigator(SGMenuNavigator.SelectionWrapMode.Clamp);

	// Token: 0x04001C67 RID: 7271
	private SplitUtils.SGGameObject[] m_hMainMenuPartArray;

	// Token: 0x04001C68 RID: 7272
	private const int PAUSEMENU_BG = 0;

	// Token: 0x04001C69 RID: 7273
	private const int PAUSEMENU_CONTINUE = 1;

	// Token: 0x04001C6A RID: 7274
	private const int PAUSEMENU_ENDGAME = 2;

	// Token: 0x04001C6B RID: 7275
	private const int PAUSEMENU_SELECTOR_TOP = 3;

	// Token: 0x04001C6C RID: 7276
	private const int PAUSEMENU_SELECTOR_BOTTOM = 4;

	// Token: 0x04001C6D RID: 7277
	private const int PAUSEMENU_PARTCOUNT = 5;

	// Token: 0x04001C6E RID: 7278
	private int m_nPauseMenuSelectedIndex = 1;

	// Token: 0x04001C6F RID: 7279
	private SplitUtils.SGGameObject[] m_hPauseMenuPartArray;

	// Token: 0x04001C70 RID: 7280
	private const int HIGHSCORES_BG = 0;

	// Token: 0x04001C71 RID: 7281
	private const int HIGHSCORES_BANNER = 1;

	// Token: 0x04001C72 RID: 7282
	private const int HIGHSCORES_SCORE_TITLE = 2;

	// Token: 0x04001C73 RID: 7283
	private const int HIGHSCORES_SPLITS_TITLE = 3;

	// Token: 0x04001C74 RID: 7284
	private const int HIGHSCORES_SLOT_01_RANK = 4;

	// Token: 0x04001C75 RID: 7285
	private const int HIGHSCORES_SLOT_01_SCORE = 5;

	// Token: 0x04001C76 RID: 7286
	private const int HIGHSCORES_SLOT_01_SPLITS = 6;

	// Token: 0x04001C77 RID: 7287
	private const int HIGHSCORES_PARTCOUNT = 25;

	// Token: 0x04001C78 RID: 7288
	private SplitUtils.SGGameObject[] m_hHighScoresPartArray;

	// Token: 0x04001C79 RID: 7289
	private const int MINIGAME_LINE = 0;

	// Token: 0x04001C7A RID: 7290
	private const int MINIGAME_BALL = 1;

	// Token: 0x04001C7B RID: 7291
	private const int MINIGAME_TEXT_01 = 2;

	// Token: 0x04001C7C RID: 7292
	private const int MINIGAME_TEXT_02 = 3;

	// Token: 0x04001C7D RID: 7293
	private const int MINIGAME_COUNTDOWN = 4;

	// Token: 0x04001C7E RID: 7294
	private const int MINIGAME_PARTCOUNT = 5;

	// Token: 0x04001C7F RID: 7295
	private const int MINIGAMESTATE_INTRO = 0;

	// Token: 0x04001C80 RID: 7296
	private const int MINIGAMESTATE_PLAY = 1;

	// Token: 0x04001C81 RID: 7297
	private const int MINIGAMESTATE_FREEFALL = 2;

	// Token: 0x04001C82 RID: 7298
	private const int MINIGAMESTATE_OUTRO = 3;

	// Token: 0x04001C83 RID: 7299
	private int m_nMiniGameState = -1;

	// Token: 0x04001C84 RID: 7300
	private float m_fMiniGameStateTimer;

	// Token: 0x04001C85 RID: 7301
	private int m_nMiniGameScore;

	// Token: 0x04001C86 RID: 7302
	private int m_nMiniGameBestScore;

	// Token: 0x04001C87 RID: 7303
	private int m_nMiniGameCountdown = -1;

	// Token: 0x04001C88 RID: 7304
	private int m_nMiniGameDifficulty;

	// Token: 0x04001C89 RID: 7305
	private int m_nMiniGameStepAudioIndex;

	// Token: 0x04001C8A RID: 7306
	private int m_nMiniGameDifficultyCounter;

	// Token: 0x04001C8B RID: 7307
	private float m_fMiniGameSinusTimer;

	// Token: 0x04001C8C RID: 7308
	private float m_fMiniGameRandomSinus;

	// Token: 0x04001C8D RID: 7309
	private float m_fMiniGameLineRotation;

	// Token: 0x04001C8E RID: 7310
	private float m_fMiniGameLineHalfWidth = 200f;

	// Token: 0x04001C8F RID: 7311
	private float m_fMiniGameTimeSinceFreeFall;

	// Token: 0x04001C90 RID: 7312
	private float m_fMiniGameGyroInitialRotation;

	// Token: 0x04001C91 RID: 7313
	private float m_fMiniGameBallAngularVelocity;

	// Token: 0x04001C92 RID: 7314
	private float m_fMiniGameTimeSinceDifficultyCount;

	// Token: 0x04001C93 RID: 7315
	private Vector2 m_vMiniGamePrevMousePos = Vector2.zero;

	// Token: 0x04001C94 RID: 7316
	private Vector3 m_vMiniGameBallVelocity = Vector3.zero;

	// Token: 0x04001C95 RID: 7317
	private SplitUtils.SGGameObject m_hMiniGameBallPivot;

	// Token: 0x04001C96 RID: 7318
	private SplitUtils.SGGameObject m_hMiniGameLineParent;

	// Token: 0x04001C97 RID: 7319
	private SplitUtils.SGGameObject[] m_hMiniGamePartArray;

	// Token: 0x04001C98 RID: 7320
	private SplitUtils.SGGameObject m_hMiniGameScoreParent;

	// Token: 0x04001C99 RID: 7321
	private SplitUtils.SGGameObject[] m_hMiniGameScoreCounter;

	// Token: 0x04001C9A RID: 7322
	private SplitUtils.SGGameObject m_hMiniGameBestScoreParent;

	// Token: 0x04001C9B RID: 7323
	private SplitUtils.SGGameObject[] m_hMiniGameBestScoreCounter;

	// Token: 0x04001C9C RID: 7324
	private SplitUtils.SGGameObject[] m_hScoreCounter;

	// Token: 0x04001C9D RID: 7325
	private SplitUtils.SGGameObject[] m_hSplitCounter;

	// Token: 0x04001C9E RID: 7326
	private SplitUtils.SGGameObject m_hScoreCounterTitle;

	// Token: 0x04001C9F RID: 7327
	private SplitUtils.SGGameObject m_hSplitCounterTitle;

	// Token: 0x04001CA0 RID: 7328
	private float m_fSplitDirectorTimer;

	// Token: 0x04001CA1 RID: 7329
	private bool m_bSplitDirectorInMotion;

	// Token: 0x04001CA2 RID: 7330
	private bool m_bRequestedVerticalDirector;

	// Token: 0x04001CA3 RID: 7331
	private SplitUtils.SGGameObject m_hSplitDirector;

	// Token: 0x04001CA4 RID: 7332
	private SplitLogic.ExlopdeUI[] m_hExplodeCounter;

	// Token: 0x04001CA5 RID: 7333
	private SplitLogic.ExplodePreview[] m_hExplodePreview;

	// Token: 0x04001CA6 RID: 7334
	public SplitLogic.PauseButtonUI m_hPauseButton;

	// Token: 0x04001CA7 RID: 7335
	private const int GAMEOVERSTATE_GAMEOVER = 0;

	// Token: 0x04001CA8 RID: 7336
	private const int GAMEOVERSTATE_NOMORESPLITS = 1;

	// Token: 0x04001CA9 RID: 7337
	private const int GAMEOVERSTATE_STATS = 2;

	// Token: 0x04001CAA RID: 7338
	private const int GAMEOVERSTATE_HISCORE = 3;

	// Token: 0x04001CAB RID: 7339
	private const int GAMEOVERSTATE_CONTINUE = 4;

	// Token: 0x04001CAC RID: 7340
	private int m_nGameOverState = -1;

	// Token: 0x04001CAD RID: 7341
	private float m_fGameOverStateTimer;

	// Token: 0x04001CAE RID: 7342
	private const int GAMERESULT_BG = 0;

	// Token: 0x04001CAF RID: 7343
	private const int GAMERESULT_BANNER_01 = 1;

	// Token: 0x04001CB0 RID: 7344
	private const int GAMERESULT_BANNER_02 = 2;

	// Token: 0x04001CB1 RID: 7345
	private const int GAMERESULT_BANNER_03 = 3;

	// Token: 0x04001CB2 RID: 7346
	private const int GAMERESULT_NOMORESPLITS = 4;

	// Token: 0x04001CB3 RID: 7347
	private const int GAMERESULT_SCORE_TITLE = 5;

	// Token: 0x04001CB4 RID: 7348
	private const int GAMERESULT_SPLITS_TITLE = 6;

	// Token: 0x04001CB5 RID: 7349
	private const int GAMERESULT_SCORE_VALUE = 7;

	// Token: 0x04001CB6 RID: 7350
	private const int GAMERESULT_SPLITS_VALUE = 8;

	// Token: 0x04001CB7 RID: 7351
	private const int GAMERESULT_NEW_HIGHSCORE = 9;

	// Token: 0x04001CB8 RID: 7352
	private const int GAMERESULT_NEW_HIGHSCORE_BG = 10;

	// Token: 0x04001CB9 RID: 7353
	private const int GAMERESULT_PARTCOUNT = 11;

	// Token: 0x04001CBA RID: 7354
	private SplitUtils.SGGameObject[] m_hGameResultPartArray;

	// Token: 0x04001CBB RID: 7355
	private SGScriptAudio m_hMainMenuMusic = new SGScriptAudio();

	// Token: 0x04001CBC RID: 7356
	private SGScriptAudio m_hIngameMusic = new SGScriptAudio();

	// Token: 0x04001CBD RID: 7357
	private SGScriptAudio m_hResultsMusic = new SGScriptAudio();

	// Token: 0x04001CBE RID: 7358
	private SGScriptAudio m_hHighScoreMusic = new SGScriptAudio();

	// Token: 0x04001CBF RID: 7359
	private List<SGScriptAudio> m_hGameAudioPlaybackQueue = new List<SGScriptAudio>();

	// Token: 0x04001CC0 RID: 7360
	private List<SGScriptAudio> m_hGameAudioPlaybackPriority = new List<SGScriptAudio>();

	// Token: 0x04001CC1 RID: 7361
	private const int GAMEMATERIAL_CROSS = 0;

	// Token: 0x04001CC2 RID: 7362
	private const int GAMEMATERIAL_SPLIT = 1;

	// Token: 0x04001CC3 RID: 7363
	private const int GAMEMATERIAL_NOSPLIT = 2;

	// Token: 0x04001CC4 RID: 7364
	private const int GAMEMATERIAL_NOCROSS = 3;

	// Token: 0x04001CC5 RID: 7365
	private const int GAMEMATERIAL_DIRECTOR = 4;

	// Token: 0x04001CC6 RID: 7366
	private const int GAMEMATERIAL_TITLESCREEN = 5;

	// Token: 0x04001CC7 RID: 7367
	private const int GAMEMATERIAL_BLOCK = 6;

	// Token: 0x04001CC8 RID: 7368
	private const int GAMEMATERIAL_DIVIDER = 7;

	// Token: 0x04001CC9 RID: 7369
	private const int GAMEMATERIAL_SELECTOR = 8;

	// Token: 0x04001CCA RID: 7370
	private const int GAMEMATERIAL_PREVIEWLINE = 9;

	// Token: 0x04001CCB RID: 7371
	private const int GAMEMATERIAL_PREVIEWLINE_NOSPLIT = 10;

	// Token: 0x04001CCC RID: 7372
	private const int GAMEMATERIAL_NUMBERS = 11;

	// Token: 0x04001CCD RID: 7373
	private const int GAMEMATERIAL_MENU_BG = 12;

	// Token: 0x04001CCE RID: 7374
	private const int GAMEMATERIAL_PREVIEWEXPLODE = 13;

	// Token: 0x04001CCF RID: 7375
	private const int GAMEMATERIAL_EXPLODE_NOSPLIT = 14;

	// Token: 0x04001CD0 RID: 7376
	private const int GAMEMATERIAL_COUNT = 15;

	// Token: 0x04001CD1 RID: 7377
	private Material[] m_hGameMaterialInstances;

	// Token: 0x04001CD2 RID: 7378
	private List<int> m_hHitBlockIDCache = new List<int>(16);

	// Token: 0x04001CD3 RID: 7379
	private float m_fIngameCursorInputX;

	// Token: 0x04001CD4 RID: 7380
	private float m_fIngameCursorInputY;

	// Token: 0x020004B3 RID: 1203
	public enum DIRECTION
	{
		// Token: 0x04002DDA RID: 11738
		UP,
		// Token: 0x04002DDB RID: 11739
		DOWN,
		// Token: 0x04002DDC RID: 11740
		LEFT,
		// Token: 0x04002DDD RID: 11741
		RIGHT
	}

	// Token: 0x020004B4 RID: 1204
	public struct BLOCKNEIGHBOURS
	{
		// Token: 0x0600209F RID: 8351 RVA: 0x000F9DD0 File Offset: 0x000F7FD0
		public void Clear()
		{
			this.nU = (this.nD = (this.nL = (this.nR = -1)));
		}

		// Token: 0x04002DDE RID: 11742
		public int nU;

		// Token: 0x04002DDF RID: 11743
		public int nD;

		// Token: 0x04002DE0 RID: 11744
		public int nL;

		// Token: 0x04002DE1 RID: 11745
		public int nR;
	}

	// Token: 0x020004B5 RID: 1205
	public struct BLOCKDESC
	{
		// Token: 0x060020A0 RID: 8352 RVA: 0x000F9E00 File Offset: 0x000F8000
		public void UpdateBlockRects()
		{
			this.hWorldRect.x = this.fX - this.fWidth * 0.5f;
			this.hWorldRect.y = this.fY - this.fHeight * 0.5f;
			this.hWorldRect.width = this.fWidth;
			this.hWorldRect.height = this.fHeight;
			this.hAdjacentRectH = this.hWorldRect;
			this.hAdjacentRectH.x = this.hAdjacentRectH.x - 2f;
			this.hAdjacentRectH.y = this.hAdjacentRectH.y + 2f;
			this.hAdjacentRectH.width = this.hAdjacentRectH.width + 4f;
			this.hAdjacentRectH.height = this.hAdjacentRectH.height - 4f;
			this.hAdjacentRectV = this.hWorldRect;
			this.hAdjacentRectV.x = this.hAdjacentRectV.x + 2f;
			this.hAdjacentRectV.y = this.hAdjacentRectV.y - 2f;
			this.hAdjacentRectV.width = this.hAdjacentRectV.width - 4f;
			this.hAdjacentRectV.height = this.hAdjacentRectV.height + 4f;
		}

		// Token: 0x04002DE2 RID: 11746
		public bool bInPlay;

		// Token: 0x04002DE3 RID: 11747
		public bool bFalling;

		// Token: 0x04002DE4 RID: 11748
		public float fX;

		// Token: 0x04002DE5 RID: 11749
		public float fY;

		// Token: 0x04002DE6 RID: 11750
		public float fWidth;

		// Token: 0x04002DE7 RID: 11751
		public float fHeight;

		// Token: 0x04002DE8 RID: 11752
		public float fVelocity;

		// Token: 0x04002DE9 RID: 11753
		public float fFallDist;

		// Token: 0x04002DEA RID: 11754
		public float fPulseTime;

		// Token: 0x04002DEB RID: 11755
		public int nInitialCountDown;

		// Token: 0x04002DEC RID: 11756
		public int nCurrentCountDown;

		// Token: 0x04002DED RID: 11757
		public int nDivideHorz;

		// Token: 0x04002DEE RID: 11758
		public int nDivideVert;

		// Token: 0x04002DEF RID: 11759
		public int nCurrentGameMaterialID;

		// Token: 0x04002DF0 RID: 11760
		public SplitUtils.SGGameObject hBlockInst;

		// Token: 0x04002DF1 RID: 11761
		public SplitUtils.SGGameObject hBlockParent;

		// Token: 0x04002DF2 RID: 11762
		public SplitUtils.SGGameObject hBlockBackground;

		// Token: 0x04002DF3 RID: 11763
		public SplitUtils.SGGameObject hBlockDigitParent;

		// Token: 0x04002DF4 RID: 11764
		public SplitUtils.SGGameObject[] hBlockLineArray;

		// Token: 0x04002DF5 RID: 11765
		public SplitUtils.SGGameObject[] hBlockDigitArray;

		// Token: 0x04002DF6 RID: 11766
		public Rect hWorldRect;

		// Token: 0x04002DF7 RID: 11767
		public Rect hAdjacentRectH;

		// Token: 0x04002DF8 RID: 11768
		public Rect hAdjacentRectV;

		// Token: 0x04002DF9 RID: 11769
		public bool bActiveCollider;

		// Token: 0x04002DFA RID: 11770
		public BoxCollider hBoxCollider;

		// Token: 0x04002DFB RID: 11771
		public SplitLogic.BLOCKNEIGHBOURS hSameSizeNeighbours;

		// Token: 0x04002DFC RID: 11772
		public SplitLogic.BLOCKNEIGHBOURS hSelectionNeighbours;
	}

	// Token: 0x020004B6 RID: 1206
	public class SGScoreDesc
	{
		// Token: 0x04002DFD RID: 11773
		public int nScore;

		// Token: 0x04002DFE RID: 11774
		public int nSplits;
	}

	// Token: 0x020004B7 RID: 1207
	public class ScoreDescComparer : IComparer<SplitLogic.SGScoreDesc>
	{
		// Token: 0x060020A2 RID: 8354 RVA: 0x000F9F44 File Offset: 0x000F8144
		int IComparer<SplitLogic.SGScoreDesc>.Compare(SplitLogic.SGScoreDesc x, SplitLogic.SGScoreDesc y)
		{
			int num = x.nScore.CompareTo(y.nScore);
			if (num == 0)
			{
				return x.nSplits.CompareTo(y.nSplits);
			}
			if (num != -1)
			{
				return -1;
			}
			return 1;
		}
	}

	// Token: 0x020004B8 RID: 1208
	private enum MENUSTATE
	{
		// Token: 0x04002E00 RID: 11776
		NONE = -1,
		// Token: 0x04002E01 RID: 11777
		TITLESCREEN,
		// Token: 0x04002E02 RID: 11778
		HIGHSCORES,
		// Token: 0x04002E03 RID: 11779
		MINIGAME,
		// Token: 0x04002E04 RID: 11780
		PAUSE
	}

	// Token: 0x020004B9 RID: 1209
	private class ExlopdeUI
	{
		// Token: 0x060020A4 RID: 8356 RVA: 0x000F9F88 File Offset: 0x000F8188
		public void SetSprite(int nFrame)
		{
			float num = ((nFrame < 8) ? 0.5f : 0f);
			SplitUtils.GameObjectHandler.SetPolygonUV(this.hUI.hMesh, 0.125f, 0.5f, (float)(nFrame % 8) * 0.125f, num);
		}

		// Token: 0x04002E05 RID: 11781
		public SplitUtils.SGGameObject hUI;

		// Token: 0x04002E06 RID: 11782
		public float fAnimTime = float.MaxValue;

		// Token: 0x04002E07 RID: 11783
		public SplitLogic.ExlopdeUI.SpriteAnim nSpriteAnim;

		// Token: 0x02000539 RID: 1337
		public enum SpriteAnim
		{
			// Token: 0x0400302B RID: 12331
			None,
			// Token: 0x0400302C RID: 12332
			Used,
			// Token: 0x0400302D RID: 12333
			Added
		}
	}

	// Token: 0x020004BA RID: 1210
	private class ExplodePreview
	{
		// Token: 0x060020A6 RID: 8358 RVA: 0x000F9FDF File Offset: 0x000F81DF
		public void SetSprite(int nFrame)
		{
			SplitUtils.GameObjectHandler.SetPolygonUV(this.hUI.hMesh, 0.25f, 1f, (float)nFrame * 0.25f, 0f);
		}

		// Token: 0x04002E08 RID: 11784
		public int nBlockID = -1;

		// Token: 0x04002E09 RID: 11785
		public SplitUtils.SGGameObject hUI;

		// Token: 0x04002E0A RID: 11786
		public float fSpriteInterpolator;

		// Token: 0x04002E0B RID: 11787
		public SplitLogic.ExplodePreview.SpriteAnim nSpriteAnim;

		// Token: 0x0200053A RID: 1338
		public enum SpriteAnim
		{
			// Token: 0x0400302F RID: 12335
			None,
			// Token: 0x04003030 RID: 12336
			Show,
			// Token: 0x04003031 RID: 12337
			Hide
		}
	}

	// Token: 0x020004BB RID: 1211
	public class PauseButtonUI
	{
		// Token: 0x060020A8 RID: 8360 RVA: 0x000FA018 File Offset: 0x000F8218
		public void Init(SplitUtils.SGGameObject hUI)
		{
			this.m_hUI = hUI;
			SplitUtils.GameObjectHandler.CloneMesh(hUI);
			SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hUI.hMesh, 0.5f, 1f, 0f, 0f);
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x000FA04C File Offset: 0x000F824C
		public void Reset()
		{
			this.m_bSelected = false;
			this.m_nLastSelectedBlockID = -1;
			this.m_hUI.hRenderer.enabled = false;
			SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hUI.hMesh, 0.5f, 1f, 0f, 0f);
		}

		// Token: 0x060020AA RID: 8362 RVA: 0x000FA09D File Offset: 0x000F829D
		public bool IsSelected()
		{
			return this.m_bSelected;
		}

		// Token: 0x060020AB RID: 8363 RVA: 0x000FA0A5 File Offset: 0x000F82A5
		public void SetVisible(bool bVisible)
		{
			this.m_hUI.hRenderer.enabled = bVisible;
		}

		// Token: 0x060020AC RID: 8364 RVA: 0x000FA0B8 File Offset: 0x000F82B8
		public void Select(int nSelectedBlockID)
		{
			this.m_bSelected = true;
			this.m_nLastSelectedBlockID = nSelectedBlockID;
			SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hUI.hMesh, 0.5f, 1f, 0.5f, 0f);
		}

		// Token: 0x060020AD RID: 8365 RVA: 0x000FA0ED File Offset: 0x000F82ED
		public int Deselect()
		{
			int nLastSelectedBlockID = this.m_nLastSelectedBlockID;
			this.m_bSelected = false;
			this.m_nLastSelectedBlockID = -1;
			SplitUtils.GameObjectHandler.SetPolygonUV(this.m_hUI.hMesh, 0.5f, 1f, 0f, 0f);
			return nLastSelectedBlockID;
		}

		// Token: 0x04002E0C RID: 11788
		private bool m_bSelected;

		// Token: 0x04002E0D RID: 11789
		private int m_nLastSelectedBlockID = -1;

		// Token: 0x04002E0E RID: 11790
		private SplitUtils.SGGameObject m_hUI;
	}

	// Token: 0x020004BC RID: 1212
	public class SPLITSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x060020AF RID: 8367 RVA: 0x000FA138 File Offset: 0x000F8338
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			int num = hBinaryReader.ReadInt32();
			this.hHighScoreList.Clear();
			this.hHighScoreList.Capacity = num;
			for (int i = 0; i < num; i++)
			{
				SplitLogic.SGScoreDesc sgscoreDesc = new SplitLogic.SGScoreDesc();
				sgscoreDesc.nScore = hBinaryReader.ReadInt32();
				sgscoreDesc.nSplits = hBinaryReader.ReadInt32();
				this.hHighScoreList.Add(sgscoreDesc);
			}
		}

		// Token: 0x060020B0 RID: 8368 RVA: 0x000FA19C File Offset: 0x000F839C
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			int count = this.hHighScoreList.Count;
			hBinaryWriter.Write(count);
			for (int i = 0; i < count; i++)
			{
				hBinaryWriter.Write(this.hHighScoreList[i].nScore);
				hBinaryWriter.Write(this.hHighScoreList[i].nSplits);
			}
		}

		// Token: 0x04002E0F RID: 11791
		public List<SplitLogic.SGScoreDesc> hHighScoreList = new List<SplitLogic.SGScoreDesc>();
	}

	// Token: 0x020004BD RID: 1213
	private static class GameRuleSet
	{
		// Token: 0x060020B2 RID: 8370 RVA: 0x000FA209 File Offset: 0x000F8409
		public static void SetDefault()
		{
			SplitLogic.GameRuleSet.l_nRuleFlags = 0;
			SplitLogic.GameRuleSet.l_nRuleFlags |= 4;
			SplitLogic.GameRuleSet.l_nRuleFlags |= 2;
			SplitLogic.GameRuleSet.l_nNewBlockSize = 1;
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x000FA22F File Offset: 0x000F842F
		public static bool UseGravity()
		{
			return (SplitLogic.GameRuleSet.l_nRuleFlags & 2) != 0;
		}

		// Token: 0x060020B4 RID: 8372 RVA: 0x000FA23B File Offset: 0x000F843B
		public static bool IdentifyCrosses()
		{
			return (SplitLogic.GameRuleSet.l_nRuleFlags & 4) != 0;
		}

		// Token: 0x060020B5 RID: 8373 RVA: 0x000FA248 File Offset: 0x000F8448
		public static int GetNewBlockSize(bool bIndex = false)
		{
			int num = 0;
			switch (SplitLogic.GameRuleSet.l_nNewBlockSize)
			{
			case 1:
				num = 99;
				break;
			case 2:
				num = 2;
				break;
			case 3:
				num = 4;
				break;
			case 4:
				num = 8;
				break;
			}
			if (!bIndex)
			{
				return num;
			}
			return SplitLogic.GameRuleSet.l_nNewBlockSize;
		}

		// Token: 0x04002E10 RID: 11792
		public const int COUNTDOWN_SPLITS = 4;

		// Token: 0x04002E11 RID: 11793
		private const int RULEFLAG_GRAVITY = 2;

		// Token: 0x04002E12 RID: 11794
		private const int RULEFLAG_CROSSES = 4;

		// Token: 0x04002E13 RID: 11795
		private static int l_nRuleFlags;

		// Token: 0x04002E14 RID: 11796
		private static int l_nNewBlockSize;
	}

	// Token: 0x020004BE RID: 1214
	private class SGGameSession
	{
		// Token: 0x060020B7 RID: 8375 RVA: 0x000FA298 File Offset: 0x000F8498
		public void Restart()
		{
			this.m_nSplitCount = 0;
			this.m_nCurrentScore = 0;
			this.m_fSessionTime = 0f;
			this.m_bSessionDataProcessed = false;
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x000FA2BA File Offset: 0x000F84BA
		public int GetSplitCount()
		{
			return this.m_nSplitCount;
		}

		// Token: 0x060020B9 RID: 8377 RVA: 0x000FA2C2 File Offset: 0x000F84C2
		public int GetCurrentScore()
		{
			return this.m_nCurrentScore;
		}

		// Token: 0x060020BA RID: 8378 RVA: 0x000FA2CA File Offset: 0x000F84CA
		public void Update(float fDeltaTime)
		{
			this.m_fSessionTime += fDeltaTime;
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x000FA2DA File Offset: 0x000F84DA
		public void ReportGameEvent(int nEvent)
		{
			this.ReportGameEvent(nEvent, -1);
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x000FA2E4 File Offset: 0x000F84E4
		public void ReportGameEvent(int nEvent, int nData)
		{
			switch (nEvent)
			{
			case 0:
				this.m_nSplitCount++;
				this.m_nCurrentScore++;
				this.m_nSplitCount = Mathf.Min(this.m_nSplitCount, 9999);
				FuzzyAchievementHandler.ReportSplit2Score(this.m_nSplitCount, true);
				break;
			case 1:
				this.m_nCurrentScore++;
				break;
			case 2:
				if (nData > 1)
				{
					this.m_nCurrentScore += nData;
				}
				else
				{
					this.m_nCurrentScore++;
				}
				break;
			case 3:
				this.m_nCurrentScore += nData;
				break;
			case 4:
				this.m_nCurrentScore += nData;
				break;
			}
			this.m_nCurrentScore = Mathf.Min(this.m_nCurrentScore, 99999999);
		}

		// Token: 0x04002E15 RID: 11797
		public const int GAME_EVENT_SPLIT = 0;

		// Token: 0x04002E16 RID: 11798
		public const int GAME_EVENT_CROSSBLOCK = 1;

		// Token: 0x04002E17 RID: 11799
		public const int GAME_EVENT_BLOCK_COUNTDOWN = 2;

		// Token: 0x04002E18 RID: 11800
		public const int GAME_EVENT_BLOCK_LANDING = 3;

		// Token: 0x04002E19 RID: 11801
		public const int GAME_EVENT_BLOCK_CLEARED = 4;

		// Token: 0x04002E1A RID: 11802
		private int m_nSplitCount;

		// Token: 0x04002E1B RID: 11803
		private int m_nCurrentScore;

		// Token: 0x04002E1C RID: 11804
		private float m_fSessionTime;

		// Token: 0x04002E1D RID: 11805
		private bool m_bSessionDataProcessed;
	}
}
