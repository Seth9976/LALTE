using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Token: 0x02000054 RID: 84
public static class SGFW
{
	// Token: 0x1700001B RID: 27
	// (get) Token: 0x0600030C RID: 780 RVA: 0x000151D4 File Offset: 0x000133D4
	public static GameObject GameCore
	{
		get
		{
			if (SGFW.GameCoreInst != null)
			{
				return SGFW.GameCoreInst;
			}
			SGFW.GameCoreInst = GameObject.FindGameObjectWithTag("SGFW");
			if (SGFW.GameCoreInst == null)
			{
				SGFW.GameCoreInst = new GameObject("gamecore");
				SGFW.GameCoreInst.tag = "SGFW";
				global::UnityEngine.Object.DontDestroyOnLoad(SGFW.GameCoreInst);
			}
			return SGFW.GameCoreInst;
		}
	}

	// Token: 0x1700001C RID: 28
	// (get) Token: 0x0600030D RID: 781 RVA: 0x0001523D File Offset: 0x0001343D
	public static SGGameLogic GameLogic
	{
		get
		{
			if (!Application.isPlaying)
			{
				return null;
			}
			if (SGFW.GameLogicInst != null)
			{
				return SGFW.GameLogicInst;
			}
			SGFW.GameLogicInst = SGFW.GameCore.AddComponent<SGGameLogic>();
			SGFW.GameLogicInst.enabled = false;
			return SGFW.GameLogicInst;
		}
	}

	// Token: 0x1700001D RID: 29
	// (get) Token: 0x0600030E RID: 782 RVA: 0x0001527A File Offset: 0x0001347A
	public static SGLevelManager LevelManager
	{
		get
		{
			if (!Application.isPlaying)
			{
				return null;
			}
			if (SGFW.LevelManagerInst != null)
			{
				return SGFW.LevelManagerInst;
			}
			SGFW.LevelManagerInst = SGFW.GameCore.AddComponent<SGLevelManager>();
			return SGFW.LevelManagerInst;
		}
	}

	// Token: 0x1700001E RID: 30
	// (get) Token: 0x0600030F RID: 783 RVA: 0x000152AC File Offset: 0x000134AC
	// (set) Token: 0x06000310 RID: 784 RVA: 0x000152C6 File Offset: 0x000134C6
	public static SGGameAudio GameAudio
	{
		get
		{
			if (SGFW.GameAudioInst != null)
			{
				return SGFW.GameAudioInst;
			}
			return SGFW.GameAudioInst = new SGGameAudio();
		}
		private set
		{
		}
	}

	// Token: 0x1700001F RID: 31
	// (get) Token: 0x06000311 RID: 785 RVA: 0x000152C8 File Offset: 0x000134C8
	// (set) Token: 0x06000312 RID: 786 RVA: 0x000152EA File Offset: 0x000134EA
	public static SGDeviceSpecific DeviceSpecific
	{
		get
		{
			if (SGFW.DeviceSpecificInst == null)
			{
				SGFW.DeviceSpecificInst = new SGDeviceSpecific();
				SGFW.DeviceSpecificInst.Init();
			}
			return SGFW.DeviceSpecificInst;
		}
		private set
		{
		}
	}

	// Token: 0x17000020 RID: 32
	// (get) Token: 0x06000313 RID: 787 RVA: 0x000152EC File Offset: 0x000134EC
	public static SGGameProfile GameProfile
	{
		get
		{
			if (SGFW.GameProfileInst != null)
			{
				return SGFW.GameProfileInst;
			}
			return SGFW.GameProfileInst = new SGGameProfile(false);
		}
	}

	// Token: 0x17000021 RID: 33
	// (get) Token: 0x06000314 RID: 788 RVA: 0x00015307 File Offset: 0x00013507
	public static SGGameInput GameInput
	{
		get
		{
			if (SGFW.GameInputInst != null)
			{
				return SGFW.GameInputInst;
			}
			return SGFW.GameInputInst = new SGGameInput();
		}
	}

	// Token: 0x17000022 RID: 34
	// (get) Token: 0x06000315 RID: 789 RVA: 0x00015324 File Offset: 0x00013524
	public static SGGameRumble GameRumble
	{
		get
		{
			if (!Application.isPlaying)
			{
				return null;
			}
			if (SGFW.GameRumbleInst == null)
			{
				SGFW.GameRumbleInst = global::UnityEngine.Object.FindFirstObjectByType<SGGameRumble>();
				if (SGFW.GameRumbleInst == null)
				{
					SGFW.GameRumbleInst = new GameObject("game_rumble").AddComponent<SGGameRumble>();
					SGFW.GameRumbleInst.transform.SetParent(SGFW.GameCore.transform, false);
				}
			}
			return SGFW.GameRumbleInst;
		}
	}

	// Token: 0x17000023 RID: 35
	// (get) Token: 0x06000316 RID: 790 RVA: 0x00015394 File Offset: 0x00013594
	public static SGTextHandler TextHandler
	{
		get
		{
			if (SGFW.l_hTextHandlerInst == null)
			{
				SGFW.l_hTextHandlerInst = global::UnityEngine.Object.FindObjectOfType<SGTextHandler>();
				if (SGFW.l_hTextHandlerInst == null)
				{
					GameObject gameObject = new GameObject("text_handler");
					SGFW.l_hTextHandlerInst = gameObject.AddComponent<SGTextHandler>();
					gameObject.transform.SetParent(SGFW.GameCore.transform, false);
				}
			}
			return SGFW.l_hTextHandlerInst;
		}
	}

	// Token: 0x06000317 RID: 791 RVA: 0x000153F4 File Offset: 0x000135F4
	public static void HideOnScreenDebug()
	{
		SGFW.l_bOnScreenDebug = false;
	}

	// Token: 0x06000318 RID: 792 RVA: 0x000153FC File Offset: 0x000135FC
	public static bool IsOnScreenDebugActive()
	{
		return SGFW.l_bOnScreenDebug;
	}

	// Token: 0x06000319 RID: 793 RVA: 0x00015403 File Offset: 0x00013603
	public static void CheckToggleOnScreenDebug()
	{
	}

	// Token: 0x0600031A RID: 794 RVA: 0x00015405 File Offset: 0x00013605
	public static void HideOnScreenOverlay()
	{
		SGFW.l_bOnScreenOverlay = false;
	}

	// Token: 0x0600031B RID: 795 RVA: 0x0001540D File Offset: 0x0001360D
	public static bool IsOnScreenOverlayActive()
	{
		return SGFW.l_bOnScreenOverlay;
	}

	// Token: 0x0600031C RID: 796 RVA: 0x00015414 File Offset: 0x00013614
	public static void CheckToggleOnScreenOverlay()
	{
	}

	// Token: 0x0600031D RID: 797 RVA: 0x00015416 File Offset: 0x00013616
	public static void CheckDebugKeyPress()
	{
		if (Input.GetKey(KeyCode.X) && Input.GetKey(KeyCode.Z))
		{
			if (!SGFW.l_bDebugSkipComboPressed)
			{
				SGFW.l_bDebugSkipComboPressed = true;
				SGFW.l_nDebugSkipComboLastFrame = Time.frameCount;
				return;
			}
		}
		else
		{
			SGFW.l_bDebugSkipComboPressed = false;
		}
	}

	// Token: 0x0600031E RID: 798 RVA: 0x00015448 File Offset: 0x00013648
	private static bool IsDebugSkipComboPressed()
	{
		return SGFW.l_bDebugSkipComboPressed && Time.frameCount - SGFW.l_nDebugSkipComboLastFrame < 2;
	}

	// Token: 0x0600031F RID: 799 RVA: 0x00015461 File Offset: 0x00013661
	public static bool IsDebugSkipRequested()
	{
		return false;
	}

	// Token: 0x06000320 RID: 800 RVA: 0x00015464 File Offset: 0x00013664
	public static bool IsDebugSolveRequested()
	{
		return false;
	}

	// Token: 0x04000527 RID: 1319
	private static GameObject GameCoreInst = null;

	// Token: 0x04000528 RID: 1320
	private static SGGameLogic GameLogicInst = null;

	// Token: 0x04000529 RID: 1321
	private static SGLevelManager LevelManagerInst = null;

	// Token: 0x0400052A RID: 1322
	private static SGGameAudio GameAudioInst = null;

	// Token: 0x0400052B RID: 1323
	private static SGDeviceSpecific DeviceSpecificInst = null;

	// Token: 0x0400052C RID: 1324
	private static SGGameProfile GameProfileInst = null;

	// Token: 0x0400052D RID: 1325
	private static SGGameInput GameInputInst = null;

	// Token: 0x0400052E RID: 1326
	private static SGGameRumble GameRumbleInst = null;

	// Token: 0x0400052F RID: 1327
	private static SGTextHandler l_hTextHandlerInst = null;

	// Token: 0x04000530 RID: 1328
	private static bool l_bOnScreenDebug = false;

	// Token: 0x04000531 RID: 1329
	private static float l_fOnScreenDebugRequestTimer = 0f;

	// Token: 0x04000532 RID: 1330
	private static bool l_bOnScreenOverlay = false;

	// Token: 0x04000533 RID: 1331
	private static float l_fDebugSolveRequestTimer = 0f;

	// Token: 0x04000534 RID: 1332
	private static int l_nDebugSkipComboLastFrame = -1;

	// Token: 0x04000535 RID: 1333
	private static bool l_bDebugSkipComboPressed = false;

	// Token: 0x0200022D RID: 557
	public static class NoLazyCreate
	{
		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06001B25 RID: 6949 RVA: 0x000E0DA2 File Offset: 0x000DEFA2
		public static SGGameLogic GameLogic
		{
			get
			{
				return SGFW.GameLogicInst;
			}
		}
	}

	// Token: 0x0200022E RID: 558
	public static class GameUtils
	{
		// Token: 0x06001B26 RID: 6950 RVA: 0x000E0DAC File Offset: 0x000DEFAC
		public static float SnapToClosest(float fCurrentValue, float fSnapValue)
		{
			float num = Mathf.Sign(fCurrentValue);
			int num2 = (int)(Mathf.Abs(fCurrentValue) / fSnapValue);
			fCurrentValue = Mathf.Abs(fCurrentValue) - (float)num2 * fSnapValue;
			fCurrentValue = ((fCurrentValue < fSnapValue * 0.5f) ? 0f : fSnapValue);
			fCurrentValue += (float)num2 * fSnapValue;
			fCurrentValue *= num;
			return fCurrentValue;
		}

		// Token: 0x06001B27 RID: 6951 RVA: 0x000E0DF9 File Offset: 0x000DEFF9
		public static Vector2 SnapToClosest(Vector2 vCurrentValue, float fSnapValue)
		{
			vCurrentValue.x = SGFW.GameUtils.SnapToClosest(vCurrentValue.x, fSnapValue);
			vCurrentValue.y = SGFW.GameUtils.SnapToClosest(vCurrentValue.y, fSnapValue);
			return vCurrentValue;
		}

		// Token: 0x06001B28 RID: 6952 RVA: 0x000E0E22 File Offset: 0x000DF022
		public static Vector3 SnapToClosest(Vector3 vCurrentValue, float fSnapValue)
		{
			vCurrentValue.x = SGFW.GameUtils.SnapToClosest(vCurrentValue.x, fSnapValue);
			vCurrentValue.y = SGFW.GameUtils.SnapToClosest(vCurrentValue.y, fSnapValue);
			vCurrentValue.z = SGFW.GameUtils.SnapToClosest(vCurrentValue.z, fSnapValue);
			return vCurrentValue;
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x000E0E60 File Offset: 0x000DF060
		public static Vector4 SnapToClosest(Vector4 vCurrentValue, float fSnapValue)
		{
			vCurrentValue.x = SGFW.GameUtils.SnapToClosest(vCurrentValue.x, fSnapValue);
			vCurrentValue.y = SGFW.GameUtils.SnapToClosest(vCurrentValue.y, fSnapValue);
			vCurrentValue.z = SGFW.GameUtils.SnapToClosest(vCurrentValue.z, fSnapValue);
			vCurrentValue.w = SGFW.GameUtils.SnapToClosest(vCurrentValue.w, fSnapValue);
			return vCurrentValue;
		}

		// Token: 0x06001B2A RID: 6954 RVA: 0x000E0EBA File Offset: 0x000DF0BA
		public static float GetSmoothInterpolator(float fValue)
		{
			return (Mathf.Sin(-1.570795f + 3.14159f * Mathf.Clamp01(fValue)) + 1f) * 0.5f;
		}

		// Token: 0x06001B2B RID: 6955 RVA: 0x000E0EDF File Offset: 0x000DF0DF
		public static Vector3 ProjectVectorOnPlane(Vector3 vPlaneNormal, Vector3 vVector)
		{
			return vVector - Vector3.Dot(vVector, vPlaneNormal) * vPlaneNormal;
		}

		// Token: 0x06001B2C RID: 6956 RVA: 0x000E0EF4 File Offset: 0x000DF0F4
		public static Vector3 ProjectPointLine(Vector3 vPoint, Vector3 vLineStart, Vector3 vLineEnd)
		{
			Vector3 vector = vPoint - vLineStart;
			Vector3 vector2 = vLineEnd - vLineStart;
			float magnitude = vector2.magnitude;
			Vector3 vector3 = vector2;
			if (magnitude > 1E-06f)
			{
				vector3 /= magnitude;
			}
			float num = Vector3.Dot(vector3, vector);
			num = Mathf.Clamp(num, 0f, magnitude);
			return vLineStart + vector3 * num;
		}

		// Token: 0x06001B2D RID: 6957 RVA: 0x000E0F51 File Offset: 0x000DF151
		public static float DistancePointLine(Vector3 vPoint, Vector3 vLineStart, Vector3 vLineEnd)
		{
			return Vector3.Magnitude(SGFW.GameUtils.ProjectPointLine(vPoint, vLineStart, vLineEnd) - vPoint);
		}

		// Token: 0x06001B2E RID: 6958 RVA: 0x000E0F66 File Offset: 0x000DF166
		public static bool IsPointBehindPlane(Vector3 vPoint, Vector3 vPlanePos, Vector3 vPlaneNormal)
		{
			SGFW.GameUtils.l_hSharedPlane.SetNormalAndPosition(vPlaneNormal, vPlanePos);
			return !SGFW.GameUtils.l_hSharedPlane.GetSide(vPoint);
		}

		// Token: 0x06001B2F RID: 6959 RVA: 0x000E0F84 File Offset: 0x000DF184
		public static int ExtractDigitsReversed(int nNumber, int[] nDigitsOut)
		{
			if (nNumber == 0)
			{
				nDigitsOut[0] = 0;
				return 1;
			}
			int num = 0;
			while (nNumber > 0)
			{
				nDigitsOut[num++] = nNumber % 10;
				nNumber /= 10;
			}
			return num;
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x000E0FB4 File Offset: 0x000DF1B4
		public static int ExtractDigits(int nNumber, int[] nDigitsOut)
		{
			int num = SGFW.GameUtils.ExtractDigitsReversed(nNumber, nDigitsOut);
			if (num > 1)
			{
				int i = 0;
				int num2 = num - 1;
				while (i < num2)
				{
					int num3 = nDigitsOut[i];
					nDigitsOut[i] = nDigitsOut[num2];
					nDigitsOut[num2] = num3;
					i++;
					num2--;
				}
			}
			return num;
		}

		// Token: 0x06001B31 RID: 6961 RVA: 0x000E0FF0 File Offset: 0x000DF1F0
		public static void AppendIntegerString(List<string> hIntegerString, int nNumber)
		{
			if (nNumber < 0)
			{
				hIntegerString.Add("-");
			}
			int i = 0;
			int num = SGFW.GameUtils.ExtractDigits(Mathf.Abs(nNumber), SGFW.GameUtils.l_hAppendIntegerDigitsCache);
			while (i < num)
			{
				hIntegerString.Add(SGFW.GameUtils.l_hDigits[SGFW.GameUtils.l_hAppendIntegerDigitsCache[i]]);
				i++;
			}
		}

		// Token: 0x06001B32 RID: 6962 RVA: 0x000E103C File Offset: 0x000DF23C
		public static void AppendIntegerString(List<char> hIntegerString, int nNumber)
		{
			if (nNumber < 0)
			{
				hIntegerString.Add('-');
			}
			int i = 0;
			int num = SGFW.GameUtils.ExtractDigits(Mathf.Abs(nNumber), SGFW.GameUtils.l_hAppendIntegerDigitsCache);
			while (i < num)
			{
				hIntegerString.Add(SGFW.GameUtils.l_hDigitsChar[SGFW.GameUtils.l_hAppendIntegerDigitsCache[i]]);
				i++;
			}
		}

		// Token: 0x06001B33 RID: 6963 RVA: 0x000E1085 File Offset: 0x000DF285
		public static void GetIntegerString(List<string> hIntegerString, int nNumber)
		{
			hIntegerString.Clear();
			SGFW.GameUtils.AppendIntegerString(hIntegerString, nNumber);
		}

		// Token: 0x06001B34 RID: 6964 RVA: 0x000E1094 File Offset: 0x000DF294
		public static void MatrixMultiply(ref Matrix4x4 mLhs, ref Matrix4x4 mRhs, out Matrix4x4 mResult)
		{
			mResult.m00 = mLhs.m00 * mRhs.m00 + mLhs.m01 * mRhs.m10 + mLhs.m02 * mRhs.m20 + mLhs.m03 * mRhs.m30;
			mResult.m01 = mLhs.m00 * mRhs.m01 + mLhs.m01 * mRhs.m11 + mLhs.m02 * mRhs.m21 + mLhs.m03 * mRhs.m31;
			mResult.m02 = mLhs.m00 * mRhs.m02 + mLhs.m01 * mRhs.m12 + mLhs.m02 * mRhs.m22 + mLhs.m03 * mRhs.m32;
			mResult.m03 = mLhs.m00 * mRhs.m03 + mLhs.m01 * mRhs.m13 + mLhs.m02 * mRhs.m23 + mLhs.m03 * mRhs.m33;
			mResult.m10 = mLhs.m10 * mRhs.m00 + mLhs.m11 * mRhs.m10 + mLhs.m12 * mRhs.m20 + mLhs.m13 * mRhs.m30;
			mResult.m11 = mLhs.m10 * mRhs.m01 + mLhs.m11 * mRhs.m11 + mLhs.m12 * mRhs.m21 + mLhs.m13 * mRhs.m31;
			mResult.m12 = mLhs.m10 * mRhs.m02 + mLhs.m11 * mRhs.m12 + mLhs.m12 * mRhs.m22 + mLhs.m13 * mRhs.m32;
			mResult.m13 = mLhs.m10 * mRhs.m03 + mLhs.m11 * mRhs.m13 + mLhs.m12 * mRhs.m23 + mLhs.m13 * mRhs.m33;
			mResult.m20 = mLhs.m20 * mRhs.m00 + mLhs.m21 * mRhs.m10 + mLhs.m22 * mRhs.m20 + mLhs.m23 * mRhs.m30;
			mResult.m21 = mLhs.m20 * mRhs.m01 + mLhs.m21 * mRhs.m11 + mLhs.m22 * mRhs.m21 + mLhs.m23 * mRhs.m31;
			mResult.m22 = mLhs.m20 * mRhs.m02 + mLhs.m21 * mRhs.m12 + mLhs.m22 * mRhs.m22 + mLhs.m23 * mRhs.m32;
			mResult.m23 = mLhs.m20 * mRhs.m03 + mLhs.m21 * mRhs.m13 + mLhs.m22 * mRhs.m23 + mLhs.m23 * mRhs.m33;
			mResult.m30 = mLhs.m30 * mRhs.m00 + mLhs.m31 * mRhs.m10 + mLhs.m32 * mRhs.m20 + mLhs.m33 * mRhs.m30;
			mResult.m31 = mLhs.m30 * mRhs.m01 + mLhs.m31 * mRhs.m11 + mLhs.m32 * mRhs.m21 + mLhs.m33 * mRhs.m31;
			mResult.m32 = mLhs.m30 * mRhs.m02 + mLhs.m31 * mRhs.m12 + mLhs.m32 * mRhs.m22 + mLhs.m33 * mRhs.m32;
			mResult.m33 = mLhs.m30 * mRhs.m03 + mLhs.m31 * mRhs.m13 + mLhs.m32 * mRhs.m23 + mLhs.m33 * mRhs.m33;
		}

		// Token: 0x06001B35 RID: 6965 RVA: 0x000E1474 File Offset: 0x000DF674
		public static void MatrixMultiply_4x3(ref Matrix4x4 mLhs, ref Matrix4x4 mRhs, out Matrix4x4 mResult)
		{
			mResult.m00 = mLhs.m00 * mRhs.m00 + mLhs.m01 * mRhs.m10 + mLhs.m02 * mRhs.m20;
			mResult.m01 = mLhs.m00 * mRhs.m01 + mLhs.m01 * mRhs.m11 + mLhs.m02 * mRhs.m21;
			mResult.m02 = mLhs.m00 * mRhs.m02 + mLhs.m01 * mRhs.m12 + mLhs.m02 * mRhs.m22;
			mResult.m03 = mLhs.m00 * mRhs.m03 + mLhs.m01 * mRhs.m13 + mLhs.m02 * mRhs.m23 + mLhs.m03;
			mResult.m10 = mLhs.m10 * mRhs.m00 + mLhs.m11 * mRhs.m10 + mLhs.m12 * mRhs.m20;
			mResult.m11 = mLhs.m10 * mRhs.m01 + mLhs.m11 * mRhs.m11 + mLhs.m12 * mRhs.m21;
			mResult.m12 = mLhs.m10 * mRhs.m02 + mLhs.m11 * mRhs.m12 + mLhs.m12 * mRhs.m22;
			mResult.m13 = mLhs.m10 * mRhs.m03 + mLhs.m11 * mRhs.m13 + mLhs.m12 * mRhs.m23 + mLhs.m13;
			mResult.m20 = mLhs.m20 * mRhs.m00 + mLhs.m21 * mRhs.m10 + mLhs.m22 * mRhs.m20;
			mResult.m21 = mLhs.m20 * mRhs.m01 + mLhs.m21 * mRhs.m11 + mLhs.m22 * mRhs.m21;
			mResult.m22 = mLhs.m20 * mRhs.m02 + mLhs.m21 * mRhs.m12 + mLhs.m22 * mRhs.m22;
			mResult.m23 = mLhs.m20 * mRhs.m03 + mLhs.m21 * mRhs.m13 + mLhs.m22 * mRhs.m23 + mLhs.m23;
			mResult.m30 = 0f;
			mResult.m31 = 0f;
			mResult.m32 = 0f;
			mResult.m33 = 1f;
		}

		// Token: 0x06001B36 RID: 6966 RVA: 0x000E16F8 File Offset: 0x000DF8F8
		public static void MatrixMultiply_Translate(ref Matrix4x4 mLhs, Vector3 vTranslation, out Matrix4x4 mResult)
		{
			mResult.m00 = mLhs.m00;
			mResult.m01 = mLhs.m01;
			mResult.m02 = mLhs.m02;
			mResult.m03 = mLhs.m00 * vTranslation.x + mLhs.m01 * vTranslation.y + mLhs.m02 * vTranslation.z + mLhs.m03;
			mResult.m10 = mLhs.m10;
			mResult.m11 = mLhs.m11;
			mResult.m12 = mLhs.m12;
			mResult.m13 = mLhs.m10 * vTranslation.x + mLhs.m11 * vTranslation.y + mLhs.m12 * vTranslation.z + mLhs.m13;
			mResult.m20 = mLhs.m20;
			mResult.m21 = mLhs.m21;
			mResult.m22 = mLhs.m22;
			mResult.m23 = mLhs.m20 * vTranslation.x + mLhs.m21 * vTranslation.y + mLhs.m22 * vTranslation.z + mLhs.m23;
			mResult.m30 = 0f;
			mResult.m31 = 0f;
			mResult.m32 = 0f;
			mResult.m33 = 1f;
		}

		// Token: 0x06001B37 RID: 6967 RVA: 0x000E1840 File Offset: 0x000DFA40
		public static void MatrixMultiply_TranslateInPlace(ref Matrix4x4 mLhs, Vector3 vTranslation)
		{
			mLhs.m03 = mLhs.m00 * vTranslation.x + mLhs.m01 * vTranslation.y + mLhs.m02 * vTranslation.z + mLhs.m03;
			mLhs.m13 = mLhs.m10 * vTranslation.x + mLhs.m11 * vTranslation.y + mLhs.m12 * vTranslation.z + mLhs.m13;
			mLhs.m23 = mLhs.m20 * vTranslation.x + mLhs.m21 * vTranslation.y + mLhs.m22 * vTranslation.z + mLhs.m23;
		}

		// Token: 0x06001B38 RID: 6968 RVA: 0x000E18F0 File Offset: 0x000DFAF0
		public static void MatrixMultiply_TranslateInPlace(ref Matrix4x4 mLhs, float fX, float fY, float fZ)
		{
			mLhs.m03 = mLhs.m00 * fX + mLhs.m01 * fY + mLhs.m02 * fZ + mLhs.m03;
			mLhs.m13 = mLhs.m10 * fX + mLhs.m11 * fY + mLhs.m12 * fZ + mLhs.m13;
			mLhs.m23 = mLhs.m20 * fX + mLhs.m21 * fY + mLhs.m22 * fZ + mLhs.m23;
		}

		// Token: 0x06001B39 RID: 6969 RVA: 0x000E1972 File Offset: 0x000DFB72
		public static void Matrix4x4_GetTranslation(ref Matrix4x4 mMatrix, out Vector3 vTranslation)
		{
			vTranslation.x = mMatrix.m03;
			vTranslation.y = mMatrix.m13;
			vTranslation.z = mMatrix.m23;
		}

		// Token: 0x06001B3A RID: 6970 RVA: 0x000E1998 File Offset: 0x000DFB98
		public static void Matrix4x4_SetTranslation(ref Matrix4x4 mMatrix, Vector3 vTranslation)
		{
			mMatrix.m03 = vTranslation.x;
			mMatrix.m13 = vTranslation.y;
			mMatrix.m23 = vTranslation.z;
		}

		// Token: 0x06001B3B RID: 6971 RVA: 0x000E19C0 File Offset: 0x000DFBC0
		public static void MatrixMultiply3(ref Matrix4x4 mA, ref Matrix4x4 mB, ref Matrix4x4 mC, out Matrix4x4 mResult)
		{
			Matrix4x4 matrix4x;
			SGFW.GameUtils.MatrixMultiply(ref mB, ref mC, out matrix4x);
			SGFW.GameUtils.MatrixMultiply(ref mA, ref matrix4x, out mResult);
		}

		// Token: 0x06001B3C RID: 6972 RVA: 0x000E19E0 File Offset: 0x000DFBE0
		public static void MatrixMultiply3_4x3(ref Matrix4x4 mA, ref Matrix4x4 mB, ref Matrix4x4 mC, out Matrix4x4 mResult)
		{
			Matrix4x4 matrix4x;
			SGFW.GameUtils.MatrixMultiply_4x3(ref mB, ref mC, out matrix4x);
			SGFW.GameUtils.MatrixMultiply_4x3(ref mA, ref matrix4x, out mResult);
		}

		// Token: 0x040020AF RID: 8367
		private static Plane l_hSharedPlane = default(Plane);

		// Token: 0x040020B0 RID: 8368
		private static int[] l_hAppendIntegerDigitsCache = new int[32];

		// Token: 0x040020B1 RID: 8369
		private static readonly string[] l_hDigits = new string[] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };

		// Token: 0x040020B2 RID: 8370
		private static readonly char[] l_hDigitsChar = new char[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };

		// Token: 0x020004EE RID: 1262
		public struct RawObjectInstanceComparer<T> : IEqualityComparer<T> where T : class
		{
			// Token: 0x06002188 RID: 8584 RVA: 0x000FC171 File Offset: 0x000FA371
			public bool Equals(T x, T y)
			{
				return x == y;
			}

			// Token: 0x06002189 RID: 8585 RVA: 0x000FC181 File Offset: 0x000FA381
			public int GetHashCode(T obj)
			{
				return obj.GetHashCode();
			}
		}

		// Token: 0x020004EF RID: 1263
		[Serializable]
		public class SGVector3Curve
		{
			// Token: 0x0600218A RID: 8586 RVA: 0x000FC18E File Offset: 0x000FA38E
			private static List<float> GetTempFloatList()
			{
				SGFW.GameUtils.SGVector3Curve.l_hTempList.Clear();
				return SGFW.GameUtils.SGVector3Curve.l_hTempList;
			}

			// Token: 0x0600218B RID: 8587 RVA: 0x000FC19F File Offset: 0x000FA39F
			public SGVector3Curve()
			{
				this.CURVE_AXIS_X = new AnimationCurve();
				this.CURVE_AXIS_Y = new AnimationCurve();
				this.CURVE_AXIS_Z = new AnimationCurve();
			}

			// Token: 0x0600218C RID: 8588 RVA: 0x000FC1C8 File Offset: 0x000FA3C8
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool HasKeys()
			{
				return this.CURVE_AXIS_X.length != 0;
			}

			// Token: 0x0600218D RID: 8589 RVA: 0x000FC1D8 File Offset: 0x000FA3D8
			public void ClearKeys()
			{
				this.CURVE_AXIS_X.keys = SGFW.GameUtils.SGVector3Curve.l_hEmptyKeyFrames;
				this.CURVE_AXIS_Y.keys = SGFW.GameUtils.SGVector3Curve.l_hEmptyKeyFrames;
				this.CURVE_AXIS_Z.keys = SGFW.GameUtils.SGVector3Curve.l_hEmptyKeyFrames;
			}

			// Token: 0x0600218E RID: 8590 RVA: 0x000FC20A File Offset: 0x000FA40A
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			private Keyframe Push(float fTime, float fValue, float fInTangent, float fOutTangent)
			{
				return new Keyframe(fTime, fValue, fInTangent, fOutTangent);
			}

			// Token: 0x0600218F RID: 8591 RVA: 0x000FC218 File Offset: 0x000FA418
			public void AddKeys(float fTimeStep, ref List<Vector3> hData)
			{
				this.ClearKeys();
				Vector3 vector = Vector3.zero;
				Vector3 zero = Vector3.zero;
				int i = 0;
				int count = hData.Count;
				while (i < count)
				{
					Vector3 vector2 = hData[i];
					float num = (float)i * fTimeStep;
					vector = zero;
					if (i < count - 1)
					{
						Vector3 vector3 = hData[i + 1];
						zero.x = (vector3.x - vector2.x) / fTimeStep;
						zero.y = (vector3.y - vector2.y) / fTimeStep;
						zero.z = (vector3.z - vector2.z) / fTimeStep;
					}
					this.CURVE_AXIS_X.AddKey(this.Push(num, vector2.x, vector.x, zero.x));
					this.CURVE_AXIS_Y.AddKey(this.Push(num, vector2.y, vector.y, zero.y));
					this.CURVE_AXIS_Z.AddKey(this.Push(num, vector2.z, vector.z, zero.z));
					i++;
				}
			}

			// Token: 0x06002190 RID: 8592 RVA: 0x000FC334 File Offset: 0x000FA534
			public void AddKeys(float fTotalTime, ref List<float> hTime, ref List<Vector3> hData, bool bForceConstant, AnimationCurve hTimeCurve = null)
			{
				this.ClearKeys();
				Vector3 vector = (bForceConstant ? new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity) : Vector3.zero);
				Vector3 vector2 = (bForceConstant ? new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity) : Vector3.zero);
				List<float> list;
				if (hTimeCurve != null)
				{
					list = SGFW.GameUtils.SGVector3Curve.GetTempFloatList();
					for (int i = 0; i < hTime.Count; i++)
					{
						list.Add(hTimeCurve.Evaluate(hTime[i] / fTotalTime) * fTotalTime);
					}
				}
				else
				{
					list = hTime;
				}
				if (hTime.Count == 0 || hData.Count == 0)
				{
					return;
				}
				int j = 0;
				int num = hData.Count - 1;
				while (j < num)
				{
					float num2 = list[j];
					Vector3 vector3 = hData[j];
					if (!bForceConstant)
					{
						vector = vector2;
						float num3 = list[j + 1] - num2;
						Vector3 vector4 = hData[j + 1];
						vector2.x = (vector4.x - vector3.x) / num3;
						vector2.y = (vector4.y - vector3.y) / num3;
						vector2.z = (vector4.z - vector3.z) / num3;
					}
					this.CURVE_AXIS_X.AddKey(this.Push(num2, vector3.x, vector.x, vector2.x));
					this.CURVE_AXIS_Y.AddKey(this.Push(num2, vector3.y, vector.y, vector2.y));
					this.CURVE_AXIS_Z.AddKey(this.Push(num2, vector3.z, vector.z, vector2.z));
					j++;
				}
				Vector3 vector5 = hData[hData.Count - 1];
				this.CURVE_AXIS_X.AddKey(this.Push(fTotalTime, vector5.x, vector2.x, vector2.x));
				this.CURVE_AXIS_Y.AddKey(this.Push(fTotalTime, vector5.y, vector2.y, vector2.y));
				this.CURVE_AXIS_Z.AddKey(this.Push(fTotalTime, vector5.z, vector2.z, vector2.z));
			}

			// Token: 0x06002191 RID: 8593 RVA: 0x000FC574 File Offset: 0x000FA774
			public void AddKeys(float fTotalTime, ref List<float> hTime, ref List<Vector3> hData, ref List<bool> hConstant, AnimationCurve hTimeCurve = null)
			{
				this.ClearKeys();
				Vector3 vector = Vector3.zero;
				Vector3 zero = Vector3.zero;
				List<float> list;
				if (hTimeCurve != null)
				{
					list = SGFW.GameUtils.SGVector3Curve.GetTempFloatList();
					for (int i = 0; i < hTime.Count; i++)
					{
						list.Add(hTimeCurve.Evaluate(hTime[i] / fTotalTime) * fTotalTime);
					}
				}
				else
				{
					list = hTime;
				}
				if (hTime.Count == 0 || hData.Count == 0)
				{
					return;
				}
				int j = 0;
				int num = hData.Count - 1;
				while (j < num)
				{
					float num2 = list[j];
					Vector3 vector2 = hData[j];
					vector = zero;
					if (hConstant[j + 1])
					{
						zero = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
					}
					else
					{
						float num3 = list[j + 1] - num2;
						Vector3 vector3 = hData[j + 1];
						zero.x = (vector3.x - vector2.x) / num3;
						zero.y = (vector3.y - vector2.y) / num3;
						zero.z = (vector3.z - vector2.z) / num3;
					}
					this.CURVE_AXIS_X.AddKey(this.Push(num2, vector2.x, vector.x, zero.x));
					this.CURVE_AXIS_Y.AddKey(this.Push(num2, vector2.y, vector.y, zero.y));
					this.CURVE_AXIS_Z.AddKey(this.Push(num2, vector2.z, vector.z, zero.z));
					j++;
				}
				Vector3 vector4 = hData[hData.Count - 1];
				this.CURVE_AXIS_X.AddKey(this.Push(fTotalTime, vector4.x, zero.x, zero.x));
				this.CURVE_AXIS_Y.AddKey(this.Push(fTotalTime, vector4.y, zero.y, zero.y));
				this.CURVE_AXIS_Z.AddKey(this.Push(fTotalTime, vector4.z, zero.z, zero.z));
			}

			// Token: 0x06002192 RID: 8594 RVA: 0x000FC7A0 File Offset: 0x000FA9A0
			public Vector3 Evaluate(float fTime)
			{
				Vector3 vector;
				vector.x = this.CURVE_AXIS_X.Evaluate(fTime);
				vector.y = this.CURVE_AXIS_Y.Evaluate(fTime);
				vector.z = this.CURVE_AXIS_Z.Evaluate(fTime);
				return vector;
			}

			// Token: 0x06002193 RID: 8595 RVA: 0x000FC7E7 File Offset: 0x000FA9E7
			public void Evaluate(float fTime, out Vector3 vRet)
			{
				vRet.x = this.CURVE_AXIS_X.Evaluate(fTime);
				vRet.y = this.CURVE_AXIS_Y.Evaluate(fTime);
				vRet.z = this.CURVE_AXIS_Z.Evaluate(fTime);
			}

			// Token: 0x04002E8B RID: 11915
			private static List<float> l_hTempList = new List<float>(1024);

			// Token: 0x04002E8C RID: 11916
			[CopyableAnimCurve]
			public AnimationCurve CURVE_AXIS_X;

			// Token: 0x04002E8D RID: 11917
			[CopyableAnimCurve]
			public AnimationCurve CURVE_AXIS_Y;

			// Token: 0x04002E8E RID: 11918
			[CopyableAnimCurve]
			public AnimationCurve CURVE_AXIS_Z;

			// Token: 0x04002E8F RID: 11919
			private static Keyframe[] l_hEmptyKeyFrames = new Keyframe[0];
		}

		// Token: 0x020004F0 RID: 1264
		[Serializable]
		public class SGVector4Curve
		{
			// Token: 0x06002195 RID: 8597 RVA: 0x000FC83B File Offset: 0x000FAA3B
			private static List<float> GetTempFloatList()
			{
				SGFW.GameUtils.SGVector4Curve.l_hTempList.Clear();
				return SGFW.GameUtils.SGVector4Curve.l_hTempList;
			}

			// Token: 0x06002196 RID: 8598 RVA: 0x000FC84C File Offset: 0x000FAA4C
			public SGVector4Curve()
			{
				this.CURVE_AXIS_X = new AnimationCurve();
				this.CURVE_AXIS_Y = new AnimationCurve();
				this.CURVE_AXIS_Z = new AnimationCurve();
				this.CURVE_AXIS_W = new AnimationCurve();
			}

			// Token: 0x06002197 RID: 8599 RVA: 0x000FC880 File Offset: 0x000FAA80
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool HasKeys()
			{
				return this.CURVE_AXIS_X.length != 0;
			}

			// Token: 0x06002198 RID: 8600 RVA: 0x000FC890 File Offset: 0x000FAA90
			public void ClearKeys()
			{
				this.CURVE_AXIS_X.keys = SGFW.GameUtils.SGVector4Curve.l_hEmptyKeyFrames;
				this.CURVE_AXIS_Y.keys = SGFW.GameUtils.SGVector4Curve.l_hEmptyKeyFrames;
				this.CURVE_AXIS_Z.keys = SGFW.GameUtils.SGVector4Curve.l_hEmptyKeyFrames;
				this.CURVE_AXIS_W.keys = SGFW.GameUtils.SGVector4Curve.l_hEmptyKeyFrames;
			}

			// Token: 0x06002199 RID: 8601 RVA: 0x000FC8DD File Offset: 0x000FAADD
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			private Keyframe Push(float fTime, float fValue, float fInTangent, float fOutTangent)
			{
				return new Keyframe(fTime, fValue, fInTangent, fOutTangent);
			}

			// Token: 0x0600219A RID: 8602 RVA: 0x000FC8EC File Offset: 0x000FAAEC
			public void AddKeys(float fTimeStep, ref List<Vector4> hData)
			{
				this.ClearKeys();
				Vector4 vector = Vector4.zero;
				Vector4 zero = Vector4.zero;
				int i = 0;
				int count = hData.Count;
				while (i < count)
				{
					Vector4 vector2 = hData[i];
					vector = zero;
					if (i < count - 1)
					{
						Vector4 vector3 = hData[i + 1];
						zero.x = (vector3.x - vector2.x) / fTimeStep;
						zero.y = (vector3.y - vector2.y) / fTimeStep;
						zero.z = (vector3.z - vector2.z) / fTimeStep;
						zero.w = (vector3.w - vector2.w) / fTimeStep;
					}
					this.CURVE_AXIS_X.AddKey(this.Push((float)i * fTimeStep, vector2.x, vector.x, zero.x));
					this.CURVE_AXIS_Y.AddKey(this.Push((float)i * fTimeStep, vector2.y, vector.y, zero.y));
					this.CURVE_AXIS_Z.AddKey(this.Push((float)i * fTimeStep, vector2.z, vector.z, zero.z));
					this.CURVE_AXIS_W.AddKey(this.Push((float)i * fTimeStep, vector2.w, vector.w, zero.w));
					i++;
				}
			}

			// Token: 0x0600219B RID: 8603 RVA: 0x000FCA48 File Offset: 0x000FAC48
			public void AddKeys(float fTotalTime, ref List<float> hTime, ref List<Vector4> hData, bool bForceConstant, AnimationCurve hTimeCurve = null)
			{
				this.ClearKeys();
				Vector4 vector = (bForceConstant ? new Vector4(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity) : Vector4.zero);
				Vector4 vector2 = (bForceConstant ? new Vector4(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity) : Vector4.zero);
				List<float> list;
				if (hTimeCurve != null)
				{
					list = SGFW.GameUtils.SGVector4Curve.GetTempFloatList();
					int i = 0;
					int count = hTime.Count;
					while (i < count)
					{
						list.Add(hTimeCurve.Evaluate(hTime[i] / fTotalTime) * fTotalTime);
						i++;
					}
				}
				else
				{
					list = hTime;
				}
				int j = 0;
				int num = hData.Count - 1;
				while (j < num)
				{
					float num2 = list[j];
					Vector4 vector3 = hData[j];
					if (!bForceConstant)
					{
						vector = vector2;
						float num3 = list[j + 1] - num2;
						Vector4 vector4 = hData[j + 1];
						vector2.x = (vector4.x - vector3.x) / num3;
						vector2.y = (vector4.y - vector3.y) / num3;
						vector2.z = (vector4.z - vector3.z) / num3;
						vector2.w = (vector4.w - vector3.w) / num3;
					}
					this.CURVE_AXIS_X.AddKey(this.Push(num2, vector3.x, vector.x, vector2.x));
					this.CURVE_AXIS_Y.AddKey(this.Push(num2, vector3.y, vector.y, vector2.y));
					this.CURVE_AXIS_Z.AddKey(this.Push(num2, vector3.z, vector.z, vector2.z));
					this.CURVE_AXIS_W.AddKey(this.Push(num2, vector3.w, vector.w, vector2.w));
					j++;
				}
				Vector4 vector5 = hData[hData.Count - 1];
				this.CURVE_AXIS_X.AddKey(this.Push(fTotalTime, vector5.x, vector2.x, vector2.x));
				this.CURVE_AXIS_Y.AddKey(this.Push(fTotalTime, vector5.y, vector2.y, vector2.y));
				this.CURVE_AXIS_Z.AddKey(this.Push(fTotalTime, vector5.z, vector2.z, vector2.z));
				this.CURVE_AXIS_W.AddKey(this.Push(fTotalTime, vector5.w, vector2.w, vector2.w));
			}

			// Token: 0x0600219C RID: 8604 RVA: 0x000FCCEC File Offset: 0x000FAEEC
			public void AddKeys(float fTotalTime, ref List<float> hTime, ref List<Vector4> hData, ref List<bool> hConstant, AnimationCurve hTimeCurve = null)
			{
				this.ClearKeys();
				Vector4 vector = Vector4.zero;
				Vector4 zero = Vector4.zero;
				List<float> list;
				if (hTimeCurve != null)
				{
					list = SGFW.GameUtils.SGVector4Curve.GetTempFloatList();
					for (int i = 0; i < hTime.Count; i++)
					{
						list.Add(hTimeCurve.Evaluate(hTime[i] / fTotalTime) * fTotalTime);
					}
				}
				else
				{
					list = hTime;
				}
				int j = 0;
				int num = hData.Count - 1;
				while (j < num)
				{
					float num2 = list[j];
					Vector4 vector2 = hData[j];
					vector = zero;
					if (hConstant[j + 1])
					{
						zero = new Vector4(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
					}
					else
					{
						float num3 = list[j + 1] - num2;
						Vector4 vector3 = hData[j + 1];
						zero.x = (vector3.x - vector2.x) / num3;
						zero.y = (vector3.y - vector2.y) / num3;
						zero.z = (vector3.z - vector2.z) / num3;
						zero.w = (vector3.w - vector2.w) / num3;
					}
					this.CURVE_AXIS_X.AddKey(this.Push(num2, vector2.x, vector.x, zero.x));
					this.CURVE_AXIS_Y.AddKey(this.Push(num2, vector2.y, vector.y, zero.y));
					this.CURVE_AXIS_Z.AddKey(this.Push(num2, vector2.z, vector.z, zero.z));
					this.CURVE_AXIS_W.AddKey(this.Push(num2, vector2.w, vector.w, zero.w));
					j++;
				}
				Vector4 vector4 = hData[hData.Count - 1];
				this.CURVE_AXIS_X.AddKey(this.Push(fTotalTime, vector4.x, zero.x, zero.x));
				this.CURVE_AXIS_Y.AddKey(this.Push(fTotalTime, vector4.y, zero.y, zero.y));
				this.CURVE_AXIS_Z.AddKey(this.Push(fTotalTime, vector4.z, zero.z, zero.z));
				this.CURVE_AXIS_W.AddKey(this.Push(fTotalTime, vector4.w, zero.w, zero.w));
			}

			// Token: 0x0600219D RID: 8605 RVA: 0x000FCF74 File Offset: 0x000FB174
			public float GetTotalTime()
			{
				if (!this.HasKeys())
				{
					return 0f;
				}
				return this.CURVE_AXIS_X[this.CURVE_AXIS_X.length - 1].time;
			}

			// Token: 0x0600219E RID: 8606 RVA: 0x000FCFB0 File Offset: 0x000FB1B0
			public Vector4 Evaluate(float fTime)
			{
				Vector4 vector;
				vector.x = this.CURVE_AXIS_X.Evaluate(fTime);
				vector.y = this.CURVE_AXIS_Y.Evaluate(fTime);
				vector.z = this.CURVE_AXIS_Z.Evaluate(fTime);
				vector.w = this.CURVE_AXIS_W.Evaluate(fTime);
				return vector;
			}

			// Token: 0x0600219F RID: 8607 RVA: 0x000FD00C File Offset: 0x000FB20C
			public void Evaluate(float fTime, out Vector4 vRet)
			{
				vRet.x = this.CURVE_AXIS_X.Evaluate(fTime);
				vRet.y = this.CURVE_AXIS_Y.Evaluate(fTime);
				vRet.z = this.CURVE_AXIS_Z.Evaluate(fTime);
				vRet.w = this.CURVE_AXIS_W.Evaluate(fTime);
			}

			// Token: 0x060021A0 RID: 8608 RVA: 0x000FD064 File Offset: 0x000FB264
			public void Evaluate(float fTime, out Color cRet)
			{
				cRet.r = this.CURVE_AXIS_X.Evaluate(fTime);
				cRet.g = this.CURVE_AXIS_Y.Evaluate(fTime);
				cRet.b = this.CURVE_AXIS_Z.Evaluate(fTime);
				cRet.a = this.CURVE_AXIS_W.Evaluate(fTime);
			}

			// Token: 0x060021A1 RID: 8609 RVA: 0x000FD0BC File Offset: 0x000FB2BC
			public void Evaluate(float fTime, out Color cRet, float fColorScaler)
			{
				cRet.r = this.CURVE_AXIS_X.Evaluate(fTime) * fColorScaler;
				cRet.g = this.CURVE_AXIS_Y.Evaluate(fTime) * fColorScaler;
				cRet.b = this.CURVE_AXIS_Z.Evaluate(fTime) * fColorScaler;
				cRet.a = this.CURVE_AXIS_W.Evaluate(fTime) * fColorScaler;
			}

			// Token: 0x04002E90 RID: 11920
			private static List<float> l_hTempList = new List<float>(1024);

			// Token: 0x04002E91 RID: 11921
			public AnimationCurve CURVE_AXIS_X;

			// Token: 0x04002E92 RID: 11922
			public AnimationCurve CURVE_AXIS_Y;

			// Token: 0x04002E93 RID: 11923
			public AnimationCurve CURVE_AXIS_Z;

			// Token: 0x04002E94 RID: 11924
			public AnimationCurve CURVE_AXIS_W;

			// Token: 0x04002E95 RID: 11925
			private static Keyframe[] l_hEmptyKeyFrames = new Keyframe[0];
		}

		// Token: 0x020004F1 RID: 1265
		public static class CharHelpers
		{
			// Token: 0x060021A3 RID: 8611 RVA: 0x000FD138 File Offset: 0x000FB338
			public static void GetTransformedCharVertices(SGFW.GameUtils.CharHelpers.SGTextVertex[] hVertices, SGGlyph hGlyph, ref Rect rect, ref Matrix4x4 mMat)
			{
				float xMin = rect.xMin;
				float xMax = rect.xMax;
				float yMin = rect.yMin;
				float yMax = rect.yMax;
				SGFW.GameUtils.CharHelpers.SGTextVertex sgtextVertex;
				sgtextVertex.vPosition.z = 0f;
				sgtextVertex.vPosition.x = mMat.m00 * xMin + mMat.m01 * yMax + mMat.m03;
				sgtextVertex.vPosition.y = mMat.m10 * xMin + mMat.m11 * yMax + mMat.m13;
				sgtextVertex.vUV = hGlyph.m_vUVTopLeft;
				hVertices[0] = sgtextVertex;
				sgtextVertex.vPosition.x = mMat.m00 * xMax + mMat.m01 * yMax + mMat.m03;
				sgtextVertex.vPosition.y = mMat.m10 * xMax + mMat.m11 * yMax + mMat.m13;
				sgtextVertex.vUV = hGlyph.m_vUVTopRight;
				hVertices[1] = sgtextVertex;
				sgtextVertex.vPosition.x = mMat.m00 * xMax + mMat.m01 * yMin + mMat.m03;
				sgtextVertex.vPosition.y = mMat.m10 * xMax + mMat.m11 * yMin + mMat.m13;
				sgtextVertex.vUV = hGlyph.m_vUVBottomRight;
				hVertices[2] = sgtextVertex;
				sgtextVertex.vPosition.x = mMat.m00 * xMin + mMat.m01 * yMin + mMat.m03;
				sgtextVertex.vPosition.y = mMat.m10 * xMin + mMat.m11 * yMin + mMat.m13;
				sgtextVertex.vUV = hGlyph.m_vUVBottomLeft;
				hVertices[3] = sgtextVertex;
			}

			// Token: 0x060021A4 RID: 8612 RVA: 0x000FD2EC File Offset: 0x000FB4EC
			public static void GetTransformedCharVerticesStatic(SGFW.GameUtils.CharHelpers.SGTextVertex[] hVertices, SGGlyph hGlyph, ref Rect rect, ref Matrix4x4 mMat)
			{
				float xMin = rect.xMin;
				float xMax = rect.xMax;
				float yMin = rect.yMin;
				float yMax = rect.yMax;
				float m = mMat.m03;
				float m2 = mMat.m13;
				SGFW.GameUtils.CharHelpers.SGTextVertex sgtextVertex;
				sgtextVertex.vPosition.z = 0f;
				sgtextVertex.vPosition.x = xMin + m;
				sgtextVertex.vPosition.y = yMax + m2;
				sgtextVertex.vUV = hGlyph.m_vUVTopLeft;
				hVertices[0] = sgtextVertex;
				sgtextVertex.vPosition.x = xMax + m;
				sgtextVertex.vUV = hGlyph.m_vUVTopRight;
				hVertices[1] = sgtextVertex;
				sgtextVertex.vPosition.y = yMin + m2;
				sgtextVertex.vUV = hGlyph.m_vUVBottomRight;
				hVertices[2] = sgtextVertex;
				sgtextVertex.vPosition.x = xMin + m;
				sgtextVertex.vUV = hGlyph.m_vUVBottomLeft;
				hVertices[3] = sgtextVertex;
			}

			// Token: 0x060021A5 RID: 8613 RVA: 0x000FD3E0 File Offset: 0x000FB5E0
			public static void GetTransformedCharVertices(ref NativeArray<SGFW.GameUtils.CharHelpers.SGTextVertex> hTextVertices, int nStartIndex, SGGlyph hGlyph, ref Rect rect, ref Matrix4x4 mMat)
			{
				float xMin = rect.xMin;
				float xMax = rect.xMax;
				float yMin = rect.yMin;
				float yMax = rect.yMax;
				SGFW.GameUtils.CharHelpers.SGTextVertex sgtextVertex;
				sgtextVertex.vPosition.z = 0f;
				sgtextVertex.vPosition.x = mMat.m00 * xMin + mMat.m01 * yMax + mMat.m03;
				sgtextVertex.vPosition.y = mMat.m10 * xMin + mMat.m11 * yMax + mMat.m13;
				sgtextVertex.vUV = hGlyph.m_vUVTopLeft;
				hTextVertices[nStartIndex] = sgtextVertex;
				sgtextVertex.vPosition.x = mMat.m00 * xMax + mMat.m01 * yMax + mMat.m03;
				sgtextVertex.vPosition.y = mMat.m10 * xMax + mMat.m11 * yMax + mMat.m13;
				sgtextVertex.vUV = hGlyph.m_vUVTopRight;
				hTextVertices[nStartIndex + 1] = sgtextVertex;
				sgtextVertex.vPosition.x = mMat.m00 * xMax + mMat.m01 * yMin + mMat.m03;
				sgtextVertex.vPosition.y = mMat.m10 * xMax + mMat.m11 * yMin + mMat.m13;
				sgtextVertex.vUV = hGlyph.m_vUVBottomRight;
				hTextVertices[nStartIndex + 2] = sgtextVertex;
				sgtextVertex.vPosition.x = mMat.m00 * xMin + mMat.m01 * yMin + mMat.m03;
				sgtextVertex.vPosition.y = mMat.m10 * xMin + mMat.m11 * yMin + mMat.m13;
				sgtextVertex.vUV = hGlyph.m_vUVBottomLeft;
				hTextVertices[nStartIndex + 3] = sgtextVertex;
			}

			// Token: 0x060021A6 RID: 8614 RVA: 0x000FD5B0 File Offset: 0x000FB7B0
			public static void GetTransformedCharVerticesStatic(ref NativeArray<SGFW.GameUtils.CharHelpers.SGTextVertex> hTextVertices, int nStartIndex, SGGlyph hGlyph, ref Rect rect, ref Matrix4x4 mMat)
			{
				float xMin = rect.xMin;
				float xMax = rect.xMax;
				float yMin = rect.yMin;
				float yMax = rect.yMax;
				float m = mMat.m03;
				float m2 = mMat.m13;
				SGFW.GameUtils.CharHelpers.SGTextVertex sgtextVertex;
				sgtextVertex.vPosition.z = 0f;
				sgtextVertex.vPosition.x = xMin + m;
				sgtextVertex.vPosition.y = yMax + m2;
				sgtextVertex.vUV = hGlyph.m_vUVTopLeft;
				hTextVertices[nStartIndex] = sgtextVertex;
				sgtextVertex.vPosition.x = xMax + m;
				sgtextVertex.vUV = hGlyph.m_vUVTopRight;
				hTextVertices[nStartIndex + 1] = sgtextVertex;
				sgtextVertex.vPosition.y = yMin + m2;
				sgtextVertex.vUV = hGlyph.m_vUVBottomRight;
				hTextVertices[nStartIndex + 2] = sgtextVertex;
				sgtextVertex.vPosition.x = xMin + m;
				sgtextVertex.vUV = hGlyph.m_vUVBottomLeft;
				hTextVertices[nStartIndex + 3] = sgtextVertex;
			}

			// Token: 0x060021A7 RID: 8615 RVA: 0x000FD6AA File Offset: 0x000FB8AA
			private static void TransformCharVertex(ref Matrix4x4 mMat, float x, float y, ref Vector3 pointInOut)
			{
				pointInOut.x = mMat.m00 * x + mMat.m01 * y + mMat.m03;
				pointInOut.y = mMat.m10 * x + mMat.m11 * y + mMat.m13;
			}

			// Token: 0x060021A8 RID: 8616 RVA: 0x000FD6E8 File Offset: 0x000FB8E8
			public static void SetCharMeshData(Mesh hMesh, SGGlyph hGlyph, ref Rect rect)
			{
				bool flag = hMesh.vertexCount == 0;
				float xMin = rect.xMin;
				float xMax = rect.xMax;
				float yMin = rect.yMin;
				float yMax = rect.yMax;
				SGFW.GameUtils.CharHelpers.m_vCharMeshTempVertices[0] = new Vector3(xMin, yMax, 0f);
				SGFW.GameUtils.CharHelpers.m_vCharMeshTempVertices[1] = new Vector3(xMax, yMax, 0f);
				SGFW.GameUtils.CharHelpers.m_vCharMeshTempVertices[2] = new Vector3(xMax, yMin, 0f);
				SGFW.GameUtils.CharHelpers.m_vCharMeshTempVertices[3] = new Vector3(xMin, yMin, 0f);
				SGFW.GameUtils.CharHelpers.m_vCharMeshTempUVs[0] = hGlyph.m_vUVTopLeft;
				SGFW.GameUtils.CharHelpers.m_vCharMeshTempUVs[1] = hGlyph.m_vUVTopRight;
				SGFW.GameUtils.CharHelpers.m_vCharMeshTempUVs[2] = hGlyph.m_vUVBottomRight;
				SGFW.GameUtils.CharHelpers.m_vCharMeshTempUVs[3] = hGlyph.m_vUVBottomLeft;
				hMesh.vertices = SGFW.GameUtils.CharHelpers.m_vCharMeshTempVertices;
				hMesh.uv = SGFW.GameUtils.CharHelpers.m_vCharMeshTempUVs;
				if (flag)
				{
					hMesh.triangles = SGFW.GameUtils.CharHelpers.m_nCharMeshTriangles;
				}
				hMesh.UploadMeshData(false);
			}

			// Token: 0x04002E96 RID: 11926
			private static readonly Vector2[] m_vCharMeshTempUVs = new Vector2[4];

			// Token: 0x04002E97 RID: 11927
			private static readonly Vector3[] m_vCharMeshTempVertices = new Vector3[]
			{
				Vector3.zero,
				Vector3.zero,
				Vector3.zero,
				Vector3.zero
			};

			// Token: 0x04002E98 RID: 11928
			private static readonly int[] m_nCharMeshTriangles = new int[] { 0, 1, 2, 0, 2, 3 };

			// Token: 0x04002E99 RID: 11929
			public static readonly VertexAttributeDescriptor[] CachedTextVertexFormat = new VertexAttributeDescriptor[]
			{
				new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3, 0),
				new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2, 0)
			};

			// Token: 0x0200053E RID: 1342
			public struct SGTextVertex
			{
				// Token: 0x04003043 RID: 12355
				public Vector3 vPosition;

				// Token: 0x04003044 RID: 12356
				public Vector2 vUV;
			}
		}

		// Token: 0x020004F2 RID: 1266
		public static class GameObjectHelpers
		{
			// Token: 0x060021AA RID: 8618 RVA: 0x000FD878 File Offset: 0x000FBA78
			public static int GetNumParents(Transform hTransform)
			{
				int num = 0;
				Transform transform = hTransform.parent;
				while (transform != null)
				{
					num++;
					transform = transform.parent;
				}
				return num;
			}

			// Token: 0x060021AB RID: 8619 RVA: 0x000FD8A8 File Offset: 0x000FBAA8
			public static GameObject FindChildInGameObject(GameObject hInst, string sChildName, bool bIncludeInactive = false)
			{
				hInst.GetComponentsInChildren<Transform>(bIncludeInactive, SGFW.GameUtils.GameObjectHelpers.l_hGetChildTransformsCache);
				GameObject gameObject = null;
				foreach (Transform transform in SGFW.GameUtils.GameObjectHelpers.l_hGetChildTransformsCache)
				{
					if (transform.name == sChildName)
					{
						gameObject = transform.gameObject;
						break;
					}
				}
				SGFW.GameUtils.GameObjectHelpers.l_hGetChildTransformsCache.Clear();
				return gameObject;
			}

			// Token: 0x060021AC RID: 8620 RVA: 0x000FD924 File Offset: 0x000FBB24
			public static void FindChildrenWithTagInGameObject(GameObject hInst, string sTag, ref List<GameObject> hResult, bool bIncludeInactive = false)
			{
				hInst.GetComponentsInChildren<Transform>(bIncludeInactive, SGFW.GameUtils.GameObjectHelpers.l_hGetChildTransformsCache);
				foreach (Transform transform in SGFW.GameUtils.GameObjectHelpers.l_hGetChildTransformsCache)
				{
					if (transform.gameObject.CompareTag(sTag))
					{
						hResult.Add(transform.gameObject);
					}
				}
				SGFW.GameUtils.GameObjectHelpers.l_hGetChildTransformsCache.Clear();
			}

			// Token: 0x060021AD RID: 8621 RVA: 0x000FD9A0 File Offset: 0x000FBBA0
			public static SGGameObject CreateSGGameObject(string sName, GameObject hParent = null)
			{
				SGGameObject sggameObject = new SGGameObject();
				sggameObject.hGameObject = new GameObject(sName);
				sggameObject.hTransform = sggameObject.hGameObject.transform;
				if (hParent != null)
				{
					sggameObject.hTransform.parent = hParent.transform;
					sggameObject.hTransform.localRotation = (sggameObject.hTransitionData.qRotation = Quaternion.identity);
					sggameObject.hTransform.localScale = (sggameObject.vTransitionInitialScale = (sggameObject.hTransitionData.vScale = Vector3.one));
					sggameObject.hTransform.localPosition = (sggameObject.vTransitionInitialPos = (sggameObject.hTransitionData.vPosition = Vector3.zero));
				}
				return sggameObject;
			}

			// Token: 0x060021AE RID: 8622 RVA: 0x000FDA57 File Offset: 0x000FBC57
			public static SGGameObject CreateSGGameObjectViaFind(string sName)
			{
				return SGFW.GameUtils.GameObjectHelpers.CreateSGGameObjectViaFind(sName, null, false);
			}

			// Token: 0x060021AF RID: 8623 RVA: 0x000FDA61 File Offset: 0x000FBC61
			public static SGGameObject CreateSGGameObjectViaInstance(GameObject hInst)
			{
				return SGFW.GameUtils.GameObjectHelpers.CreateSGGameObjectViaFind(string.Empty, hInst, false);
			}

			// Token: 0x060021B0 RID: 8624 RVA: 0x000FDA70 File Offset: 0x000FBC70
			public static SGGameObject CreateSGGameObjectViaFindChildInGameObject(GameObject hInst, string sChildName, bool bIncludeInactive = false, bool bForceNoWarning = false)
			{
				GameObject gameObject = SGFW.GameUtils.GameObjectHelpers.FindChildInGameObject(hInst, sChildName, bIncludeInactive);
				return SGFW.GameUtils.GameObjectHelpers.CreateSGGameObjectViaFind(string.Empty, gameObject, bForceNoWarning);
			}

			// Token: 0x060021B1 RID: 8625 RVA: 0x000FDA94 File Offset: 0x000FBC94
			public static SGGameObject CreateSGGameObjectViaFind(string sName, GameObject hInst, bool bForceNoWarning = false)
			{
				SGGameObject sggameObject = new SGGameObject();
				if (hInst != null)
				{
					sggameObject.hGameObject = hInst;
				}
				else
				{
					sggameObject.hGameObject = GameObject.Find(sName);
				}
				if (sggameObject.hGameObject == null)
				{
					if (!bForceNoWarning)
					{
						Debug.LogError("CreateSGGameObjectViaFind() - Not found: " + sName);
					}
					return null;
				}
				sggameObject.hRenderer = sggameObject.hGameObject.GetComponent<Renderer>();
				sggameObject.hTransform = sggameObject.hGameObject.transform;
				sggameObject.hMesh = SGFW.GameUtils.GameObjectHelpers.GetMeshHandle(sggameObject.hGameObject);
				sggameObject.vTransitionInitialScale = sggameObject.hTransform.localScale;
				sggameObject.vTransitionInitialPos = sggameObject.hTransform.localPosition;
				sggameObject.hTransitionData.vScale = sggameObject.hTransform.localScale;
				sggameObject.hTransitionData.vPosition = sggameObject.hTransform.localPosition;
				sggameObject.hTransitionData.qRotation = sggameObject.hTransform.localRotation;
				return sggameObject;
			}

			// Token: 0x060021B2 RID: 8626 RVA: 0x000FDB74 File Offset: 0x000FBD74
			public static SGGameObject CreateSGGameObjectViaResource(string sResourceName)
			{
				return SGFW.GameUtils.GameObjectHelpers.CreateSGGameObjectViaResource(sResourceName, Vector3.zero, Vector3.one, Vector3.zero, null);
			}

			// Token: 0x060021B3 RID: 8627 RVA: 0x000FDB8C File Offset: 0x000FBD8C
			public static SGGameObject CreateSGGameObjectViaResource(string sResourceName, GameObject hParent)
			{
				return SGFW.GameUtils.GameObjectHelpers.CreateSGGameObjectViaResource(sResourceName, Vector3.zero, Vector3.one, Vector3.zero, hParent);
			}

			// Token: 0x060021B4 RID: 8628 RVA: 0x000FDBA4 File Offset: 0x000FBDA4
			public static SGGameObject CreateSGGameObjectViaResource(string sResourceName, Vector3 vPos, Vector3 vScale, Vector3 vRotation)
			{
				return SGFW.GameUtils.GameObjectHelpers.CreateSGGameObjectViaResource(sResourceName, vPos, vScale, vRotation, null);
			}

			// Token: 0x060021B5 RID: 8629 RVA: 0x000FDBB0 File Offset: 0x000FBDB0
			public static SGGameObject CreateSGGameObjectViaResource(string sResourceName, Vector3 vPos, Vector3 vScale, Vector3 vRotation, GameObject hParent)
			{
				return SGFW.GameUtils.GameObjectHelpers.CreateSGGameObjectViaResource(SGFW.GameUtils.GameObjectHelpers.GetGameObjectTemplateFromResource(sResourceName), vPos, vScale, vRotation, hParent);
			}

			// Token: 0x060021B6 RID: 8630 RVA: 0x000FDBC2 File Offset: 0x000FBDC2
			public static SGGameObject CreateSGGameObjectViaResource(GameObject hTemplate)
			{
				return SGFW.GameUtils.GameObjectHelpers.CreateSGGameObjectViaResource(hTemplate, Vector3.zero, Vector3.one, Vector3.zero, null);
			}

			// Token: 0x060021B7 RID: 8631 RVA: 0x000FDBDA File Offset: 0x000FBDDA
			public static SGGameObject CreateSGGameObjectViaResource(GameObject hTemplate, Vector3 vPos, Vector3 vScale, Vector3 vRotation)
			{
				return SGFW.GameUtils.GameObjectHelpers.CreateSGGameObjectViaResource(hTemplate, vPos, vScale, vRotation, null);
			}

			// Token: 0x060021B8 RID: 8632 RVA: 0x000FDBE6 File Offset: 0x000FBDE6
			public static SGGameObject CreateSGGameObjectViaResource(GameObject hTemplate, Vector3 vPos, Vector3 vScale, Vector3 vRotation, GameObject hParent)
			{
				return SGFW.GameUtils.GameObjectHelpers.CreateSGGameObjectViaInstance(global::UnityEngine.Object.Instantiate<GameObject>(hTemplate, Vector3.zero, Quaternion.identity), vPos, vScale, vRotation, hParent);
			}

			// Token: 0x060021B9 RID: 8633 RVA: 0x000FDC02 File Offset: 0x000FBE02
			public static GameObject GetGameObjectTemplateFromResource(string sResourceName)
			{
				return Resources.Load<GameObject>("prefabs/" + sResourceName);
			}

			// Token: 0x060021BA RID: 8634 RVA: 0x000FDC14 File Offset: 0x000FBE14
			public static SGGameObject CreateSGGameObjectViaInstance(GameObject hInstance, Vector3 vPos, Vector3 vScale, Vector3 vRotation, GameObject hParent)
			{
				SGGameObject sggameObject = new SGGameObject();
				sggameObject.hGameObject = hInstance;
				sggameObject.hRenderer = sggameObject.hGameObject.GetComponent<Renderer>();
				sggameObject.hTransform = sggameObject.hGameObject.transform;
				if (hParent != null)
				{
					sggameObject.hTransform.parent = hParent.transform;
				}
				sggameObject.hMesh = SGFW.GameUtils.GameObjectHelpers.GetMeshHandle(sggameObject.hGameObject);
				sggameObject.hTransitionData.vScale = vScale;
				sggameObject.hTransitionData.vPosition = vPos;
				sggameObject.hTransitionData.qRotation = Quaternion.Euler(vRotation);
				sggameObject.vTransitionInitialScale = sggameObject.hTransitionData.vScale;
				sggameObject.vTransitionInitialPos = sggameObject.hTransitionData.vPosition;
				sggameObject.hTransitionData.CopyToTransform(sggameObject.hTransform);
				return sggameObject;
			}

			// Token: 0x060021BB RID: 8635 RVA: 0x000FDCDC File Offset: 0x000FBEDC
			public static Mesh GetMeshHandle(GameObject hInstance)
			{
				Mesh mesh = null;
				if (hInstance != null)
				{
					MeshFilter meshFilter = hInstance.ExtGetMeshFilter();
					if (meshFilter != null)
					{
						mesh = meshFilter.sharedMesh;
					}
				}
				return mesh;
			}

			// Token: 0x060021BC RID: 8636 RVA: 0x000FDD08 File Offset: 0x000FBF08
			public static void SetLayerRecursive(Transform hTransform, int nRenderLayer)
			{
				hTransform.gameObject.layer = nRenderLayer;
				foreach (object obj in hTransform)
				{
					SGFW.GameUtils.GameObjectHelpers.SetLayerRecursive((Transform)obj, nRenderLayer);
				}
			}

			// Token: 0x060021BD RID: 8637 RVA: 0x000FDD68 File Offset: 0x000FBF68
			public static void SetHideFlagsRecursive(Transform hTransform, HideFlags hFlag)
			{
				hTransform.gameObject.hideFlags = hFlag;
				MeshFilter component = hTransform.gameObject.GetComponent<MeshFilter>();
				if (component != null && component.sharedMesh != null)
				{
					component.sharedMesh.hideFlags = hFlag;
				}
				foreach (object obj in hTransform)
				{
					SGFW.GameUtils.GameObjectHelpers.SetHideFlagsRecursive((Transform)obj, hFlag);
				}
			}

			// Token: 0x060021BE RID: 8638 RVA: 0x000FDDF8 File Offset: 0x000FBFF8
			public static ComponentType GetComponentInParent<ComponentType>(Transform hTransform) where ComponentType : MonoBehaviour
			{
				ComponentType componentType = default(ComponentType);
				hTransform = hTransform.parent;
				if (hTransform != null)
				{
					componentType = hTransform.GetComponentInParent<ComponentType>(true);
				}
				return componentType;
			}

			// Token: 0x060021BF RID: 8639 RVA: 0x000FDE27 File Offset: 0x000FC027
			public static ComponentType GetComponentInParent_IncludeSelf<ComponentType>(Transform hTransform) where ComponentType : MonoBehaviour
			{
				return hTransform.GetComponentInParent<ComponentType>(true);
			}

			// Token: 0x060021C0 RID: 8640 RVA: 0x000FDE30 File Offset: 0x000FC030
			public static List<GameObject> FindGameObjectsWithTag(Scene hScene, string sTag)
			{
				List<GameObject> list = new List<GameObject>();
				GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
				for (int i = 0; i < rootGameObjects.Length; i++)
				{
					foreach (Transform transform in rootGameObjects[i].GetComponentsInChildren<Transform>(true))
					{
						if (transform.CompareTag(sTag))
						{
							list.Add(transform.gameObject);
						}
					}
				}
				return list;
			}

			// Token: 0x04002E9A RID: 11930
			private static List<Transform> l_hGetChildTransformsCache = new List<Transform>(64);
		}
	}
}
