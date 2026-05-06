using System;
using UnityEngine;

// Token: 0x0200007C RID: 124
public static class FuzzyGameState
{
	// Token: 0x06000540 RID: 1344 RVA: 0x00021318 File Offset: 0x0001F518
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	public static void SetSupportedLanguages()
	{
	}

	// Token: 0x06000541 RID: 1345 RVA: 0x0002131A File Offset: 0x0001F51A
	public static void OnFuzzyLogicInitCompleteStart(FuzzyLogic hLogic)
	{
		FuzzyGameState.RudiState.l_hRudiInstance = hLogic.GetRudi();
		FuzzyGameState.LoreleiState.l_hLoreleiInstance = hLogic.GetLorelei();
		FuzzyGameState.LoreleiState.l_hLoreleiInput = FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetLoreleiInput();
	}

	// Token: 0x06000542 RID: 1346 RVA: 0x00021341 File Offset: 0x0001F541
	public static void OnFuzzyLogicInitCompleteFinished(FuzzyLogic hLogic)
	{
		FuzzyGameState.RudiState.UpdatePosition();
		FuzzyGameState.LoreleiState.UpdatePosition();
	}

	// Token: 0x06000543 RID: 1347 RVA: 0x0002134D File Offset: 0x0001F54D
	public static void OnUnload()
	{
		FuzzyGameState.RudiState.OnUnload();
		FuzzyGameState.LoreleiState.OnUnload();
		RoomParent.OnUnload();
		InteractFlagResponder.OnUnload();
	}

	// Token: 0x040006C1 RID: 1729
	public static bool l_bIsLoading;

	// Token: 0x0200026D RID: 621
	public static class Camera
	{
		// Token: 0x040021ED RID: 8685
		public static FuzzyGameState.Camera.CameraInfo l_hMain = new FuzzyGameState.Camera.CameraInfo();

		// Token: 0x040021EE RID: 8686
		public static FuzzyGameState.Camera.CameraInfo l_hMiniView = new FuzzyGameState.Camera.CameraInfo();

		// Token: 0x020004F8 RID: 1272
		public class CameraInfo
		{
			// Token: 0x060021CD RID: 8653 RVA: 0x000FE2B9 File Offset: 0x000FC4B9
			public void Update(GlobalShaderParams hGlobalShaderParams)
			{
				this.m_nCullingMask = 0;
				if (hGlobalShaderParams != null)
				{
					this.m_nCullingMask = hGlobalShaderParams.GetCullingMask();
					hGlobalShaderParams.GetFrustumPlanes(this.m_hFrustum);
				}
			}

			// Token: 0x04002EBB RID: 11963
			public bool m_bEnabled = true;

			// Token: 0x04002EBC RID: 11964
			public Plane[] m_hFrustum = new Plane[6];

			// Token: 0x04002EBD RID: 11965
			public int m_nCullingMask;
		}
	}

	// Token: 0x0200026E RID: 622
	public static class LoreleiState
	{
		// Token: 0x06001BF7 RID: 7159 RVA: 0x000E5044 File Offset: 0x000E3244
		public static int GetSessionMagicSeed()
		{
			int num = 106207311;
			if (FuzzyGameState.LoreleiState.l_hLoreleiInstance != null)
			{
				DateTime gameStartTime = FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetGameStartTime();
				num = num ^ gameStartTime.Year ^ gameStartTime.Month ^ gameStartTime.Day ^ gameStartTime.Hour ^ gameStartTime.Minute ^ gameStartTime.Millisecond;
			}
			return num;
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x000E50A2 File Offset: 0x000E32A2
		public static float GetStressLevel()
		{
			if (!(FuzzyGameState.LoreleiState.l_hLoreleiInstance != null))
			{
				return 0f;
			}
			return FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetBodyFunctions().GetStressLevel();
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x000E50C6 File Offset: 0x000E32C6
		public static float GetBladderLevel()
		{
			if (!(FuzzyGameState.LoreleiState.l_hLoreleiInstance != null))
			{
				return 0f;
			}
			return FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetBodyFunctions().GetBladderLevel();
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x000E50EA File Offset: 0x000E32EA
		public static float GetBodyTempLevel()
		{
			if (!(FuzzyGameState.LoreleiState.l_hLoreleiInstance != null))
			{
				return 0f;
			}
			return FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetBodyFunctions().GetBodyTempLevel();
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x000E510E File Offset: 0x000E330E
		public static float GetCaffeineLevel()
		{
			if (!(FuzzyGameState.LoreleiState.l_hLoreleiInstance != null))
			{
				return 0f;
			}
			return FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetBodyFunctions().GetCaffeineLevel();
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x000E5134 File Offset: 0x000E3334
		public static void UpdatePosition()
		{
			if (FuzzyGameState.LoreleiState.l_hLoreleiInstance != null)
			{
				Transform transform = FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetTransform();
				FuzzyGameState.LoreleiState.l_vRight = transform.right;
				FuzzyGameState.LoreleiState.l_vForward = transform.forward;
				FuzzyGameState.LoreleiState.l_vPosition = FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetCurrentPos();
				FuzzyGameState.LoreleiState.l_vCenterPosition = FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetCenterPoint();
				FuzzyGameState.LoreleiState.l_vEyeHeightPosition = FuzzyGameState.LoreleiState.l_vPosition + transform.up * FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetEyeHeight();
				FuzzyGameState.LoreleiState.l_bIsMoving = FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetLastFrameTranslateVelocity() > 0.01f;
				FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom = FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetCurrentRoom();
				FuzzyGameState.LoreleiState.l_hCurrentLoreleiSpace = FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetCurrentSpace();
				FuzzyGameState.LoreleiState.l_hLoreleiInstance.UpdateInventoryInteractTransform();
			}
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x000E51F2 File Offset: 0x000E33F2
		public static void UpdateInteractInRange()
		{
			if (FuzzyGameState.LoreleiState.l_hLoreleiInstance != null)
			{
				FuzzyGameState.LoreleiState.l_hLastInteractInRange = FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetLastInteractInRange();
				if (FuzzyGameState.LoreleiState.l_hLastInteractInRange != null && FuzzyGameState.LoreleiState.l_hLastInteractInRange.IsAutoInteract())
				{
					FuzzyGameState.LoreleiState.l_hLastInteractInRange = null;
				}
			}
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x000E522F File Offset: 0x000E342F
		public static void OnUnload()
		{
			FuzzyGameState.LoreleiState.l_hLoreleiInstance = null;
			FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom = null;
			FuzzyGameState.LoreleiState.l_hCurrentLoreleiSpace = null;
		}

		// Token: 0x040021EF RID: 8687
		public static Vector3 l_vRight;

		// Token: 0x040021F0 RID: 8688
		public static Vector3 l_vForward;

		// Token: 0x040021F1 RID: 8689
		public static Vector3 l_vPosition;

		// Token: 0x040021F2 RID: 8690
		public static Vector3 l_vCenterPosition;

		// Token: 0x040021F3 RID: 8691
		public static Vector3 l_vEyeHeightPosition;

		// Token: 0x040021F4 RID: 8692
		public static bool l_bIsMoving;

		// Token: 0x040021F5 RID: 8693
		public static Lorelei l_hLoreleiInstance;

		// Token: 0x040021F6 RID: 8694
		public static LoreleiInput l_hLoreleiInput;

		// Token: 0x040021F7 RID: 8695
		public static Interact l_hLastInteractInRange;

		// Token: 0x040021F8 RID: 8696
		public static RoomParent l_hCurrentLoreleiRoom;

		// Token: 0x040021F9 RID: 8697
		public static SpaceParent l_hCurrentLoreleiSpace;
	}

	// Token: 0x0200026F RID: 623
	public static class RudiState
	{
		// Token: 0x06001BFF RID: 7167 RVA: 0x000E5244 File Offset: 0x000E3444
		public static void UpdatePosition()
		{
			if (FuzzyGameState.RudiState.l_hRudiInstance != null)
			{
				FuzzyGameState.RudiState.l_vForward = FuzzyGameState.RudiState.l_hRudiInstance.GetTransform().forward;
				FuzzyGameState.RudiState.l_vPosition = FuzzyGameState.RudiState.l_hRudiInstance.GetCurrentPos();
				FuzzyGameState.RudiState.l_bIsMoving = FuzzyGameState.RudiState.l_hRudiInstance.GetLastFrameTranslateVelocity() > 0.01f;
			}
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x000E5297 File Offset: 0x000E3497
		public static void OnUnload()
		{
			FuzzyGameState.RudiState.l_hRudiInstance = null;
		}

		// Token: 0x040021FA RID: 8698
		public static Vector3 l_vForward;

		// Token: 0x040021FB RID: 8699
		public static Vector3 l_vPosition;

		// Token: 0x040021FC RID: 8700
		public static bool l_bIsMoving;

		// Token: 0x040021FD RID: 8701
		public static Rudi l_hRudiInstance;
	}
}
