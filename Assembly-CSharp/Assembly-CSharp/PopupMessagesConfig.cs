using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000183 RID: 387
[CreateAssetMenu(fileName = "New Popup Messages Config", menuName = "Perspective Asset/Config/Popup Messages Config", order = -500)]
public class PopupMessagesConfig : ScriptableObject
{
	// Token: 0x06001334 RID: 4916 RVA: 0x000A2892 File Offset: 0x000A0A92
	public PopupMessagesConfig.MessageTypeConfig GetConfig(PopupMessagesConfig.MessageType nMessageType)
	{
		if (nMessageType == PopupMessagesConfig.MessageType.Notebook)
		{
			return this.noteConfig;
		}
		if (nMessageType != PopupMessagesConfig.MessageType.Memory)
		{
			return PopupMessagesConfig.l_hEmpty;
		}
		return this.memoryConfig;
	}

	// Token: 0x040017B6 RID: 6070
	public string debugPopup = "He is staying in room 1963.";

	// Token: 0x040017B7 RID: 6071
	public bool memoriesCancelOldPopups;

	// Token: 0x040017B8 RID: 6072
	public PopupMessagesConfig.MessageTypeConfig noteConfig = new PopupMessagesConfig.MessageTypeConfig();

	// Token: 0x040017B9 RID: 6073
	public PopupMessagesConfig.MessageTypeConfig memoryConfig = new PopupMessagesConfig.MessageTypeConfig();

	// Token: 0x040017BA RID: 6074
	private static PopupMessagesConfig.MessageTypeConfig l_hEmpty = new PopupMessagesConfig.MessageTypeConfig();

	// Token: 0x02000431 RID: 1073
	[Serializable]
	public class MessageTypeConfig
	{
		// Token: 0x06001F9E RID: 8094 RVA: 0x000F5494 File Offset: 0x000F3694
		public void GetAnimationOffsets(float fTime, out float fOffsetX, out float fOffsetY)
		{
			if (this.animationTime <= 0f)
			{
				fOffsetX = (fOffsetY = 0f);
				return;
			}
			float num = Mathf.Clamp01(fTime / this.animationTime);
			fOffsetX = this.translateX.Evaluate(num) * this.translateXMultiplier;
			fOffsetY = this.translateY.Evaluate(num) * this.translateYMultiplier;
		}

		// Token: 0x06001F9F RID: 8095 RVA: 0x000F54F3 File Offset: 0x000F36F3
		public float GetFadeInTime()
		{
			if (this.messageDisplayType == PopupMessagesConfig.MessageTypeConfig.MessageDisplayType.PrintCharacters)
			{
				return 0f;
			}
			return this.fadeInOutTime;
		}

		// Token: 0x06001FA0 RID: 8096 RVA: 0x000F550C File Offset: 0x000F370C
		public float GetTotalDisplayTime(bool bStrike, float fPrintTime)
		{
			float num = (bStrike ? this.fixedStrikeTime : this.fixedPrintTime);
			if (num > 0f)
			{
				fPrintTime = num;
			}
			return this.displayTime + fPrintTime + (this.GetFadeInTime() + this.fadeInOutTime);
		}

		// Token: 0x06001FA1 RID: 8097 RVA: 0x000F554C File Offset: 0x000F374C
		public float GetAlpha(bool bStrike, float fTime, float fPrintTime)
		{
			float num = (bStrike ? this.fixedStrikeTime : this.fixedPrintTime);
			if (num > 0f)
			{
				fPrintTime = num;
			}
			if (fTime >= this.GetTotalDisplayTime(bStrike, fPrintTime))
			{
				return 0f;
			}
			if (this.fadeInOutTime > 0f)
			{
				float fadeInTime = this.GetFadeInTime();
				float num2 = fPrintTime + this.displayTime + fadeInTime;
				if (fTime < fadeInTime)
				{
					return this.fadeInOutAlpha.Evaluate(Mathf.Clamp01(fTime / fadeInTime));
				}
				if (fTime > num2)
				{
					return this.fadeInOutAlpha.Evaluate(1f - Mathf.Clamp01((fTime - num2) / this.fadeInOutTime));
				}
			}
			return 1f;
		}

		// Token: 0x04002A8C RID: 10892
		public SGScriptAudio onShowSound = new SGScriptAudio();

		// Token: 0x04002A8D RID: 10893
		public SGScriptAudio onStrikeSound = new SGScriptAudio();

		// Token: 0x04002A8E RID: 10894
		[Header("UI Element Settings")]
		public UIElement.View parentView = UIElement.View.GameView;

		// Token: 0x04002A8F RID: 10895
		public UIElement.RenderQueue renderQueue;

		// Token: 0x04002A90 RID: 10896
		public UIElement.VAlign verticalAlignment = UIElement.VAlign.Bottom;

		// Token: 0x04002A91 RID: 10897
		[FormerlySerializedAs("offsetX")]
		public float textPadding;

		// Token: 0x04002A92 RID: 10898
		public float offsetY;

		// Token: 0x04002A93 RID: 10899
		public TextPreset textPreset;

		// Token: 0x04002A94 RID: 10900
		[Header("Background")]
		public float backgroundOffsetY;

		// Token: 0x04002A95 RID: 10901
		public float backgroundWidth = 708.6f;

		// Token: 0x04002A96 RID: 10902
		public float backgroundHeight = 64f;

		// Token: 0x04002A97 RID: 10903
		public float backgroundAlpha = 0.35f;

		// Token: 0x04002A98 RID: 10904
		public float backgroundFadeDistance = 150f;

		// Token: 0x04002A99 RID: 10905
		public float backgroundFadeInTime = 0.5f;

		// Token: 0x04002A9A RID: 10906
		[Header("Display Settings")]
		public float showDelay;

		// Token: 0x04002A9B RID: 10907
		public PopupMessagesConfig.MessageTypeConfig.MessageDisplayType messageDisplayType;

		// Token: 0x04002A9C RID: 10908
		public float displayTime = 1f;

		// Token: 0x04002A9D RID: 10909
		public float fadeInOutTime = 0.1f;

		// Token: 0x04002A9E RID: 10910
		public float fixedPrintTime = -1f;

		// Token: 0x04002A9F RID: 10911
		public float perCharacterPrintTime = 0.1f;

		// Token: 0x04002AA0 RID: 10912
		public bool printCharactersWithSweep;

		// Token: 0x04002AA1 RID: 10913
		public float printFadeWidth = 50f;

		// Token: 0x04002AA2 RID: 10914
		public AnimationCurve fadeInOutAlpha = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		// Token: 0x04002AA3 RID: 10915
		[Header("Strike settings")]
		public float fixedStrikeTime = 0.07f;

		// Token: 0x04002AA4 RID: 10916
		public float perCharacterStrikeTime = 0.07f;

		// Token: 0x04002AA5 RID: 10917
		public float strikeStartDelay = 0.5f;

		// Token: 0x04002AA6 RID: 10918
		[Header("Animation Settings")]
		public float animationTime = 1f;

		// Token: 0x04002AA7 RID: 10919
		public AnimationCurve translateX = AnimationCurve.Linear(0f, 0f, 1f, 0f);

		// Token: 0x04002AA8 RID: 10920
		public float translateXMultiplier = 1f;

		// Token: 0x04002AA9 RID: 10921
		public AnimationCurve translateY = AnimationCurve.Linear(0f, 0f, 1f, 0f);

		// Token: 0x04002AAA RID: 10922
		public float translateYMultiplier = 1f;

		// Token: 0x02000530 RID: 1328
		public enum MessageDisplayType
		{
			// Token: 0x04002FF5 RID: 12277
			FixedTime,
			// Token: 0x04002FF6 RID: 12278
			PrintCharacters
		}
	}

	// Token: 0x02000432 RID: 1074
	public enum MessageType
	{
		// Token: 0x04002AAC RID: 10924
		None,
		// Token: 0x04002AAD RID: 10925
		Notebook,
		// Token: 0x04002AAE RID: 10926
		Memory
	}
}
