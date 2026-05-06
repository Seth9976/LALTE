using System;
using UnityEngine;

// Token: 0x020001AE RID: 430
[CreateAssetMenu(fileName = "New Mini Game Maze Config", menuName = "Perspective Asset/Config/Mini Game Maze Config", order = -500)]
public class MiniGameMazeConfig : ScriptableObject
{
	// Token: 0x0600168F RID: 5775 RVA: 0x000CC698 File Offset: 0x000CA898
	public MiniGameMazeConfig.MazeCharacterInfo GetCharacterInfo(MiniGameMaze.CharacterID nCharacterID)
	{
		switch (nCharacterID)
		{
		case MiniGameMaze.CharacterID.Lorelei:
			return this.lorelei;
		case MiniGameMaze.CharacterID.Renzo:
			return this.renzo;
		case MiniGameMaze.CharacterID.Rudi:
			return this.rudi;
		case MiniGameMaze.CharacterID.Ghost:
			return this.ghost;
		case MiniGameMaze.CharacterID.Lorenzo:
			return this.lorenzo;
		default:
			return null;
		}
	}

	// Token: 0x06001690 RID: 5776 RVA: 0x000CC6E8 File Offset: 0x000CA8E8
	public MiniGameMazeConfig.LevelSettings GetLevelSettings(int nLevel)
	{
		switch (nLevel)
		{
		case 0:
			return this.level1;
		case 1:
			return this.level2;
		case 2:
			return this.level3;
		case 3:
			return this.level4;
		case 4:
			return this.level5;
		case 5:
			return this.level6;
		case 6:
			return this.level7;
		case 7:
			return this.level8;
		case 8:
			return this.level9;
		default:
			return this.level9;
		}
	}

	// Token: 0x06001691 RID: 5777 RVA: 0x000CC768 File Offset: 0x000CA968
	public bool GetCharacterSetting<SettingSubType>(MiniGameMaze.CharacterID nCharacter, int nLevel, out SettingSubType hSettingOut) where SettingSubType : MiniGameMazeConfig.CharacterLevelSettingsCommon
	{
		MiniGameMazeConfig.LevelSettings levelSettings = this.GetLevelSettings(nLevel);
		hSettingOut = default(SettingSubType);
		switch (nCharacter)
		{
		case MiniGameMaze.CharacterID.Lorelei:
			hSettingOut = levelSettings.lorelei as SettingSubType;
			break;
		case MiniGameMaze.CharacterID.Renzo:
			hSettingOut = levelSettings.renzo as SettingSubType;
			break;
		case MiniGameMaze.CharacterID.Rudi:
			hSettingOut = levelSettings.rudi as SettingSubType;
			break;
		case MiniGameMaze.CharacterID.Ghost:
			hSettingOut = levelSettings.ghost as SettingSubType;
			break;
		case MiniGameMaze.CharacterID.Lorenzo:
			hSettingOut = levelSettings.lorenzo as SettingSubType;
			break;
		}
		return hSettingOut != null;
	}

	// Token: 0x06001692 RID: 5778 RVA: 0x000CC824 File Offset: 0x000CAA24
	public bool HasDoor(MiniGameMaze.Direction nDirection, int nTileX, int nTileY)
	{
		MiniGameMazeMap.CorrectForPathModifier(ref nDirection, ref nTileX, ref nTileY);
		int i = 0;
		int num = this.doors.Length;
		while (i < num)
		{
			MiniGameMazeConfig.Door door = this.doors[i];
			if (door.tileX == nTileX && door.tileY == nTileY && door.direction == nDirection)
			{
				return true;
			}
			i++;
		}
		return false;
	}

	// Token: 0x04001B37 RID: 6967
	public float deadZone = 0.25f;

	// Token: 0x04001B38 RID: 6968
	public bool useNewTurnCode = true;

	// Token: 0x04001B39 RID: 6969
	public bool debugNoDeath;

	// Token: 0x04001B3A RID: 6970
	public bool debugInfiniteLives;

	// Token: 0x04001B3B RID: 6971
	public bool respawnEnemiesOnDeath = true;

	// Token: 0x04001B3C RID: 6972
	public float allClearDisplayTime = 5f;

	// Token: 0x04001B3D RID: 6973
	public float lifeLostBlackTransitionTime = 2f;

	// Token: 0x04001B3E RID: 6974
	public int defaultNumExtraLives = 3;

	// Token: 0x04001B3F RID: 6975
	public Vector2Int scoreUIPosition;

	// Token: 0x04001B40 RID: 6976
	public int scoreUIFirstScorePadding = 3;

	// Token: 0x04001B41 RID: 6977
	public int scoreUILineOffset = 12;

	// Token: 0x04001B42 RID: 6978
	public Vector2Int scoreUIDiscOffset;

	// Token: 0x04001B43 RID: 6979
	public Vector2Int scoreUICoffeeOffset;

	// Token: 0x04001B44 RID: 6980
	public Vector2Int scoreUIKeyOffset;

	// Token: 0x04001B45 RID: 6981
	public Vector2Int scoreUIEyeOffset;

	// Token: 0x04001B46 RID: 6982
	public MiniGameMazeConfig.MenuData menu;

	// Token: 0x04001B47 RID: 6983
	public MiniGameMazeConfig.PauseMenu pauseMenu;

	// Token: 0x04001B48 RID: 6984
	public MiniGameMazeConfig.IngameUI ingameUI;

	// Token: 0x04001B49 RID: 6985
	public MiniGameMazeConfig.IngameScoreScreenUI ingameScoreScreenUI;

	// Token: 0x04001B4A RID: 6986
	[Header("Audio")]
	public AudioPreset loreleiDie;

	// Token: 0x04001B4B RID: 6987
	public AudioPreset enemyDie;

	// Token: 0x04001B4C RID: 6988
	public AudioPreset loreleiStep;

	// Token: 0x04001B4D RID: 6989
	public AudioPreset backgroundMusic;

	// Token: 0x04001B4E RID: 6990
	public AudioPreset windowTeleportSound;

	// Token: 0x04001B4F RID: 6991
	public AudioPreset windowBreakOnEyesSound;

	// Token: 0x04001B50 RID: 6992
	public AudioPreset windowRepairSound;

	// Token: 0x04001B51 RID: 6993
	public AudioPreset gameOverSound;

	// Token: 0x04001B52 RID: 6994
	public AudioPreset finalScoreSound;

	// Token: 0x04001B53 RID: 6995
	public AudioPreset getReadySound;

	// Token: 0x04001B54 RID: 6996
	public AudioPreset levelCompleteJingle;

	// Token: 0x04001B55 RID: 6997
	public AudioPreset gameCompleteJingle;

	// Token: 0x04001B56 RID: 6998
	public AudioPreset graveMissionStart;

	// Token: 0x04001B57 RID: 6999
	public Material material;

	// Token: 0x04001B58 RID: 7000
	public readonly Vector2Int tileSize = new Vector2Int(10, 10);

	// Token: 0x04001B59 RID: 7001
	public readonly Vector2Int numTiles = new Vector2Int(15, 15);

	// Token: 0x04001B5A RID: 7002
	public Texture2D maze;

	// Token: 0x04001B5B RID: 7003
	public Vector2Int playingFieldPosition;

	// Token: 0x04001B5C RID: 7004
	[Header("Windows")]
	public float windowTeleportPauseTime = -1f;

	// Token: 0x04001B5D RID: 7005
	public float windowsAnimationTime = 1f;

	// Token: 0x04001B5E RID: 7006
	public int[] windowsAnimationFrames = new int[0];

	// Token: 0x04001B5F RID: 7007
	public Texture2D windowsAnimationSheet;

	// Token: 0x04001B60 RID: 7008
	public bool breakAllWindowsOnLastEye = true;

	// Token: 0x04001B61 RID: 7009
	[Header("Caracters")]
	public float killEnemyPauseTime = -1f;

	// Token: 0x04001B62 RID: 7010
	public int subtractCollisionWidth;

	// Token: 0x04001B63 RID: 7011
	public int subtractCollisionHeight;

	// Token: 0x04001B64 RID: 7012
	public int subtractCollisionWidthGlasses = 2;

	// Token: 0x04001B65 RID: 7013
	public int subtractCollisionHeightGlasses = 2;

	// Token: 0x04001B66 RID: 7014
	public int loreleiInvinsibleBlinkFrequency = 3;

	// Token: 0x04001B67 RID: 7015
	public float loreleiInvinsibleTime = 5f;

	// Token: 0x04001B68 RID: 7016
	public float loreleiDeathAnimationPreFreezeTime = 0.2f;

	// Token: 0x04001B69 RID: 7017
	public float loreleiDeathAnimationTime = 1f;

	// Token: 0x04001B6A RID: 7018
	public float loreleiDeathAnimationPostFreezeFrameTime = 0.2f;

	// Token: 0x04001B6B RID: 7019
	public int loreleiDeathAnimationOffset;

	// Token: 0x04001B6C RID: 7020
	public float loreleiStuckLorenzoSpawnTime = 5f;

	// Token: 0x04001B6D RID: 7021
	public bool loreleiStuckSpawnGhost = true;

	// Token: 0x04001B6E RID: 7022
	[Min(1f)]
	public int spriteAnimFrameRate = 10;

	// Token: 0x04001B6F RID: 7023
	public MiniGameMazeConfig.MazeCharacterInfo lorelei = new MiniGameMazeConfig.MazeCharacterInfo();

	// Token: 0x04001B70 RID: 7024
	public MiniGameMazeConfig.MazeCharacterInfoRudi rudi = new MiniGameMazeConfig.MazeCharacterInfoRudi();

	// Token: 0x04001B71 RID: 7025
	public MiniGameMazeConfig.MazeCharacterInfoGhost ghost = new MiniGameMazeConfig.MazeCharacterInfoGhost();

	// Token: 0x04001B72 RID: 7026
	public MiniGameMazeConfig.MazeCharacterInfoRenzo renzo = new MiniGameMazeConfig.MazeCharacterInfoRenzo();

	// Token: 0x04001B73 RID: 7027
	public MiniGameMazeConfig.MazeCharacterInfoLorenzo lorenzo = new MiniGameMazeConfig.MazeCharacterInfoLorenzo();

	// Token: 0x04001B74 RID: 7028
	[Header("Per Level Settings")]
	public MiniGameMazeConfig.LevelSettings level1 = new MiniGameMazeConfig.LevelSettings();

	// Token: 0x04001B75 RID: 7029
	public MiniGameMazeConfig.LevelSettings level2 = new MiniGameMazeConfig.LevelSettings();

	// Token: 0x04001B76 RID: 7030
	public MiniGameMazeConfig.LevelSettings level3 = new MiniGameMazeConfig.LevelSettings();

	// Token: 0x04001B77 RID: 7031
	public MiniGameMazeConfig.LevelSettings level4 = new MiniGameMazeConfig.LevelSettings();

	// Token: 0x04001B78 RID: 7032
	public MiniGameMazeConfig.LevelSettings level5 = new MiniGameMazeConfig.LevelSettings();

	// Token: 0x04001B79 RID: 7033
	public MiniGameMazeConfig.LevelSettings level6 = new MiniGameMazeConfig.LevelSettings();

	// Token: 0x04001B7A RID: 7034
	public MiniGameMazeConfig.LevelSettings level7 = new MiniGameMazeConfig.LevelSettings();

	// Token: 0x04001B7B RID: 7035
	public MiniGameMazeConfig.LevelSettings level8 = new MiniGameMazeConfig.LevelSettings();

	// Token: 0x04001B7C RID: 7036
	public MiniGameMazeConfig.LevelSettings level9 = new MiniGameMazeConfig.LevelSettings();

	// Token: 0x04001B7D RID: 7037
	[Header("Doors")]
	public float doorsTimeToOpen = -1f;

	// Token: 0x04001B7E RID: 7038
	public AudioPreset doorsOpenSound;

	// Token: 0x04001B7F RID: 7039
	public Color doorsEmissive01 = new Color(0f, 0f, 0f, 0.5f);

	// Token: 0x04001B80 RID: 7040
	public Color doorsEmissive02 = new Color(0f, 0f, 0f, 0.85f);

	// Token: 0x04001B81 RID: 7041
	public float doorsEmissiveFrequency = 12f;

	// Token: 0x04001B82 RID: 7042
	public Texture2D doorsOpenSpriteAtlas;

	// Token: 0x04001B83 RID: 7043
	public int doorsOpenAnimationFrames = 5;

	// Token: 0x04001B84 RID: 7044
	public int doorsOpenScore = 100;

	// Token: 0x04001B85 RID: 7045
	public bool doorsOpenShowScorePopup = true;

	// Token: 0x04001B86 RID: 7046
	public MiniGameMazeConfig.Door[] doors = new MiniGameMazeConfig.Door[0];

	// Token: 0x04001B87 RID: 7047
	[Header("Opened walls")]
	public Color openedWallsEmissive01 = new Color(0f, 0f, 0f, 0.5f);

	// Token: 0x04001B88 RID: 7048
	public Color openedWallsEmissive02 = new Color(0f, 0f, 0f, 0.85f);

	// Token: 0x04001B89 RID: 7049
	public float openedWallsEmissiveFrequency = 12f;

	// Token: 0x04001B8A RID: 7050
	public float openedWallsTime = 10f;

	// Token: 0x04001B8B RID: 7051
	public Texture2D openingWallSpriteAtlas;

	// Token: 0x04001B8C RID: 7052
	public int openingWallsAnimationFrames = 9;

	// Token: 0x04001B8D RID: 7053
	public Texture2D openedWallSpriteAtlas;

	// Token: 0x04001B8E RID: 7054
	public int openedWallAnimationFrames = 9;

	// Token: 0x04001B8F RID: 7055
	public int openedWallAnimationFrameRate = 9;

	// Token: 0x04001B90 RID: 7056
	public float openedWallsBlinkFrequency = 12f;

	// Token: 0x04001B91 RID: 7057
	public AudioPreset openedWallsOpenSound;

	// Token: 0x04001B92 RID: 7058
	public AudioPreset openedWallsCloseSound;

	// Token: 0x04001B93 RID: 7059
	[Header("Pickups")]
	public bool showBonusCount = true;

	// Token: 0x04001B94 RID: 7060
	public int popupAnimationOffet = 10;

	// Token: 0x04001B95 RID: 7061
	public float popupAnimationWait = 0.25f;

	// Token: 0x04001B96 RID: 7062
	public float popupAnimationTime = 0.5f;

	// Token: 0x04001B97 RID: 7063
	public float popupScoreTime = 1f;

	// Token: 0x04001B98 RID: 7064
	public bool freezeOnScorePopup;

	// Token: 0x04001B99 RID: 7065
	[Header("Key")]
	public int keyPoints = 100;

	// Token: 0x04001B9A RID: 7066
	public int keyPointsPickupAll = 500;

	// Token: 0x04001B9B RID: 7067
	public int keysForBonus;

	// Token: 0x04001B9C RID: 7068
	public int keysPointPerBonus = 100;

	// Token: 0x04001B9D RID: 7069
	public float keyPickupPauseTime = -1f;

	// Token: 0x04001B9E RID: 7070
	public AudioPreset keyPickupSound;

	// Token: 0x04001B9F RID: 7071
	public bool keyShowScorePopup;

	// Token: 0x04001BA0 RID: 7072
	[Header("Eyes")]
	public int eyePoints = 100;

	// Token: 0x04001BA1 RID: 7073
	public float eyePickupPauseTime = -1f;

	// Token: 0x04001BA2 RID: 7074
	public AudioPreset eyePickupSound;

	// Token: 0x04001BA3 RID: 7075
	public bool eyeShowPointPopup;

	// Token: 0x04001BA4 RID: 7076
	[Header("Dollar")]
	public int dollarPoints = 50;

	// Token: 0x04001BA5 RID: 7077
	public int dollatPointsPickupAll = 100;

	// Token: 0x04001BA6 RID: 7078
	public int dollarForBonus;

	// Token: 0x04001BA7 RID: 7079
	public int dollarPointPerBonus = 100;

	// Token: 0x04001BA8 RID: 7080
	public int dollarCount = 50;

	// Token: 0x04001BA9 RID: 7081
	public float dollarPickupPauseTime = -1f;

	// Token: 0x04001BAA RID: 7082
	public AudioPreset dollarPickupSound;

	// Token: 0x04001BAB RID: 7083
	public bool dollarShowPointPopup;

	// Token: 0x04001BAC RID: 7084
	[Header("Enemy Bonus")]
	public int rudiKillForBonus = 3;

	// Token: 0x04001BAD RID: 7085
	public int rudiPointPerBonus = 100;

	// Token: 0x04001BAE RID: 7086
	public int renzoKillForBonus = 3;

	// Token: 0x04001BAF RID: 7087
	public int renzoPointPerBonus = 100;

	// Token: 0x04001BB0 RID: 7088
	public int lorenzoKillForBonus = 3;

	// Token: 0x04001BB1 RID: 7089
	public int lorenzoPointPerBonus = 100;

	// Token: 0x04001BB2 RID: 7090
	public int ghostKillForBonus = 3;

	// Token: 0x04001BB3 RID: 7091
	public int ghostPointPerBonus = 100;

	// Token: 0x04001BB4 RID: 7092
	public bool enemyShowPointPopup;

	// Token: 0x04001BB5 RID: 7093
	[Header("Coffee")]
	public int coffeePoints = 10;

	// Token: 0x04001BB6 RID: 7094
	public int coffeeSpeedupPercent = 100;

	// Token: 0x04001BB7 RID: 7095
	public float coffeePickupPauseTime = -1f;

	// Token: 0x04001BB8 RID: 7096
	public SGRandomMinMax coffeeInitialSpawnTime = new SGRandomMinMax(30f, 40f);

	// Token: 0x04001BB9 RID: 7097
	public SGRandomMinMax coffeesRandomSpawnTime = new SGRandomMinMax(40f, 60f);

	// Token: 0x04001BBA RID: 7098
	public AudioPreset coffeePickupSound;

	// Token: 0x04001BBB RID: 7099
	public bool coffeeShowPointPopup;

	// Token: 0x04001BBC RID: 7100
	[Header("Disc")]
	public int discsMax = 5;

	// Token: 0x04001BBD RID: 7101
	public int discPoints = 100;

	// Token: 0x04001BBE RID: 7102
	public int discsMaxPoints = 100;

	// Token: 0x04001BBF RID: 7103
	public float discPickupPauseTime = -1f;

	// Token: 0x04001BC0 RID: 7104
	public AudioPreset discPickupSound;

	// Token: 0x04001BC1 RID: 7105
	public bool discShowPointPopup;

	// Token: 0x04001BC2 RID: 7106
	[Header("Glasses")]
	public int glassesPoints = 50;

	// Token: 0x04001BC3 RID: 7107
	public int glassesPickForBonus = 3;

	// Token: 0x04001BC4 RID: 7108
	public int glassesPointPerBonus = 100;

	// Token: 0x04001BC5 RID: 7109
	public float glassesPickupPauseTime = -1f;

	// Token: 0x04001BC6 RID: 7110
	public SGRandomMinMax glassesInitialSpawnTime = new SGRandomMinMax(90f, 100f);

	// Token: 0x04001BC7 RID: 7111
	public SGRandomMinMax glassesRandomSpawnTime = new SGRandomMinMax(90f, 100f);

	// Token: 0x04001BC8 RID: 7112
	public float glassesMusicWarningTime = 1f;

	// Token: 0x04001BC9 RID: 7113
	public AudioPreset glassesMusic;

	// Token: 0x04001BCA RID: 7114
	public AudioPreset glassesMusicWarning;

	// Token: 0x04001BCB RID: 7115
	public AudioPreset glassesPickupSound;

	// Token: 0x04001BCC RID: 7116
	public bool glassesShowPointPopup;

	// Token: 0x04001BCD RID: 7117
	[Header("Roses")]
	public SGRandomMinMax roseInitialSpawnTime = new SGRandomMinMax(60f, 60f);

	// Token: 0x04001BCE RID: 7118
	public SGRandomMinMax roseRandomSpawnTime = new SGRandomMinMax(60f, 85f);

	// Token: 0x04001BCF RID: 7119
	public int rosesPickForBonus = 10;

	// Token: 0x04001BD0 RID: 7120
	public int rosesPointPerBonus = 100;

	// Token: 0x04001BD1 RID: 7121
	public int rosePoints = 50;

	// Token: 0x04001BD2 RID: 7122
	public float roseTime = 10f;

	// Token: 0x04001BD3 RID: 7123
	public int rosesToPickup = 5;

	// Token: 0x04001BD4 RID: 7124
	public float roseFirstPickupPauseTime = -1f;

	// Token: 0x04001BD5 RID: 7125
	public float rosePickupPauseTime = -1f;

	// Token: 0x04001BD6 RID: 7126
	public AudioPreset roseMusic;

	// Token: 0x04001BD7 RID: 7127
	public AudioPreset[] rosePickupSounds = new AudioPreset[5];

	// Token: 0x04001BD8 RID: 7128
	public bool rosesShowPointPopup;

	// Token: 0x04001BD9 RID: 7129
	[Header("Grave Animation")]
	public bool graveActiveBlinkWholeGrave;

	// Token: 0x04001BDA RID: 7130
	public float graveActiveBlinkFrequency = 2f;

	// Token: 0x04001BDB RID: 7131
	public AudioPreset graveAnimationSound;

	// Token: 0x04001BDC RID: 7132
	public float graveAnimationTime = 5f;

	// Token: 0x04001BDD RID: 7133
	public SGScaledAnimationCurve graveAnimationAngleOffset = new SGScaledAnimationCurve(AnimationCurve.Linear(0f, 0f, 1f, 1f), 360f);

	// Token: 0x04001BDE RID: 7134
	public SGScaledAnimationCurve graveAnimationCenterOffset = new SGScaledAnimationCurve(AnimationCurve.Linear(0f, 1f, 1f, 0f), 20f);

	// Token: 0x04001BDF RID: 7135
	public float graveCompleteFlashTime = 0.25f;

	// Token: 0x04001BE0 RID: 7136
	public MiniGameMazeConfig.MazeSprites sprites = new MiniGameMazeConfig.MazeSprites();

	// Token: 0x02000498 RID: 1176
	[Serializable]
	public class MazeSprites
	{
		// Token: 0x06002087 RID: 8327 RVA: 0x000F97DC File Offset: 0x000F79DC
		public void GetSpriteDataFromPickupType(MiniGameMaze.PickupType nPickupType, out SGSprite hSprite, out Texture2D hSpriteAnimation, out int nPauseOnFirstFrameFrames)
		{
			hSprite = null;
			hSpriteAnimation = null;
			nPauseOnFirstFrameFrames = 0;
			switch (nPickupType)
			{
			case MiniGameMaze.PickupType.Key:
				hSprite = this.keySprite;
				return;
			case MiniGameMaze.PickupType.Dollar:
				hSprite = this.dollarSprite;
				return;
			case MiniGameMaze.PickupType.Coffee:
				hSprite = this.coffeeSprite;
				hSpriteAnimation = this.coffeeSpriteAnimationSheet;
				nPauseOnFirstFrameFrames = this.coffeeSpriteAnimationPause;
				return;
			case MiniGameMaze.PickupType.Disc:
				hSprite = this.discSprite;
				hSpriteAnimation = this.discSpriteAnimationSheet;
				nPauseOnFirstFrameFrames = this.discSpriteAnimationPause;
				return;
			case MiniGameMaze.PickupType.Glasses:
				hSprite = this.glassesSprite;
				return;
			case MiniGameMaze.PickupType.Rose:
				hSprite = this.roseSprite;
				return;
			case MiniGameMaze.PickupType.Eye:
				hSprite = this.eyeSprite;
				hSpriteAnimation = this.eyeSpriteAnimationSheet;
				nPauseOnFirstFrameFrames = this.eyeSpriteAnimationPause;
				return;
			default:
				return;
			}
		}

		// Token: 0x04002D0F RID: 11535
		public int animationFrameRate = 7;

		// Token: 0x04002D10 RID: 11536
		public SGSprite windowSprite = new SGSprite();

		// Token: 0x04002D11 RID: 11537
		public SGSprite windowBrokenSprite = new SGSprite();

		// Token: 0x04002D12 RID: 11538
		public SGSprite keySprite = new SGSprite();

		// Token: 0x04002D13 RID: 11539
		public SGSprite dollarSprite = new SGSprite();

		// Token: 0x04002D14 RID: 11540
		public SGSprite coffeeSprite = new SGSprite();

		// Token: 0x04002D15 RID: 11541
		public Texture2D coffeeSpriteAnimationSheet;

		// Token: 0x04002D16 RID: 11542
		public int coffeeSpriteAnimationPause;

		// Token: 0x04002D17 RID: 11543
		public SGSprite discSprite = new SGSprite();

		// Token: 0x04002D18 RID: 11544
		public Texture2D discSpriteAnimationSheet;

		// Token: 0x04002D19 RID: 11545
		public int discSpriteAnimationPause = 4;

		// Token: 0x04002D1A RID: 11546
		public SGSprite glassesSprite = new SGSprite();

		// Token: 0x04002D1B RID: 11547
		public SGSprite roseSprite = new SGSprite();

		// Token: 0x04002D1C RID: 11548
		public SGSprite eyeSprite = new SGSprite();

		// Token: 0x04002D1D RID: 11549
		public Texture2D eyeSpriteAnimationSheet;

		// Token: 0x04002D1E RID: 11550
		public int eyeSpriteAnimationPause = 4;

		// Token: 0x04002D1F RID: 11551
		public SGSprite graveStoneSprite = new SGSprite();

		// Token: 0x04002D20 RID: 11552
		public SGSprite graveStoneLitSprite = new SGSprite();

		// Token: 0x04002D21 RID: 11553
		public SGSprite renzoScoreSprite = new SGSprite();

		// Token: 0x04002D22 RID: 11554
		public SGSprite lorenzoScoreSprite = new SGSprite();

		// Token: 0x04002D23 RID: 11555
		public SGSprite rudiScoreSprite = new SGSprite();

		// Token: 0x04002D24 RID: 11556
		public SGSprite ghostScoreSprite = new SGSprite();
	}

	// Token: 0x02000499 RID: 1177
	[Serializable]
	public class MazeCharacterInfo
	{
		// Token: 0x06002089 RID: 8329 RVA: 0x000F9958 File Offset: 0x000F7B58
		public int GetSpriteStartFrame(MiniGameMaze.Direction nDirection, out SGSpriteSheet.SpriteFlip nFlip, int nSpriteSheetRowOffset = 0)
		{
			nFlip = SGSpriteSheet.SpriteFlip.None;
			int num = nSpriteSheetRowOffset;
			switch (nDirection)
			{
			case MiniGameMaze.Direction.None:
			case MiniGameMaze.Direction.Left:
				nFlip = SGSpriteSheet.SpriteFlip.Horizontal;
				break;
			case MiniGameMaze.Direction.Up:
				num += 2;
				break;
			case MiniGameMaze.Direction.Down:
				num++;
				break;
			}
			return num * this.numAimationFrames;
		}

		// Token: 0x04002D25 RID: 11557
		public SGSpriteSheet spriteSheet;

		// Token: 0x04002D26 RID: 11558
		public int numAimationFrames;

		// Token: 0x04002D27 RID: 11559
		public int killScore = 100;

		// Token: 0x04002D28 RID: 11560
		public bool debugDisable;
	}

	// Token: 0x0200049A RID: 1178
	[Serializable]
	public class MazeCharacterInfoRudi : MiniGameMazeConfig.MazeCharacterInfo
	{
		// Token: 0x04002D29 RID: 11561
		public bool searchEnabled = true;

		// Token: 0x04002D2A RID: 11562
		public float searchCoolDown = 3f;

		// Token: 0x04002D2B RID: 11563
		public float searchMovementSpeed = 20f;

		// Token: 0x04002D2C RID: 11564
		public float crashIntoWallWaitTime = 1f;

		// Token: 0x04002D2D RID: 11565
		public float preRushBarkTime = 0.5f;

		// Token: 0x04002D2E RID: 11566
		public float sniffTime = 1f;

		// Token: 0x04002D2F RID: 11567
		public int searchSpriteRowOffset;

		// Token: 0x04002D30 RID: 11568
		public int sniffSpriteRowOffset = 6;

		// Token: 0x04002D31 RID: 11569
		public float loreleiDetectTime = 0.25f;

		// Token: 0x04002D32 RID: 11570
		public int loreleiDetectSpriteRowOffset = 7;

		// Token: 0x04002D33 RID: 11571
		public SGRandomMinMax spawnRoamWaitTime = new SGRandomMinMax(0.5f, 1f);

		// Token: 0x04002D34 RID: 11572
		public AudioPreset barkSound;

		// Token: 0x04002D35 RID: 11573
		public AudioPreset sniffSound;

		// Token: 0x04002D36 RID: 11574
		public AudioPreset loreleiDetectSound;

		// Token: 0x04002D37 RID: 11575
		public bool debugDrawPath;
	}

	// Token: 0x0200049B RID: 1179
	[Serializable]
	public class MazeCharacterInfoRenzo : MiniGameMazeConfig.MazeCharacterInfo
	{
		// Token: 0x04002D38 RID: 11576
		public float shootChargeTime = 0.1f;

		// Token: 0x04002D39 RID: 11577
		public float shootWaitTime = 0.5f;

		// Token: 0x04002D3A RID: 11578
		public float spawnWaitTime = 1f;

		// Token: 0x04002D3B RID: 11579
		public AudioPreset shootSound;

		// Token: 0x04002D3C RID: 11580
		public Texture2D bulletTexture;

		// Token: 0x04002D3D RID: 11581
		public float bulletSpeed = 6f;
	}

	// Token: 0x0200049C RID: 1180
	[Serializable]
	public class MazeCharacterInfoLorenzo : MiniGameMazeConfig.MazeCharacterInfo
	{
		// Token: 0x04002D3E RID: 11582
		public float spawnWaitTime = 1f;

		// Token: 0x04002D3F RID: 11583
		public float despawnWaitTime = 1f;

		// Token: 0x04002D40 RID: 11584
		public float despawnBlinkTime = 2f;

		// Token: 0x04002D41 RID: 11585
		public float openWallWaitTime = 1f;

		// Token: 0x04002D42 RID: 11586
		public bool allowRespawn;

		// Token: 0x04002D43 RID: 11587
		public int openWallPathFindingCost = 5;

		// Token: 0x04002D44 RID: 11588
		public int spawnRadiusFromLorelei = 5;
	}

	// Token: 0x0200049D RID: 1181
	public enum GraveOpenSpawnMode
	{
		// Token: 0x04002D46 RID: 11590
		Disabled,
		// Token: 0x04002D47 RID: 11591
		Grave,
		// Token: 0x04002D48 RID: 11592
		RandomWindow,
		// Token: 0x04002D49 RID: 11593
		ClosestWindow
	}

	// Token: 0x0200049E RID: 1182
	[Serializable]
	public class MazeCharacterInfoGhost : MiniGameMazeConfig.MazeCharacterInfo
	{
		// Token: 0x04002D4A RID: 11594
		public float ghostFollowTime = 10f;

		// Token: 0x04002D4B RID: 11595
		public float ghostSpawnTime = 1f;

		// Token: 0x04002D4C RID: 11596
		public bool alwaysSpawnFromGrave = true;

		// Token: 0x04002D4D RID: 11597
		public bool spawnOnWindowTeleport = true;

		// Token: 0x04002D4E RID: 11598
		public MiniGameMazeConfig.GraveOpenSpawnMode graveOpenSpawnMode;
	}

	// Token: 0x0200049F RID: 1183
	[Serializable]
	public struct MenuData
	{
		// Token: 0x04002D4F RID: 11599
		public AudioPreset menuMusic;

		// Token: 0x04002D50 RID: 11600
		public AudioPreset navigateSound;

		// Token: 0x04002D51 RID: 11601
		public AudioPreset newGameSound;

		// Token: 0x04002D52 RID: 11602
		public AudioPreset selectSound;

		// Token: 0x04002D53 RID: 11603
		public AudioPreset menuBack;

		// Token: 0x04002D54 RID: 11604
		public Texture2D selector;

		// Token: 0x04002D55 RID: 11605
		public Vector2Int selectorOffset;

		// Token: 0x04002D56 RID: 11606
		public SGSprite logoSprite;

		// Token: 0x04002D57 RID: 11607
		public int logoPosY;

		// Token: 0x04002D58 RID: 11608
		public SGSprite newGame;

		// Token: 0x04002D59 RID: 11609
		public int newGamePosY;

		// Token: 0x04002D5A RID: 11610
		public SGSprite highscore;

		// Token: 0x04002D5B RID: 11611
		public int highscorePosY;

		// Token: 0x04002D5C RID: 11612
		public SGSprite quit;

		// Token: 0x04002D5D RID: 11613
		public int quitPosY;

		// Token: 0x04002D5E RID: 11614
		public SGSprite copyright;

		// Token: 0x04002D5F RID: 11615
		public int copyrightPosY;

		// Token: 0x04002D60 RID: 11616
		public SGSprite bonusText;

		// Token: 0x04002D61 RID: 11617
		public SGSprite scoreText;

		// Token: 0x04002D62 RID: 11618
		public SGSprite levelText;

		// Token: 0x04002D63 RID: 11619
		public SGSprite scoreFirstNumber;

		// Token: 0x04002D64 RID: 11620
		public SGSprite scoreX;

		// Token: 0x04002D65 RID: 11621
		[Header("Highscore Menu")]
		public SGSprite highScoreRank;

		// Token: 0x04002D66 RID: 11622
		public SGSprite highScoreScore;

		// Token: 0x04002D67 RID: 11623
		public SGSprite highScoreStage;

		// Token: 0x04002D68 RID: 11624
		public SGSprite highScoreMaxLevel;

		// Token: 0x04002D69 RID: 11625
		public int highScoreMenuPosY;

		// Token: 0x04002D6A RID: 11626
		public int highScoreMenuHeaderOffset;

		// Token: 0x04002D6B RID: 11627
		public int highScoreMenuFirstScoreOffset;

		// Token: 0x04002D6C RID: 11628
		public int highscoreMenuSpacing;

		// Token: 0x04002D6D RID: 11629
		public int highScoreMenuScorePlaceOffsetX;

		// Token: 0x04002D6E RID: 11630
		public int highScoreMenuScoreStageOffsetX;
	}

	// Token: 0x020004A0 RID: 1184
	[Serializable]
	public struct PauseMenu
	{
		// Token: 0x04002D6F RID: 11631
		public int resumeGameY;

		// Token: 0x04002D70 RID: 11632
		public SGSprite resumeGame;

		// Token: 0x04002D71 RID: 11633
		public int quitGameY;

		// Token: 0x04002D72 RID: 11634
		public SGSprite quitGame;
	}

	// Token: 0x020004A1 RID: 1185
	[Serializable]
	public struct IngameUI
	{
		// Token: 0x04002D73 RID: 11635
		public int messagesTextPosY;

		// Token: 0x04002D74 RID: 11636
		public float loreleiWaitBeforeEnter;

		// Token: 0x04002D75 RID: 11637
		public float levelTime;

		// Token: 0x04002D76 RID: 11638
		public float getReadyTime;

		// Token: 0x04002D77 RID: 11639
		public float goTime;

		// Token: 0x04002D78 RID: 11640
		public SGSprite getReady;

		// Token: 0x04002D79 RID: 11641
		public SGSprite go;

		// Token: 0x04002D7A RID: 11642
		public SGSprite levelComplete;

		// Token: 0x04002D7B RID: 11643
		public SGSprite gameComplete;

		// Token: 0x04002D7C RID: 11644
		public SGSprite finalScore;

		// Token: 0x04002D7D RID: 11645
		public int finalScoreOffsetY;

		// Token: 0x04002D7E RID: 11646
		public int finalScoreScoreOffsetY;

		// Token: 0x04002D7F RID: 11647
		public Texture2D gameOverTexture;

		// Token: 0x04002D80 RID: 11648
		public SGSprite gameOverNumbersFirst;

		// Token: 0x04002D81 RID: 11649
		public SGSprite gameOverScoreText;

		// Token: 0x04002D82 RID: 11650
		public int gameOverScoreTextPosY;
	}

	// Token: 0x020004A2 RID: 1186
	[Serializable]
	public struct IngameScoreScreenUI
	{
		// Token: 0x04002D83 RID: 11651
		public int width;

		// Token: 0x04002D84 RID: 11652
		public int height;

		// Token: 0x04002D85 RID: 11653
		public int centerOffsetY;

		// Token: 0x04002D86 RID: 11654
		public int paddingTop;

		// Token: 0x04002D87 RID: 11655
		public int spacing;

		// Token: 0x04002D88 RID: 11656
		public int bonusTextSpacing;

		// Token: 0x04002D89 RID: 11657
		public int scoreItemsCenterSpacing;

		// Token: 0x04002D8A RID: 11658
		public int preTotalScoreSpacing;

		// Token: 0x04002D8B RID: 11659
		[Header("Sound")]
		public AudioPreset scoreCount;

		// Token: 0x04002D8C RID: 11660
		public AudioPreset scoreCountEnd;

		// Token: 0x04002D8D RID: 11661
		public AudioPreset scoreCountEndBonus;

		// Token: 0x04002D8E RID: 11662
		public float scoreCountMinSoundDelay;

		// Token: 0x04002D8F RID: 11663
		[Header("Timing")]
		public float delayCountUp;

		// Token: 0x04002D90 RID: 11664
		public float delayInitial;

		// Token: 0x04002D91 RID: 11665
		public float delayPostScoreCountUp;

		// Token: 0x04002D92 RID: 11666
		public float delayPostAddBonus;

		// Token: 0x04002D93 RID: 11667
		[Header("Icon spacing")]
		public Vector2Int dollarOffset;

		// Token: 0x04002D94 RID: 11668
		public Vector2Int roseOffset;

		// Token: 0x04002D95 RID: 11669
		public Vector2Int glassesOffset;

		// Token: 0x04002D96 RID: 11670
		public Vector2Int eyeOffset;

		// Token: 0x04002D97 RID: 11671
		public Vector2Int keyOffset;

		// Token: 0x04002D98 RID: 11672
		public Vector2Int rudiOffset;

		// Token: 0x04002D99 RID: 11673
		public Vector2Int renzoOffset;

		// Token: 0x04002D9A RID: 11674
		public Vector2Int lorenzoOffset;

		// Token: 0x04002D9B RID: 11675
		public Vector2Int ghostOffset;
	}

	// Token: 0x020004A3 RID: 1187
	[Serializable]
	public struct Door
	{
		// Token: 0x04002D9C RID: 11676
		public int tileX;

		// Token: 0x04002D9D RID: 11677
		public int tileY;

		// Token: 0x04002D9E RID: 11678
		public MiniGameMaze.Direction direction;

		// Token: 0x04002D9F RID: 11679
		public int renderSize;

		// Token: 0x04002DA0 RID: 11680
		public int renderOffset;
	}

	// Token: 0x020004A4 RID: 1188
	[Serializable]
	public class CharacterLevelSettingsCommon
	{
		// Token: 0x04002DA1 RID: 11681
		public float movementSpeed = 40f;
	}

	// Token: 0x020004A5 RID: 1189
	[Serializable]
	public class EnemyLevelSettingsCommon : MiniGameMazeConfig.CharacterLevelSettingsCommon
	{
		// Token: 0x04002DA2 RID: 11682
		public bool enabled = true;

		// Token: 0x04002DA3 RID: 11683
		public float respawnTime = 3f;
	}

	// Token: 0x020004A6 RID: 1190
	[Serializable]
	public class LoreleiLevelSettings : MiniGameMazeConfig.CharacterLevelSettingsCommon
	{
	}

	// Token: 0x020004A7 RID: 1191
	[Serializable]
	public class RudiLevelSettings : MiniGameMazeConfig.EnemyLevelSettingsCommon
	{
		// Token: 0x04002DA4 RID: 11684
		public bool searchEnabled = true;

		// Token: 0x04002DA5 RID: 11685
		public int chanceOfSniff = 50;

		// Token: 0x04002DA6 RID: 11686
		public int searchWithinTiles;

		// Token: 0x04002DA7 RID: 11687
		public SGRandomMinMax spawnTime = new SGRandomMinMax(20f, 25f);
	}

	// Token: 0x020004A8 RID: 1192
	[Serializable]
	public class RenzoLevelSettings : MiniGameMazeConfig.EnemyLevelSettingsCommon
	{
		// Token: 0x04002DA8 RID: 11688
		public MiniGameMazeSection spawnSection = MiniGameMazeSection.MiddleRight;

		// Token: 0x04002DA9 RID: 11689
		public int randomShotChance;

		// Token: 0x04002DAA RID: 11690
		public SGRandomMinMax randomShotMoveDelay = new SGRandomMinMax(10f, 20f);

		// Token: 0x04002DAB RID: 11691
		public SGRandomMinMax randomShotCount = new SGRandomMinMax(1f, 3f);
	}

	// Token: 0x020004A9 RID: 1193
	[Serializable]
	public class LorenzoLevelSettings : MiniGameMazeConfig.EnemyLevelSettingsCommon
	{
		// Token: 0x04002DAC RID: 11692
		public int maxLifeTime = 10;
	}

	// Token: 0x020004AA RID: 1194
	[Serializable]
	public class GhostLevelSettings : MiniGameMazeConfig.EnemyLevelSettingsCommon
	{
	}

	// Token: 0x020004AB RID: 1195
	[Serializable]
	public class PickupLevelSettings
	{
		// Token: 0x04002DAD RID: 11693
		public int rosesMaxSpawnCount = 1;

		// Token: 0x04002DAE RID: 11694
		public int coffeeMaxSpawnCount = 1;

		// Token: 0x04002DAF RID: 11695
		public int coffeeTime = 30;

		// Token: 0x04002DB0 RID: 11696
		public int glassesMaxSpawnCount = 1;

		// Token: 0x04002DB1 RID: 11697
		public int glassesTime = 8;
	}

	// Token: 0x020004AC RID: 1196
	[Serializable]
	public class LevelSettings
	{
		// Token: 0x04002DB2 RID: 11698
		public MiniGameMazeConfig.LoreleiLevelSettings lorelei = new MiniGameMazeConfig.LoreleiLevelSettings();

		// Token: 0x04002DB3 RID: 11699
		public MiniGameMazeConfig.RudiLevelSettings rudi = new MiniGameMazeConfig.RudiLevelSettings();

		// Token: 0x04002DB4 RID: 11700
		public MiniGameMazeConfig.GhostLevelSettings ghost = new MiniGameMazeConfig.GhostLevelSettings();

		// Token: 0x04002DB5 RID: 11701
		public MiniGameMazeConfig.RenzoLevelSettings renzo = new MiniGameMazeConfig.RenzoLevelSettings();

		// Token: 0x04002DB6 RID: 11702
		public MiniGameMazeConfig.LorenzoLevelSettings lorenzo = new MiniGameMazeConfig.LorenzoLevelSettings();

		// Token: 0x04002DB7 RID: 11703
		public MiniGameMazeConfig.PickupLevelSettings pickups = new MiniGameMazeConfig.PickupLevelSettings();

		// Token: 0x04002DB8 RID: 11704
		public int maxActiveLorenzos = 1;

		// Token: 0x04002DB9 RID: 11705
		public int windowsRepairAfterTime = 10;
	}
}
