using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x0200001D RID: 29
[CreateAssetMenu(fileName = "New Gameplay Settings", menuName = "Perspective Asset/Config/Gameplay Settings", order = -500)]
public class GameplaySettings : ScriptableObject
{
	// Token: 0x06000133 RID: 307 RVA: 0x0000B8B4 File Offset: 0x00009AB4
	public int GetMiniViewSize(GameplaySettings.MiniViewResolution nMiniViewResolution)
	{
		if (nMiniViewResolution == GameplaySettings.MiniViewResolution.VeryLow)
		{
			return this.miniViewSizeVeryLow;
		}
		if (nMiniViewResolution == GameplaySettings.MiniViewResolution.Low)
		{
			return this.miniViewSizeLow;
		}
		if (nMiniViewResolution == GameplaySettings.MiniViewResolution.High)
		{
			return this.miniViewSizeHigh;
		}
		return this.miniViewSizeLow;
	}

	// Token: 0x06000134 RID: 308 RVA: 0x0000B8E3 File Offset: 0x00009AE3
	private void Awake()
	{
		this.wallIntersectionSettings.InitTextures(this);
	}

	// Token: 0x06000135 RID: 309 RVA: 0x0000B8F1 File Offset: 0x00009AF1
	private void OnEnable()
	{
		this.wallIntersectionSettings.InitTextures(this);
	}

	// Token: 0x06000136 RID: 310 RVA: 0x0000B8FF File Offset: 0x00009AFF
	private void OnDisable()
	{
		this.wallIntersectionSettings.DestroyTextures();
	}

	// Token: 0x06000137 RID: 311 RVA: 0x0000B90C File Offset: 0x00009B0C
	private void OnDestroy()
	{
		this.wallIntersectionSettings.DestroyTextures();
	}

	// Token: 0x04000193 RID: 403
	public bool useGyroControls;

	// Token: 0x04000194 RID: 404
	public bool useGyroAsInput;

	// Token: 0x04000195 RID: 405
	public bool contextSensitiveSingleGyro = true;

	// Token: 0x04000196 RID: 406
	public bool showLoreleiRoom = true;

	// Token: 0x04000197 RID: 407
	public bool useLoreleiEnterDoorAnimation = true;

	// Token: 0x04000198 RID: 408
	public bool useRoomCulling;

	// Token: 0x04000199 RID: 409
	public bool useAxisAlignedDigitalMovement;

	// Token: 0x0400019A RID: 410
	public bool useAxisAlignedAnalogMovement;

	// Token: 0x0400019B RID: 411
	[Header("Debug Setting")]
	public List<string> toggleKeyLFlags = new List<string> { "LASEREYES" };

	// Token: 0x0400019C RID: 412
	[NonSerialized]
	public bool toggleKeyLDown;

	// Token: 0x0400019D RID: 413
	[Header("Build Notes")]
	public GameObject buildNotesPrefab;

	// Token: 0x0400019E RID: 414
	[Header("Intro")]
	public GameObject introInteractPrefab;

	// Token: 0x0400019F RID: 415
	[Header("Game Over")]
	public GameObject gameOverPrefab;

	// Token: 0x040001A0 RID: 416
	[Header("The End")]
	public GameObject theEndPrefab;

	// Token: 0x040001A1 RID: 417
	[Header("UI")]
	public GameObject uiElementsPrefab;

	// Token: 0x040001A2 RID: 418
	[Header("Contemplate")]
	public float contemplateDelayPostInteract = 0.2f;

	// Token: 0x040001A3 RID: 419
	public float contemplateDelayPostStandStill = 0.2f;

	// Token: 0x040001A4 RID: 420
	public GameObject contemplatePrefab;

	// Token: 0x040001A5 RID: 421
	public CutsceneAsset contemplateDefaultCutscene;

	// Token: 0x040001A6 RID: 422
	public CutsceneAsset contemplateOCU3EndingCutscene;

	// Token: 0x040001A7 RID: 423
	[Header("Inventory")]
	[FormerlySerializedAs("inventoryButtonInteractPrefab")]
	public GameObject inventoryInteractPrefab;

	// Token: 0x040001A8 RID: 424
	public SGScriptAudio inventoryOpenBagSound = new SGScriptAudio();

	// Token: 0x040001A9 RID: 425
	public SGScriptAudio inventoryCloseBagSound = new SGScriptAudio();

	// Token: 0x040001AA RID: 426
	[SGClampFloat(0f, 1f)]
	[FormerlySerializedAs("inventoryButtonCloseAnimOffset")]
	public float inventoryCloseAnimOffset;

	// Token: 0x040001AB RID: 427
	[Header("Game View")]
	public GameObject gameViewTemplate;

	// Token: 0x040001AC RID: 428
	[Header("Modifier Volumes")]
	public float modifierVolumesLerp = 12f;

	// Token: 0x040001AD RID: 429
	[Header("Game Camera")]
	public float gameCameraForwardLerp = 4f;

	// Token: 0x040001AE RID: 430
	public float gameCameraRevolveLerp = 4f;

	// Token: 0x040001AF RID: 431
	public float gameCameraRevolveAngleSpan = 8f;

	// Token: 0x040001B0 RID: 432
	public CameraGripParams handheldParams = new CameraGripParams();

	// Token: 0x040001B1 RID: 433
	[Header("Game Transitions")]
	[InlineEditableScriptableObject]
	public TransitionSettings defaultCameraZoneTransition;

	// Token: 0x040001B2 RID: 434
	[InlineEditableScriptableObject]
	public TransitionSettings continueFromMenuTransition;

	// Token: 0x040001B3 RID: 435
	[Header("MiniView")]
	public GameObject miniViewCamera;

	// Token: 0x040001B4 RID: 436
	public bool miniViewUIBeforePostEffects = true;

	// Token: 0x040001B5 RID: 437
	public int miniViewSizeVeryLow = 200;

	// Token: 0x040001B6 RID: 438
	[FormerlySerializedAs("miniViewSize")]
	public int miniViewSizeLow = 400;

	// Token: 0x040001B7 RID: 439
	public int miniViewSizeHigh = 600;

	// Token: 0x040001B8 RID: 440
	public float miniViewActiveFOV = 65f;

	// Token: 0x040001B9 RID: 441
	[InlineEditableScriptableObject]
	public FogSettings miniViewActiveFog;

	// Token: 0x040001BA RID: 442
	public float miniViewInactiveFOV = 65f;

	// Token: 0x040001BB RID: 443
	[InlineEditableScriptableObject]
	public FogSettings miniViewInactiveFog;

	// Token: 0x040001BC RID: 444
	[Space(10f)]
	public LayerMask wallLayers = 0;

	// Token: 0x040001BD RID: 445
	public LayerMask groundLayers = 0;

	// Token: 0x040001BE RID: 446
	public LayerMask occlusionLayers = 0;

	// Token: 0x040001BF RID: 447
	[Header("Old from Renzo")]
	public GameplaySettings.WallIntersectionSettings wallIntersectionSettings = new GameplaySettings.WallIntersectionSettings();

	// Token: 0x020001E3 RID: 483
	public enum MiniViewResolution
	{
		// Token: 0x04001F63 RID: 8035
		VeryLow = 50,
		// Token: 0x04001F64 RID: 8036
		Low = 100,
		// Token: 0x04001F65 RID: 8037
		High = 300,
		// Token: 0x04001F66 RID: 8038
		MatchAdventureGame = 1000
	}

	// Token: 0x020001E4 RID: 484
	[Serializable]
	public class WallIntersectionSettings
	{
		// Token: 0x06001A30 RID: 6704 RVA: 0x000DE378 File Offset: 0x000DC578
		public static Color GetWallIntersectionColor(float fTime)
		{
			float wallIntersectionDistortColorFrequency = GameplaySettings.WallIntersectionSettings.WallIntersectionDistortColorFrequency;
			float num = Mathf.Abs((2f * (wallIntersectionDistortColorFrequency * fTime) + 1f) % 2f - 1f);
			return Color.Lerp(GameplaySettings.WallIntersectionSettings.WallIntersectionDistortColorA, GameplaySettings.WallIntersectionSettings.WallIntersectionDistortColorB, Mathf.SmoothStep(0f, 1f, num));
		}

		// Token: 0x06001A31 RID: 6705 RVA: 0x000DE3CC File Offset: 0x000DC5CC
		public static Vector2 GetWallIntersectionJitter(float fTime)
		{
			if (GameplaySettings.WallIntersectionSettings.WallIntersectionUVJitterFrequency == 0f)
			{
				return Vector2.zero;
			}
			float num;
			SGHelpers.Jitter.GetCyclicDataFromFrequency(fTime, GameplaySettings.WallIntersectionSettings.WallIntersectionUVJitterFrequency, out num);
			global::UnityEngine.Random.State state = global::UnityEngine.Random.state;
			global::UnityEngine.Random.InitState((int)num);
			Vector2 vector = new Vector2(global::UnityEngine.Random.Range(0f, 1f) * GameplaySettings.WallIntersectionSettings.WallIntersectionUVJitterScaling.x, global::UnityEngine.Random.Range(0f, 1f) * GameplaySettings.WallIntersectionSettings.WallIntersectionUVJitterScaling.y);
			global::UnityEngine.Random.state = state;
			return vector;
		}

		// Token: 0x06001A32 RID: 6706 RVA: 0x000DE448 File Offset: 0x000DC648
		public void InitTextures(global::UnityEngine.Object hParent)
		{
			if (!this.wallDistortCurve.Initialized())
			{
				this.wallDistortCurve.OnAwake();
				this.wallDistortCurve.SetName(hParent.name + "_wallDistortCurve");
			}
			if (!this.wallDistortColorCurve.Initialized())
			{
				this.wallDistortColorCurve.OnAwake();
				this.wallDistortColorCurve.SetName(hParent.name + "_wallDistortColorCurve");
			}
			if (!this.wallTextureCurve.Initialized())
			{
				this.wallTextureCurve.OnAwake();
				this.wallTextureCurve.SetName(hParent.name + "_wallTextureCurve");
			}
			this.SetGlobalValues();
		}

		// Token: 0x06001A33 RID: 6707 RVA: 0x000DE4F4 File Offset: 0x000DC6F4
		public void DestroyTextures()
		{
			if (this.wallDistortCurve != null)
			{
				this.wallDistortCurve.OnDestroy();
			}
			if (this.wallDistortColorCurve != null)
			{
				this.wallDistortColorCurve.OnDestroy();
			}
			if (this.wallTextureCurve != null)
			{
				this.wallTextureCurve.OnDestroy();
			}
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x000DE530 File Offset: 0x000DC730
		public void SetGlobalValues()
		{
			GameplaySettings.WallIntersectionSettings.WallIntersectionDistortColorA = this.wallDistortColorA;
			GameplaySettings.WallIntersectionSettings.WallIntersectionDistortColorB = this.wallDistortColorB;
			GameplaySettings.WallIntersectionSettings.WallIntersectionDistortColorFrequency = this.wallDistortColorFrequency;
			GameplaySettings.WallIntersectionSettings.WallIntersectionDistortRotationSpeed = this.wallDistortRotationSpeed;
			GameplaySettings.WallIntersectionSettings.WallIntersectionUVJitterFrequency = this.wallIntersectionJitterFrequency;
			GameplaySettings.WallIntersectionSettings.WallIntersectionUVJitterScaling = new Vector2(this.wallIntersectionJitterU ? 1f : 0f, this.wallIntersectionJitterV ? 1f : 0f);
			GameplaySettings.WallIntersectionSettings.WallIntersectionTexture = this.wallIntersectionTexture;
			Shader.SetGlobalFloat("_EnemyDistortionColorAdditive", this.wallDistortColorIsAdditive ? 1f : 0f);
			if (this.wallDistortCurve != null)
			{
				Shader.SetGlobalTexture("_EnemyDistortionCurve", this.wallDistortCurve.GetTexture());
			}
			if (this.wallDistortColorCurve != null)
			{
				Shader.SetGlobalTexture("_EnemyDistortionColorCurve", this.wallDistortColorCurve.GetTexture());
			}
			if (this.wallTextureCurve != null)
			{
				Shader.SetGlobalTexture("_EnemyDistortionTextureCurve", this.wallTextureCurve.GetTexture());
			}
		}

		// Token: 0x04001F67 RID: 8039
		public float wallDistortRadius = 1.9f;

		// Token: 0x04001F68 RID: 8040
		public float wallDistortRotationSpeed = 5f;

		// Token: 0x04001F69 RID: 8041
		public SGGradientCurveTexture wallDistortCurve = new SGGradientCurveTexture(256, null);

		// Token: 0x04001F6A RID: 8042
		[Header("Texture")]
		public Texture2D wallIntersectionTexture;

		// Token: 0x04001F6B RID: 8043
		public SGGradientCurveTexture wallTextureCurve = new SGGradientCurveTexture(256, null);

		// Token: 0x04001F6C RID: 8044
		public float wallIntersectionJitterFrequency;

		// Token: 0x04001F6D RID: 8045
		public bool wallIntersectionJitterU = true;

		// Token: 0x04001F6E RID: 8046
		public bool wallIntersectionJitterV = true;

		// Token: 0x04001F6F RID: 8047
		[Header("Color")]
		[ColorUsage(false, true)]
		public Color wallDistortColorA = Color.red;

		// Token: 0x04001F70 RID: 8048
		[ColorUsage(false, true)]
		public Color wallDistortColorB = Color.red;

		// Token: 0x04001F71 RID: 8049
		public float wallDistortColorFrequency = 12f;

		// Token: 0x04001F72 RID: 8050
		public bool wallDistortColorIsAdditive = true;

		// Token: 0x04001F73 RID: 8051
		public SGGradientCurveMinusOneToOne wallDistortColorCurve = new SGGradientCurveMinusOneToOne(256);

		// Token: 0x04001F74 RID: 8052
		public static float WallIntersectionDistortRotationSpeed = 5f;

		// Token: 0x04001F75 RID: 8053
		private static Color WallIntersectionDistortColorA = Color.red;

		// Token: 0x04001F76 RID: 8054
		private static Color WallIntersectionDistortColorB = Color.red;

		// Token: 0x04001F77 RID: 8055
		private static float WallIntersectionDistortColorFrequency = 12f;

		// Token: 0x04001F78 RID: 8056
		private static float WallIntersectionUVJitterFrequency = 0f;

		// Token: 0x04001F79 RID: 8057
		private static Vector2 WallIntersectionUVJitterScaling = Vector2.zero;

		// Token: 0x04001F7A RID: 8058
		public static Texture2D WallIntersectionTexture = null;
	}
}
