using System;
using UnityEngine;

// Token: 0x020000EE RID: 238
public static class CutsceneHelpers
{
	// Token: 0x02000313 RID: 787
	public static class TranslateEventHelpers
	{
		// Token: 0x06001D67 RID: 7527 RVA: 0x000EB7F0 File Offset: 0x000E99F0
		public static float GetDeltaFromEaseValues(CutsceneEvent hEvent, float fEventTime)
		{
			if (hEvent.lengthInFrames <= 0)
			{
				return Vector3.Distance(hEvent.vectorParam2, hEvent.m_vRuntimeVectorParam);
			}
			float floatParam = hEvent.floatParam;
			float num = Cutscene.FrameToTime((int)hEvent.easeIn);
			float num2 = Mathf.Clamp(fEventTime, num, Cutscene.FrameToTime(hEvent.lengthInFrames - (int)hEvent.easeOut)) - num;
			return CutsceneHelpers.TranslateEventHelpers.GetEaseInDistance(floatParam, hEvent, fEventTime) + floatParam * num2 + CutsceneHelpers.TranslateEventHelpers.GetEaseOutDistance(floatParam, hEvent, fEventTime);
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x000EB85C File Offset: 0x000E9A5C
		private static float GetEaseInDistance(float fVelocity, CutsceneEvent hEvent, float fEventTime)
		{
			if (hEvent.easeIn <= 0)
			{
				return 0f;
			}
			float num = Cutscene.FrameToTime((int)hEvent.easeIn);
			float num2 = ((hEvent.easeIn > 0) ? CutsceneHelpers.TranslateEventHelpers.CalculateEaseAcceleration(num, fVelocity) : 0f);
			return CutsceneHelpers.TranslateEventHelpers.GetEaseDistanceAtTime(Mathf.Min(fEventTime, num), num2);
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x000EB8AC File Offset: 0x000E9AAC
		private static float GetEaseOutDistance(float fVelocity, CutsceneEvent hEvent, float fEventTime)
		{
			if (hEvent.easeOut <= 0)
			{
				return 0f;
			}
			float num = Cutscene.FrameToTime(hEvent.lengthInFrames - (int)hEvent.easeOut);
			if (fEventTime >= num)
			{
				float num2 = Cutscene.FrameToTime((int)hEvent.easeOut);
				float num3 = ((hEvent.easeOut > 0) ? CutsceneHelpers.TranslateEventHelpers.CalculateEaseAcceleration(num2, fVelocity) : 0f);
				return CutsceneHelpers.TranslateEventHelpers.GetEaseDistanceAtTime(num2, num3) - CutsceneHelpers.TranslateEventHelpers.GetEaseDistanceAtTime(num2 - (fEventTime - num), num3);
			}
			return 0f;
		}

		// Token: 0x06001D6A RID: 7530 RVA: 0x000EB91C File Offset: 0x000E9B1C
		public static float GetEaseDistanceAtTimeFromVelocity(float fTime, float fVelocityAtTime)
		{
			if (fTime <= 0f)
			{
				return 0f;
			}
			float num = CutsceneHelpers.TranslateEventHelpers.CalculateEaseAcceleration(fTime, fVelocityAtTime);
			return CutsceneHelpers.TranslateEventHelpers.GetEaseDistanceAtTime(fTime, num);
		}

		// Token: 0x06001D6B RID: 7531 RVA: 0x000EB946 File Offset: 0x000E9B46
		public static float GetEaseDistanceAtTime(float fTime, float fAcceleration)
		{
			return 0.5f * fAcceleration * (fTime * fTime);
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x000EB953 File Offset: 0x000E9B53
		public static float CalculateEaseAcceleration(float fTime, float fVelocityAtTime)
		{
			return fVelocityAtTime / fTime;
		}
	}
}
