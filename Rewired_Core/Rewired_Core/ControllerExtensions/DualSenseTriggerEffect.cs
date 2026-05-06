using System;
using Rewired.Utils;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003B7 RID: 951
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false)]
	internal static class DualSenseTriggerEffect
	{
		// Token: 0x06002587 RID: 9607 RVA: 0x00029D70 File Offset: 0x00027F70
		internal static bool IsInRange(byte value, byte min, byte max)
		{
			return value >= min && value <= max;
		}

		// Token: 0x06002588 RID: 9608 RVA: 0x00029D7F File Offset: 0x00027F7F
		internal static byte Clamp(byte value, byte min, byte max)
		{
			if (value < min)
			{
				DualSenseTriggerEffect.LogValueClamped(value, min);
				return min;
			}
			if (value > max)
			{
				DualSenseTriggerEffect.LogValueClamped(value, max);
				return max;
			}
			return value;
		}

		// Token: 0x06002589 RID: 9609 RVA: 0x00029D9C File Offset: 0x00027F9C
		internal static float NormalizeStrength(byte value)
		{
			return MathTools.Clamp01((float)value / 8f);
		}

		// Token: 0x0600258A RID: 9610 RVA: 0x00029DAB File Offset: 0x00027FAB
		internal static float NormalizePosition(byte value)
		{
			return MathTools.Clamp01((float)value / 9f);
		}

		// Token: 0x0600258B RID: 9611 RVA: 0x00029D9C File Offset: 0x00027F9C
		internal static float NormalizeAmplitude(byte value)
		{
			return MathTools.Clamp01((float)value / 8f);
		}

		// Token: 0x0600258C RID: 9612 RVA: 0x00029DBA File Offset: 0x00027FBA
		internal static float NormalizeFrequency(byte value)
		{
			return MathTools.Clamp01((float)value / 255f);
		}

		// Token: 0x0600258D RID: 9613 RVA: 0x00029DC9 File Offset: 0x00027FC9
		internal static void ThrowArgumentOutOfRange(string name, byte min, byte max)
		{
			throw new ArgumentOutOfRangeException(string.Concat(new string[]
			{
				name,
				" is outside the allowed range of ",
				min.ToString(),
				" - ",
				max.ToString()
			}));
		}

		// Token: 0x0600258E RID: 9614 RVA: 0x00029E03 File Offset: 0x00028003
		internal static void LogValueClamped(byte origValue, byte clampedValue)
		{
			Logger.LogWarning("Trigger effect parameter value " + origValue.ToString() + " was outside the allowed range and was clamped to " + clampedValue.ToString(), true);
		}

		// Token: 0x0400175E RID: 5982
		public const byte strengthMin = 0;

		// Token: 0x0400175F RID: 5983
		public const byte strengthMax = 8;

		// Token: 0x04001760 RID: 5984
		public const byte amplitudeMin = 0;

		// Token: 0x04001761 RID: 5985
		public const byte amplitudeMax = 8;

		// Token: 0x04001762 RID: 5986
		public const byte frequencyMin = 0;

		// Token: 0x04001763 RID: 5987
		public const byte frequencyMax = 255;

		// Token: 0x04001764 RID: 5988
		public const byte positionCount = 10;

		// Token: 0x04001765 RID: 5989
		public const byte positionMin = 0;

		// Token: 0x04001766 RID: 5990
		public const byte positionMax = 9;
	}
}
