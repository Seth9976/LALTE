using System;
using UnityEngine;

namespace Rewired.Utils
{
	// Token: 0x0200045D RID: 1117
	public class MathTools
	{
		// Token: 0x06002C47 RID: 11335 RVA: 0x000300D9 File Offset: 0x0002E2D9
		public static sbyte Abs(sbyte value)
		{
			if (value >= 0)
			{
				return value;
			}
			if (value == -128)
			{
				throw new OverflowException("Cannot compute absolute value of sbyte.MinValue");
			}
			return -value;
		}

		// Token: 0x06002C48 RID: 11336 RVA: 0x000300F4 File Offset: 0x0002E2F4
		public static short Abs(short value)
		{
			if (value >= 0)
			{
				return value;
			}
			if (value == -32768)
			{
				throw new OverflowException("Cannot compute absolute value of short.MinValue");
			}
			return -value;
		}

		// Token: 0x06002C49 RID: 11337 RVA: 0x00030112 File Offset: 0x0002E312
		public static int Abs(int value)
		{
			if (value >= 0)
			{
				return value;
			}
			if (value == -2147483648)
			{
				throw new OverflowException("Cannot compute absolute value of int.MinValue");
			}
			return -value;
		}

		// Token: 0x06002C4A RID: 11338 RVA: 0x0003012F File Offset: 0x0002E32F
		public static long Abs(long value)
		{
			if (value >= 0L)
			{
				return value;
			}
			if (value == -9223372036854775808L)
			{
				throw new OverflowException("Cannot compute absolute value of long.MinValue");
			}
			return -value;
		}

		// Token: 0x06002C4B RID: 11339 RVA: 0x00030151 File Offset: 0x0002E351
		public static float Abs(float value)
		{
			if (value >= 0f)
			{
				return value;
			}
			if (value == float.NaN)
			{
				throw new OverflowException("Cannot compute absolute value of float.NaN");
			}
			return -value;
		}

		// Token: 0x06002C4C RID: 11340 RVA: 0x00030173 File Offset: 0x0002E373
		public static double Abs(double value)
		{
			if (value >= 0.0)
			{
				return value;
			}
			if (value == double.NaN)
			{
				throw new OverflowException("Cannot compute absolute value of double.NaN");
			}
			return -value;
		}

		// Token: 0x06002C4D RID: 11341 RVA: 0x000ABD50 File Offset: 0x000A9F50
		public static bool Approximately(float a, float b)
		{
			if (a == b)
			{
				return true;
			}
			float num = b - a;
			if (num < 0f)
			{
				num = -num;
			}
			if (a < 0f)
			{
				a = -a;
			}
			if (b < 0f)
			{
				b = -b;
			}
			float num2 = ((a > b) ? a : b) * 1E-06f;
			return num < ((num2 > 1.1E-44f) ? num2 : 1.1E-44f);
		}

		// Token: 0x06002C4E RID: 11342 RVA: 0x000ABDAC File Offset: 0x000A9FAC
		public static bool ApproximatelyZero(float a)
		{
			if (a == 0f)
			{
				return true;
			}
			float num = ((a < 0f) ? (-a) : a);
			float num2 = num * 1E-06f;
			return num < ((num2 > 1.1E-44f) ? num2 : 1.1E-44f);
		}

		// Token: 0x06002C4F RID: 11343 RVA: 0x0003019D File Offset: 0x0002E39D
		public static bool IsZero(float value)
		{
			if (value < 0f)
			{
				value = -value;
			}
			return value < 1E-10f;
		}

		// Token: 0x06002C50 RID: 11344 RVA: 0x000301B3 File Offset: 0x0002E3B3
		public static bool IsZero(float value, float threshold)
		{
			if (threshold < 0f)
			{
				threshold = -threshold;
			}
			if (value < 0f)
			{
				value = -value;
			}
			return value < threshold;
		}

		// Token: 0x06002C51 RID: 11345 RVA: 0x000301D1 File Offset: 0x0002E3D1
		public static bool IsZero(double value)
		{
			if (value < 0.0)
			{
				value = -value;
			}
			return value < 1E-10;
		}

		// Token: 0x06002C52 RID: 11346 RVA: 0x000301EF File Offset: 0x0002E3EF
		public static bool IsZero(double value, double threshold)
		{
			if (threshold < 0.0)
			{
				threshold = -threshold;
			}
			if (value < 0.0)
			{
				value = -value;
			}
			return value < threshold;
		}

		// Token: 0x06002C53 RID: 11347 RVA: 0x00030215 File Offset: 0x0002E415
		public static bool IsExactlyEqual(float a, float b)
		{
			return a >= b - float.Epsilon && a <= b + float.Epsilon;
		}

		// Token: 0x06002C54 RID: 11348 RVA: 0x0003022E File Offset: 0x0002E42E
		public static bool IsExactlyEqual(double a, double b)
		{
			return a >= b - double.Epsilon && a <= b + double.Epsilon;
		}

		// Token: 0x06002C55 RID: 11349 RVA: 0x000ABDEC File Offset: 0x000A9FEC
		public static bool IsNear(float value, float targetValue)
		{
			float num = value - targetValue;
			if (num >= 0f)
			{
				return num <= 0.0001f;
			}
			return -num <= 0.0001f;
		}

		// Token: 0x06002C56 RID: 11350 RVA: 0x000ABE20 File Offset: 0x000AA020
		public static bool IsNear(float value, float targetValue, float threshold)
		{
			if (threshold < 0f)
			{
				threshold = -threshold;
			}
			float num = value - targetValue;
			if (num >= 0f)
			{
				return num <= threshold;
			}
			return -num <= threshold;
		}

		// Token: 0x06002C57 RID: 11351 RVA: 0x0003024F File Offset: 0x0002E44F
		public static bool IsNearZero(float value)
		{
			if (value >= 0f)
			{
				return value <= 0.0001f;
			}
			return -value <= 0.0001f;
		}

		// Token: 0x06002C58 RID: 11352 RVA: 0x00030271 File Offset: 0x0002E471
		public static bool IsNearZero(float value, float threshold)
		{
			if (threshold < 0f)
			{
				threshold = -threshold;
			}
			if (value >= 0f)
			{
				return value <= threshold;
			}
			return -value <= threshold;
		}

		// Token: 0x06002C59 RID: 11353 RVA: 0x000ABE58 File Offset: 0x000AA058
		public static bool IsNearOrWholeNumber(float value)
		{
			float num = ((value < 0f) ? (-value) : value);
			return MathTools.Ceil(num) - num <= 0.0001f;
		}

		// Token: 0x06002C5A RID: 11354 RVA: 0x000ABE88 File Offset: 0x000AA088
		public static bool IsNearOrWholeNumber(float value, float threshold)
		{
			if (threshold < 0f)
			{
				threshold = -threshold;
			}
			float num = ((value < 0f) ? (-value) : value);
			return MathTools.Ceil(num) - num <= threshold;
		}

		// Token: 0x06002C5B RID: 11355 RVA: 0x000ABEC0 File Offset: 0x000AA0C0
		public static bool IsNearOrWholeNumber(float value, out int number)
		{
			float num = ((value < 0f) ? (value *= -1f) : value);
			int num2 = MathTools.RoundToInt(num);
			float num3 = num - (float)num2;
			if (num3 < 0f)
			{
				num3 *= -1f;
			}
			number = ((value < 0f) ? (num2 * -1) : num2);
			return num3 <= 0.0001f;
		}

		// Token: 0x06002C5C RID: 11356 RVA: 0x000ABF18 File Offset: 0x000AA118
		public static bool IsNearOrWholeNumber(float value, out int number, float threshold)
		{
			if (threshold < 0f)
			{
				threshold = -threshold;
			}
			float num = ((value < 0f) ? (value *= -1f) : value);
			int num2 = MathTools.RoundToInt(num);
			float num3 = num - (float)num2;
			if (num3 < 0f)
			{
				num3 *= -1f;
			}
			number = ((value < 0f) ? (num2 * -1) : num2);
			return num3 <= threshold;
		}

		// Token: 0x06002C5D RID: 11357 RVA: 0x00030297 File Offset: 0x0002E497
		public static float RoundOffIfNearWholeNumber(float value)
		{
			if (MathTools.IsNearOrWholeNumber(value))
			{
				return MathTools.Round(value);
			}
			return value;
		}

		// Token: 0x06002C5E RID: 11358 RVA: 0x000302A9 File Offset: 0x0002E4A9
		public static float RoundOffIfNearWholeNumber(float value, float threshold)
		{
			if (threshold < 0f)
			{
				threshold = -threshold;
			}
			if (MathTools.IsNearOrWholeNumber(value, threshold))
			{
				return MathTools.Round(value);
			}
			return value;
		}

		// Token: 0x06002C5F RID: 11359 RVA: 0x000302C8 File Offset: 0x0002E4C8
		public static bool IsEven(int value)
		{
			return value % 2 == 0;
		}

		// Token: 0x06002C60 RID: 11360 RVA: 0x000ABF78 File Offset: 0x000AA178
		public static float ValueInNewRange(float oldValue, float oldMin, float oldMax, float newMin, float newMax)
		{
			if (oldValue < oldMin)
			{
				oldValue = oldMin;
			}
			else if (oldValue > oldMax)
			{
				oldValue = oldMax;
			}
			float num = oldMax - oldMin;
			float num2;
			if (MathTools.Approximately(num, 0f))
			{
				num2 = newMin;
			}
			else
			{
				float num3 = newMax - newMin;
				num2 = (oldValue - oldMin) * num3 / num + newMin;
			}
			return num2;
		}

		// Token: 0x06002C61 RID: 11361 RVA: 0x000ABFBC File Offset: 0x000AA1BC
		public static int ValueInNewRange(int oldValue, int oldMin, int oldMax, int newMin, int newMax)
		{
			if (oldValue < oldMin)
			{
				oldValue = oldMin;
			}
			else if (oldValue > oldMax)
			{
				oldValue = oldMax;
			}
			int num = oldMax - oldMin;
			int num2;
			if (num == 0)
			{
				num2 = newMin;
			}
			else
			{
				int num3 = newMax - newMin;
				num2 = (oldValue - oldMin) * num3 / num + newMin;
			}
			return num2;
		}

		// Token: 0x06002C62 RID: 11362 RVA: 0x000302D2 File Offset: 0x0002E4D2
		public static sbyte Max(sbyte a, sbyte b)
		{
			if (a < b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C63 RID: 11363 RVA: 0x000302D2 File Offset: 0x0002E4D2
		public static byte Max(byte a, byte b)
		{
			if (a < b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C64 RID: 11364 RVA: 0x000302D2 File Offset: 0x0002E4D2
		public static short Max(short a, short b)
		{
			if (a < b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C65 RID: 11365 RVA: 0x000302D2 File Offset: 0x0002E4D2
		public static ushort Max(ushort a, ushort b)
		{
			if (a < b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C66 RID: 11366 RVA: 0x000302D2 File Offset: 0x0002E4D2
		public static int Max(int a, int b)
		{
			if (a < b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C67 RID: 11367 RVA: 0x000302DB File Offset: 0x0002E4DB
		public static uint Max(uint a, uint b)
		{
			if (a < b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C68 RID: 11368 RVA: 0x000302D2 File Offset: 0x0002E4D2
		public static long Max(long a, long b)
		{
			if (a < b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C69 RID: 11369 RVA: 0x000302DB File Offset: 0x0002E4DB
		public static ulong Max(ulong a, ulong b)
		{
			if (a < b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C6A RID: 11370 RVA: 0x000302D2 File Offset: 0x0002E4D2
		public static float Max(float a, float b)
		{
			if (a < b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C6B RID: 11371 RVA: 0x000302D2 File Offset: 0x0002E4D2
		public static double Max(double a, double b)
		{
			if (a < b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C6C RID: 11372 RVA: 0x000302E4 File Offset: 0x0002E4E4
		public static sbyte Min(sbyte a, sbyte b)
		{
			if (a > b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C6D RID: 11373 RVA: 0x000302E4 File Offset: 0x0002E4E4
		public static byte Min(byte a, byte b)
		{
			if (a > b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C6E RID: 11374 RVA: 0x000302E4 File Offset: 0x0002E4E4
		public static short Min(short a, short b)
		{
			if (a > b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C6F RID: 11375 RVA: 0x000302E4 File Offset: 0x0002E4E4
		public static ushort Min(ushort a, ushort b)
		{
			if (a > b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C70 RID: 11376 RVA: 0x000302E4 File Offset: 0x0002E4E4
		public static int Min(int a, int b)
		{
			if (a > b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C71 RID: 11377 RVA: 0x000302ED File Offset: 0x0002E4ED
		public static uint Min(uint a, uint b)
		{
			if (a > b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x000302E4 File Offset: 0x0002E4E4
		public static long Min(long a, long b)
		{
			if (a > b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x000302ED File Offset: 0x0002E4ED
		public static ulong Min(ulong a, ulong b)
		{
			if (a > b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C74 RID: 11380 RVA: 0x000302E4 File Offset: 0x0002E4E4
		public static float Min(float a, float b)
		{
			if (a > b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C75 RID: 11381 RVA: 0x000302E4 File Offset: 0x0002E4E4
		public static double Min(double a, double b)
		{
			if (a > b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C76 RID: 11382 RVA: 0x000ABFF4 File Offset: 0x000AA1F4
		public static sbyte MaxMagnitude(sbyte a, sbyte b)
		{
			sbyte b2 = ((a < 0) ? (-a) : a);
			sbyte b3 = ((b < 0) ? (-b) : b);
			if (b2 < b3)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C77 RID: 11383 RVA: 0x000302D2 File Offset: 0x0002E4D2
		public static byte MaxMagnitude(byte a, byte b)
		{
			if (a < b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x000AC01C File Offset: 0x000AA21C
		public static short MaxMagnitude(short a, short b)
		{
			short num = ((a < 0) ? (-a) : a);
			short num2 = ((b < 0) ? (-b) : b);
			if (num < num2)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C79 RID: 11385 RVA: 0x000302D2 File Offset: 0x0002E4D2
		public static ushort MaxMagnitude(ushort a, ushort b)
		{
			if (a < b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C7A RID: 11386 RVA: 0x000AC044 File Offset: 0x000AA244
		public static int MaxMagnitude(int a, int b)
		{
			int num = ((a < 0) ? (-a) : a);
			int num2 = ((b < 0) ? (-b) : b);
			if (num < num2)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C7B RID: 11387 RVA: 0x000302DB File Offset: 0x0002E4DB
		public static uint MaxMagnitude(uint a, uint b)
		{
			if (a < b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C7C RID: 11388 RVA: 0x000AC06C File Offset: 0x000AA26C
		public static long MaxMagnitude(long a, long b)
		{
			long num = ((a < 0L) ? (-a) : a);
			long num2 = ((b < 0L) ? (-b) : b);
			if (num < num2)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C7D RID: 11389 RVA: 0x000302DB File Offset: 0x0002E4DB
		public static ulong MaxMagnitude(ulong a, ulong b)
		{
			if (a < b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C7E RID: 11390 RVA: 0x000AC094 File Offset: 0x000AA294
		public static float MaxMagnitude(float a, float b)
		{
			float num = ((a < 0f) ? (-a) : a);
			float num2 = ((b < 0f) ? (-b) : b);
			if (num < num2)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C7F RID: 11391 RVA: 0x000AC0C4 File Offset: 0x000AA2C4
		public static double MaxMagnitude(double a, double b)
		{
			double num = ((a < 0.0) ? (-a) : a);
			double num2 = ((b < 0.0) ? (-b) : b);
			if (num < num2)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C80 RID: 11392 RVA: 0x000AC0FC File Offset: 0x000AA2FC
		public static sbyte MinMagnitude(sbyte a, sbyte b)
		{
			sbyte b2 = ((a < 0) ? (-a) : a);
			sbyte b3 = ((b < 0) ? (-b) : b);
			if (b2 > b3)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C81 RID: 11393 RVA: 0x000302E4 File Offset: 0x0002E4E4
		public static byte MinMagnitude(byte a, byte b)
		{
			if (a > b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C82 RID: 11394 RVA: 0x000AC124 File Offset: 0x000AA324
		public static short MinMagnitude(short a, short b)
		{
			short num = ((a < 0) ? (-a) : a);
			short num2 = ((b < 0) ? (-b) : b);
			if (num > num2)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C83 RID: 11395 RVA: 0x000302E4 File Offset: 0x0002E4E4
		public static ushort MinMagnitude(ushort a, ushort b)
		{
			if (a > b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C84 RID: 11396 RVA: 0x000AC14C File Offset: 0x000AA34C
		public static int MinMagnitude(int a, int b)
		{
			int num = ((a < 0) ? (-a) : a);
			int num2 = ((b < 0) ? (-b) : b);
			if (num > num2)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C85 RID: 11397 RVA: 0x000302ED File Offset: 0x0002E4ED
		public static uint MinMagnitude(uint a, uint b)
		{
			if (a > b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C86 RID: 11398 RVA: 0x000AC174 File Offset: 0x000AA374
		public static long MinMagnitude(long a, long b)
		{
			long num = ((a < 0L) ? (-a) : a);
			long num2 = ((b < 0L) ? (-b) : b);
			if (num > num2)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C87 RID: 11399 RVA: 0x000302ED File Offset: 0x0002E4ED
		public static ulong MinMagnitude(ulong a, ulong b)
		{
			if (a > b)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C88 RID: 11400 RVA: 0x000AC19C File Offset: 0x000AA39C
		public static float MinMagnitude(float a, float b)
		{
			float num = ((a < 0f) ? (-a) : a);
			float num2 = ((b < 0f) ? (-b) : b);
			if (num > num2)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C89 RID: 11401 RVA: 0x000AC1CC File Offset: 0x000AA3CC
		public static double MinMagnitude(double a, double b)
		{
			double num = ((a < 0.0) ? (-a) : a);
			double num2 = ((b < 0.0) ? (-b) : b);
			if (num > num2)
			{
				return b;
			}
			return a;
		}

		// Token: 0x06002C8A RID: 11402 RVA: 0x000302F6 File Offset: 0x0002E4F6
		public static bool IsMoreMagnitudeOrEqual(sbyte a, sbyte b)
		{
			if (a < 0)
			{
				a = -a;
			}
			if (b < 0)
			{
				b = -b;
			}
			return a >= b;
		}

		// Token: 0x06002C8B RID: 11403 RVA: 0x00030311 File Offset: 0x0002E511
		public static bool IsMoreMagnitudeOrEqual(byte a, byte b)
		{
			return a >= b;
		}

		// Token: 0x06002C8C RID: 11404 RVA: 0x0003031A File Offset: 0x0002E51A
		public static bool IsMoreMagnitudeOrEqual(short a, short b)
		{
			if (a < 0)
			{
				a = -a;
			}
			if (b < 0)
			{
				b = -b;
			}
			return a >= b;
		}

		// Token: 0x06002C8D RID: 11405 RVA: 0x00030311 File Offset: 0x0002E511
		public static bool IsMoreMagnitudeOrEqual(ushort a, ushort b)
		{
			return a >= b;
		}

		// Token: 0x06002C8E RID: 11406 RVA: 0x00030335 File Offset: 0x0002E535
		public static bool IsMoreMagnitudeOrEqual(int a, int b)
		{
			if (a < 0)
			{
				a = -a;
			}
			if (b < 0)
			{
				b = -b;
			}
			return a >= b;
		}

		// Token: 0x06002C8F RID: 11407 RVA: 0x0003034E File Offset: 0x0002E54E
		public static bool IsMoreMagnitudeOrEqual(uint a, uint b)
		{
			return a >= b;
		}

		// Token: 0x06002C90 RID: 11408 RVA: 0x00030357 File Offset: 0x0002E557
		public static bool IsMoreMagnitudeOrEqual(long a, long b)
		{
			if (a < 0L)
			{
				a = -a;
			}
			if (b < 0L)
			{
				b = -b;
			}
			return a >= b;
		}

		// Token: 0x06002C91 RID: 11409 RVA: 0x0003034E File Offset: 0x0002E54E
		public static bool IsMoreMagnitudeOrEqual(ulong a, ulong b)
		{
			return a >= b;
		}

		// Token: 0x06002C92 RID: 11410 RVA: 0x00030372 File Offset: 0x0002E572
		public static bool IsMoreMagnitudeOrEqual(float a, float b)
		{
			if (a < 0f)
			{
				a = -a;
			}
			if (b < 0f)
			{
				b = -b;
			}
			return a >= b;
		}

		// Token: 0x06002C93 RID: 11411 RVA: 0x00030393 File Offset: 0x0002E593
		public static bool IsMoreMagnitudeOrEqual(double a, double b)
		{
			if (a < 0.0)
			{
				a = -a;
			}
			if (b < 0.0)
			{
				b = -b;
			}
			return a >= b;
		}

		// Token: 0x06002C94 RID: 11412 RVA: 0x000303BC File Offset: 0x0002E5BC
		public static bool IsLessMagnitudeOrEqual(sbyte a, sbyte b)
		{
			if (a < 0)
			{
				a = -a;
			}
			if (b < 0)
			{
				b = -b;
			}
			return a <= b;
		}

		// Token: 0x06002C95 RID: 11413 RVA: 0x000303D7 File Offset: 0x0002E5D7
		public static bool IsLessMagnitudeOrEqual(byte a, byte b)
		{
			return a <= b;
		}

		// Token: 0x06002C96 RID: 11414 RVA: 0x000303E0 File Offset: 0x0002E5E0
		public static bool IsLessMagnitudeOrEqual(short a, short b)
		{
			if (a < 0)
			{
				a = -a;
			}
			if (b < 0)
			{
				b = -b;
			}
			return a <= b;
		}

		// Token: 0x06002C97 RID: 11415 RVA: 0x000303D7 File Offset: 0x0002E5D7
		public static bool IsLessMagnitudeOrEqual(ushort a, ushort b)
		{
			return a <= b;
		}

		// Token: 0x06002C98 RID: 11416 RVA: 0x000303FB File Offset: 0x0002E5FB
		public static bool IsLessMagnitudeOrEqual(int a, int b)
		{
			if (a < 0)
			{
				a = -a;
			}
			if (b < 0)
			{
				b = -b;
			}
			return a <= b;
		}

		// Token: 0x06002C99 RID: 11417 RVA: 0x00030414 File Offset: 0x0002E614
		public static bool IsLessMagnitudeOrEqual(uint a, uint b)
		{
			return a <= b;
		}

		// Token: 0x06002C9A RID: 11418 RVA: 0x0003041D File Offset: 0x0002E61D
		public static bool IsLessMagnitudeOrEqual(long a, long b)
		{
			if (a < 0L)
			{
				a = -a;
			}
			if (b < 0L)
			{
				b = -b;
			}
			return a <= b;
		}

		// Token: 0x06002C9B RID: 11419 RVA: 0x00030414 File Offset: 0x0002E614
		public static bool IsLessMagnitudeOrEqual(ulong a, ulong b)
		{
			return a <= b;
		}

		// Token: 0x06002C9C RID: 11420 RVA: 0x00030438 File Offset: 0x0002E638
		public static bool IsLessMagnitudeOrEqual(float a, float b)
		{
			if (a < 0f)
			{
				a = -a;
			}
			if (b < 0f)
			{
				b = -b;
			}
			return a <= b;
		}

		// Token: 0x06002C9D RID: 11421 RVA: 0x00030459 File Offset: 0x0002E659
		public static bool IsLessMagnitudeOrEqual(double a, double b)
		{
			if (a < 0.0)
			{
				a = -a;
			}
			if (b < 0.0)
			{
				b = -b;
			}
			return a <= b;
		}

		// Token: 0x06002C9E RID: 11422 RVA: 0x00030482 File Offset: 0x0002E682
		public static byte Clamp(byte value, byte min, byte max)
		{
			if (value < min)
			{
				value = min;
			}
			else if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x06002C9F RID: 11423 RVA: 0x00030482 File Offset: 0x0002E682
		public static sbyte Clamp(sbyte value, sbyte min, sbyte max)
		{
			if (value < min)
			{
				value = min;
			}
			else if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x06002CA0 RID: 11424 RVA: 0x00030482 File Offset: 0x0002E682
		public static short Clamp(short value, short min, short max)
		{
			if (value < min)
			{
				value = min;
			}
			else if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x06002CA1 RID: 11425 RVA: 0x00030482 File Offset: 0x0002E682
		public static ushort Clamp(ushort value, ushort min, ushort max)
		{
			if (value < min)
			{
				value = min;
			}
			else if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x06002CA2 RID: 11426 RVA: 0x00030482 File Offset: 0x0002E682
		public static int Clamp(int value, int min, int max)
		{
			if (value < min)
			{
				value = min;
			}
			else if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x06002CA3 RID: 11427 RVA: 0x00030494 File Offset: 0x0002E694
		public static uint Clamp(uint value, uint min, uint max)
		{
			if (value < min)
			{
				value = min;
			}
			else if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x06002CA4 RID: 11428 RVA: 0x00030482 File Offset: 0x0002E682
		public static long Clamp(long value, long min, long max)
		{
			if (value < min)
			{
				value = min;
			}
			else if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x06002CA5 RID: 11429 RVA: 0x00030494 File Offset: 0x0002E694
		public static ulong Clamp(ulong value, ulong min, ulong max)
		{
			if (value < min)
			{
				value = min;
			}
			else if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x06002CA6 RID: 11430 RVA: 0x00030494 File Offset: 0x0002E694
		public static float Clamp(float value, float min, float max)
		{
			if (value < min)
			{
				value = min;
			}
			else if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x06002CA7 RID: 11431 RVA: 0x00030494 File Offset: 0x0002E694
		public static double Clamp(double value, double min, double max)
		{
			if (value < min)
			{
				value = min;
			}
			else if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x06002CA8 RID: 11432 RVA: 0x000304A6 File Offset: 0x0002E6A6
		public static float Clamp01(float value)
		{
			if (value < 0f)
			{
				return 0f;
			}
			if (value > 1f)
			{
				return 1f;
			}
			return value;
		}

		// Token: 0x06002CA9 RID: 11433 RVA: 0x000AC204 File Offset: 0x000AA404
		public static float ClampAngle360(float angle)
		{
			float num = MathTools.Abs(angle);
			if (num >= 360f)
			{
				float num2 = num / 360f;
				float num3 = MathTools.Floor(num2);
				num2 -= num3;
				if (num2 == 0f)
				{
					return 0f;
				}
				if (num2 > 0f)
				{
					angle = (num - num3 * 360f) * MathTools.Sign(angle);
				}
			}
			if (angle < 0f)
			{
				angle = 360f + angle;
			}
			return angle;
		}

		// Token: 0x06002CAA RID: 11434 RVA: 0x000304C5 File Offset: 0x0002E6C5
		public static float ReverseAngleRotationDirection(float angle)
		{
			if (angle == 0f)
			{
				return 180f;
			}
			if (angle == 180f)
			{
				return 0f;
			}
			return 360f - angle + 180f;
		}

		// Token: 0x06002CAB RID: 11435 RVA: 0x000304F0 File Offset: 0x0002E6F0
		public static bool AngleIsNear(float angle, float targetAngle, float threshold)
		{
			if (threshold < 0f)
			{
				threshold = Mathf.Abs(threshold);
			}
			return MathTools.AngleIsBetween(angle, targetAngle - threshold, targetAngle + threshold);
		}

		// Token: 0x06002CAC RID: 11436 RVA: 0x0003050E File Offset: 0x0002E70E
		public static bool AngleIsBetween(float angle, float min, float max)
		{
			angle = MathTools.ClampAngle360(angle);
			min = MathTools.ClampAngle360(min);
			max = MathTools.ClampAngle360(max);
			if (min < max)
			{
				return min <= angle && angle <= max;
			}
			return min <= angle || angle <= max;
		}

		// Token: 0x06002CAD RID: 11437 RVA: 0x00030547 File Offset: 0x0002E747
		internal static bool tLsvUiCnetkDIziDDxcJHBztaqdh(int A_0, int A_1)
		{
			return (A_0 != 0 || A_1 != 0) && (A_0 & A_1) != 0;
		}

		// Token: 0x06002CAE RID: 11438 RVA: 0x000AC270 File Offset: 0x000AA470
		public static int IntPow(int x, uint pow)
		{
			int num = 1;
			while (pow != 0U)
			{
				if ((pow & 1U) == 1U)
				{
					num *= x;
				}
				x *= x;
				pow >>= 1;
			}
			return num;
		}

		// Token: 0x06002CAF RID: 11439 RVA: 0x00030557 File Offset: 0x0002E757
		public static uint RoundUpToPowerOf2(uint value)
		{
			if (value == 0U)
			{
				return 1U;
			}
			value -= 1U;
			value |= value >> 1;
			value |= value >> 2;
			value |= value >> 4;
			value |= value >> 8;
			value |= value >> 16;
			value += 1U;
			return value;
		}

		// Token: 0x06002CB0 RID: 11440 RVA: 0x0003058D File Offset: 0x0002E78D
		public static float BooleanToSign(bool b)
		{
			if (b)
			{
				return 1f;
			}
			return -1f;
		}

		// Token: 0x06002CB1 RID: 11441 RVA: 0x0003059D File Offset: 0x0002E79D
		public static bool SignToBoolean(float sign)
		{
			return sign >= 1f;
		}

		// Token: 0x06002CB2 RID: 11442 RVA: 0x000305AA File Offset: 0x0002E7AA
		public static float Sin(float value)
		{
			return (float)Math.Sin((double)value);
		}

		// Token: 0x06002CB3 RID: 11443 RVA: 0x000305B4 File Offset: 0x0002E7B4
		public static float Cos(float value)
		{
			return (float)Math.Cos((double)value);
		}

		// Token: 0x06002CB4 RID: 11444 RVA: 0x000305BE File Offset: 0x0002E7BE
		public static float Tan(float value)
		{
			return (float)Math.Tan((double)value);
		}

		// Token: 0x06002CB5 RID: 11445 RVA: 0x000305C8 File Offset: 0x0002E7C8
		public static float Asin(float value)
		{
			return (float)Math.Asin((double)value);
		}

		// Token: 0x06002CB6 RID: 11446 RVA: 0x000305D2 File Offset: 0x0002E7D2
		public static float Acos(float value)
		{
			return (float)Math.Acos((double)value);
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x000305DC File Offset: 0x0002E7DC
		public static float Atan(float value)
		{
			return (float)Math.Atan((double)value);
		}

		// Token: 0x06002CB8 RID: 11448 RVA: 0x000305E6 File Offset: 0x0002E7E6
		public static float Atan2(float y, float x)
		{
			return (float)Math.Atan2((double)y, (double)x);
		}

		// Token: 0x06002CB9 RID: 11449 RVA: 0x000305F2 File Offset: 0x0002E7F2
		public static float Sqrt(float value)
		{
			return (float)Math.Sqrt((double)value);
		}

		// Token: 0x06002CBA RID: 11450 RVA: 0x000305FC File Offset: 0x0002E7FC
		public static float Pow(float value, float p)
		{
			return (float)Math.Pow((double)value, (double)p);
		}

		// Token: 0x06002CBB RID: 11451 RVA: 0x00030608 File Offset: 0x0002E808
		public static float Exp(float power)
		{
			return (float)Math.Exp((double)power);
		}

		// Token: 0x06002CBC RID: 11452 RVA: 0x00030612 File Offset: 0x0002E812
		public static float Log(float value, float p)
		{
			return (float)Math.Log((double)value, (double)p);
		}

		// Token: 0x06002CBD RID: 11453 RVA: 0x0003061E File Offset: 0x0002E81E
		public static float Log(float value)
		{
			return (float)Math.Log((double)value);
		}

		// Token: 0x06002CBE RID: 11454 RVA: 0x00030628 File Offset: 0x0002E828
		public static float Log10(float value)
		{
			return (float)Math.Log10((double)value);
		}

		// Token: 0x06002CBF RID: 11455 RVA: 0x00030632 File Offset: 0x0002E832
		public static float Ceil(float value)
		{
			return (float)Math.Ceiling((double)value);
		}

		// Token: 0x06002CC0 RID: 11456 RVA: 0x0003063C File Offset: 0x0002E83C
		public static float Floor(float value)
		{
			return (float)Math.Floor((double)value);
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x00030646 File Offset: 0x0002E846
		public static float Round(float value)
		{
			return (float)Math.Round((double)value);
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x00030650 File Offset: 0x0002E850
		public static int CeilToInt(float value)
		{
			return (int)Math.Ceiling((double)value);
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x0003065A File Offset: 0x0002E85A
		public static int FloorToInt(float value)
		{
			return (int)Math.Floor((double)value);
		}

		// Token: 0x06002CC4 RID: 11460 RVA: 0x00030664 File Offset: 0x0002E864
		public static int RoundToInt(float value)
		{
			return (int)Math.Round((double)value);
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x0003066E File Offset: 0x0002E86E
		public static float Sign(float value)
		{
			if (value >= 0f)
			{
				return 1f;
			}
			return -1f;
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x00030683 File Offset: 0x0002E883
		public static int Sign(int value)
		{
			if (value >= 0)
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x0003068C File Offset: 0x0002E88C
		public static float Repeat(float t, float length)
		{
			return t - MathTools.Floor(t / length) * length;
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x000AC29C File Offset: 0x000AA49C
		public static float DeltaAngle(float current, float target)
		{
			float num = MathTools.Repeat(target - current, 360f);
			if (num > 180f)
			{
				num -= 360f;
			}
			return num;
		}

		// Token: 0x06002CC9 RID: 11465 RVA: 0x000AC2C8 File Offset: 0x000AA4C8
		public static Vector2 MaxMagnitude(Vector2 a, Vector2 b)
		{
			float sqrMagnitude = a.sqrMagnitude;
			float sqrMagnitude2 = b.sqrMagnitude;
			if (sqrMagnitude >= sqrMagnitude2)
			{
				return a;
			}
			return b;
		}

		// Token: 0x06002CCA RID: 11466 RVA: 0x000AC2EC File Offset: 0x000AA4EC
		public static Vector3 MaxMagnitude(Vector3 a, Vector3 b)
		{
			float sqrMagnitude = a.sqrMagnitude;
			float sqrMagnitude2 = b.sqrMagnitude;
			if (sqrMagnitude >= sqrMagnitude2)
			{
				return a;
			}
			return b;
		}

		// Token: 0x06002CCB RID: 11467 RVA: 0x000AC310 File Offset: 0x000AA510
		public static Vector2 MinMagnitude(Vector2 a, Vector2 b)
		{
			float sqrMagnitude = a.sqrMagnitude;
			float sqrMagnitude2 = b.sqrMagnitude;
			if (sqrMagnitude <= sqrMagnitude2)
			{
				return a;
			}
			return b;
		}

		// Token: 0x06002CCC RID: 11468 RVA: 0x000AC334 File Offset: 0x000AA534
		public static Vector3 MinMagnitude(Vector3 a, Vector3 b)
		{
			float sqrMagnitude = a.sqrMagnitude;
			float sqrMagnitude2 = b.sqrMagnitude;
			if (sqrMagnitude <= sqrMagnitude2)
			{
				return a;
			}
			return b;
		}

		// Token: 0x06002CCD RID: 11469 RVA: 0x000AC358 File Offset: 0x000AA558
		public static Vector2 Clamp(Vector2 value, Vector2 min, Vector2 max)
		{
			return new Vector2((value.x < min.x) ? min.x : ((value.x > max.x) ? max.x : value.x), (value.y < min.y) ? min.y : ((value.y > max.y) ? max.y : value.y));
		}

		// Token: 0x06002CCE RID: 11470 RVA: 0x000AC3D0 File Offset: 0x000AA5D0
		public static Vector2 Clamp(Vector2 value, float min, float max)
		{
			return new Vector2((value.x < min) ? min : ((value.x > max) ? max : value.x), (value.y < min) ? min : ((value.y > max) ? max : value.y));
		}

		// Token: 0x06002CCF RID: 11471 RVA: 0x000AC420 File Offset: 0x000AA620
		public static Vector2 Clamp(Vector3 value, Vector3 min, Vector3 max)
		{
			return new Vector3((value.x < min.x) ? min.x : ((value.x > max.x) ? max.x : value.x), (value.y < min.y) ? min.y : ((value.y > max.y) ? max.y : value.y), (value.z < min.z) ? min.z : ((value.z > max.z) ? max.z : value.z));
		}

		// Token: 0x06002CD0 RID: 11472 RVA: 0x000AC4D0 File Offset: 0x000AA6D0
		public static Vector2 Clamp(Vector3 value, float min, float max)
		{
			return new Vector3((value.x < min) ? min : ((value.x > max) ? max : value.x), (value.y < min) ? min : ((value.y > max) ? max : value.y), (value.z < min) ? min : ((value.z > max) ? max : value.z));
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x0003069A File Offset: 0x0002E89A
		public static float Cross(Vector2 a, Vector2 b)
		{
			return a.x * b.y - a.y * b.x;
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x000306B7 File Offset: 0x0002E8B7
		public static float Multiply(Vector2 a, Vector2 b)
		{
			return a.x * b.x + a.y * b.y;
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x000AC544 File Offset: 0x000AA744
		public static bool RectContains(Rect rect, Vector2 pos, float rotation = 0f)
		{
			if (rotation == 0f)
			{
				return rect.Contains(pos);
			}
			Vector2 vector = MathTools.RotateWorldPoint(pos, rect.center, -rotation);
			return rect.Contains(vector);
		}

		// Token: 0x06002CD4 RID: 11476 RVA: 0x000AC57C File Offset: 0x000AA77C
		public static Vector2 RotateWorldPoint(Vector2 point, Vector2 center, float angle)
		{
			float num = point.x - center.x;
			float num2 = point.y - center.y;
			float num3 = 0.017453292f * MathTools.ClampAngle360(angle);
			float num4 = MathTools.Cos(num3);
			float num5 = MathTools.Sin(num3);
			float num6 = num * num4 - num2 * num5;
			float num7 = num * num5 + num2 * num4;
			return new Vector2(center.x + num6, center.y + num7);
		}

		// Token: 0x06002CD5 RID: 11477 RVA: 0x000AC5E4 File Offset: 0x000AA7E4
		public static Vector2 RotateLocalPoint(Vector2 point, float angle)
		{
			float x = point.x;
			float y = point.y;
			float num = 0.017453292f * MathTools.ClampAngle360(angle);
			float num2 = MathTools.Cos(num);
			float num3 = MathTools.Sin(num);
			float num4 = x * num2 - y * num3;
			float num5 = x * num3 + y * num2;
			return new Vector2(num4, num5);
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x000AC630 File Offset: 0x000AA830
		public static bool LineIntersectsRect(Vector2 point1, Vector2 point2, Rect rect, out float sqrMagnitude)
		{
			sqrMagnitude = float.PositiveInfinity;
			if (rect.Contains(point1) || rect.Contains(point2))
			{
				sqrMagnitude = 0f;
				return true;
			}
			Vector2 vector;
			bool flag = MathTools.LineSegementsIntersect(point1, point2, new Vector2(rect.xMin, rect.yMin), new Vector2(rect.xMin, rect.yMax), out vector, true);
			Vector2 vector2;
			bool flag2 = MathTools.LineSegementsIntersect(point1, point2, new Vector2(rect.xMax, rect.yMin), new Vector2(rect.xMax, rect.yMax), out vector2, true);
			Vector2 vector3;
			bool flag3 = MathTools.LineSegementsIntersect(point1, point2, new Vector2(rect.xMin, rect.yMax), new Vector2(rect.xMax, rect.yMax), out vector3, true);
			Vector2 vector4;
			bool flag4 = MathTools.LineSegementsIntersect(point1, point2, new Vector2(rect.xMin, rect.yMin), new Vector2(rect.xMax, rect.yMax), out vector4, true);
			if (!flag && !flag2 && !flag3 && !flag4)
			{
				return false;
			}
			if (flag)
			{
				sqrMagnitude = ((sqrMagnitude != float.PositiveInfinity) ? MathTools.Min(sqrMagnitude, (vector - point1).sqrMagnitude) : (vector - point1).sqrMagnitude);
			}
			if (flag2)
			{
				sqrMagnitude = ((sqrMagnitude != float.PositiveInfinity) ? MathTools.Min(sqrMagnitude, (vector2 - point1).sqrMagnitude) : (vector2 - point1).sqrMagnitude);
			}
			if (flag3)
			{
				sqrMagnitude = ((sqrMagnitude != float.PositiveInfinity) ? MathTools.Min(sqrMagnitude, (vector3 - point1).sqrMagnitude) : (vector3 - point1).sqrMagnitude);
			}
			if (flag4)
			{
				sqrMagnitude = ((sqrMagnitude != float.PositiveInfinity) ? MathTools.Min(sqrMagnitude, (vector4 - point1).sqrMagnitude) : (vector4 - point1).sqrMagnitude);
			}
			return true;
		}

		// Token: 0x06002CD7 RID: 11479 RVA: 0x000AC81C File Offset: 0x000AAA1C
		public static bool LineSegementsIntersect(Vector2 line1p1, Vector2 line1p2, Vector2 line2p1, Vector2 line2p2, out Vector2 intersection, bool collinearIntersects = false)
		{
			intersection = default(Vector2);
			Vector2 vector = line1p2 - line1p1;
			Vector2 vector2 = line2p2 - line2p1;
			float num = MathTools.Cross(vector, vector2);
			float num2 = MathTools.Cross(line2p1 - line1p1, vector);
			if (MathTools.IsZero(num) && MathTools.IsZero(num2))
			{
				return collinearIntersects && ((0f <= MathTools.Multiply(line2p1 - line1p1, vector) && MathTools.Multiply(line2p1 - line1p1, vector) <= MathTools.Multiply(vector, vector)) || (0f <= MathTools.Multiply(line1p1 - line2p1, vector2) && MathTools.Multiply(line1p1 - line2p1, vector2) <= MathTools.Multiply(vector2, vector2)));
			}
			if (MathTools.IsZero(num) && !MathTools.IsZero(num2))
			{
				return false;
			}
			float num3 = MathTools.Cross(line2p1 - line1p1, vector2) / num;
			float num4 = MathTools.Cross(line2p1 - line1p1, vector) / num;
			if (!MathTools.IsZero(num) && 0f <= num3 && num3 <= 1f && 0f <= num4 && num4 <= 1f)
			{
				intersection = line1p1 + num3 * vector;
				return true;
			}
			return false;
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x000AC93C File Offset: 0x000AAB3C
		private static bool MNRSLQpNvUdwPsWzLhYdVafCApsO(Vector2 A_0, Vector2 A_1, Vector2 A_2, Vector2 A_3, out Vector2 A_4)
		{
			float num = A_1.y - A_0.y;
			float num2 = A_0.x - A_1.x;
			float num3 = num * A_0.x + num2 * A_0.y;
			float num4 = A_3.y - A_2.y;
			float num5 = A_2.x - A_3.x;
			float num6 = num4 * A_2.x + num5 * A_2.y;
			float num7 = num * num5 - num4 * num2;
			if (num7 == 0f)
			{
				A_4 = Vector2.zero;
				return false;
			}
			A_4 = new Vector2((num5 * num3 - num2 * num6) / num7, (num * num6 - num4 * num3) / num7);
			return true;
		}

		// Token: 0x06002CD9 RID: 11481 RVA: 0x000AC9F0 File Offset: 0x000AABF0
		public static bool RectContains(Rect container, Rect child)
		{
			return child.xMin >= container.xMin && child.xMax <= container.xMax && child.yMin >= container.yMin && child.yMax <= container.yMax;
		}

		// Token: 0x06002CDA RID: 11482 RVA: 0x000ACA48 File Offset: 0x000AAC48
		public static bool GetOffsetToContainRect(Rect container, Rect child, out Vector2 offset)
		{
			offset = default(Vector2);
			if (container.width < child.width || container.height < child.height)
			{
				return false;
			}
			if (child.xMin < container.xMin)
			{
				offset.x += container.xMin - child.xMin;
			}
			if (child.xMax > container.xMax)
			{
				offset.x += container.xMax - child.xMax;
			}
			if (child.yMin < container.yMin)
			{
				offset.y += container.yMin - child.yMin;
			}
			if (child.yMax > container.yMax)
			{
				offset.y += container.yMax - child.yMax;
			}
			return true;
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x000306D4 File Offset: 0x0002E8D4
		public static Matrix4x4 TransformTo(Transform from, Transform to)
		{
			return to.worldToLocalMatrix * from.localToWorldMatrix;
		}

		// Token: 0x06002CDC RID: 11484 RVA: 0x000ACB24 File Offset: 0x000AAD24
		public static Rect TransformRect(Rect fromRect, Transform from, Transform to)
		{
			Matrix4x4 matrix4x = MathTools.TransformTo(from, to);
			Vector3 vector = new Vector2(fromRect.xMin, fromRect.yMin);
			Vector3 vector2 = new Vector2(fromRect.xMax, fromRect.yMax);
			vector = matrix4x.MultiplyPoint(vector);
			vector2 = matrix4x.MultiplyPoint(vector2);
			fromRect.xMin = vector.x;
			fromRect.yMin = vector.y;
			fromRect.xMax = vector2.x;
			fromRect.yMax = vector2.y;
			return fromRect;
		}

		// Token: 0x06002CDD RID: 11485 RVA: 0x000ACBB4 File Offset: 0x000AADB4
		public static Vector2 SnapVectorToNearestAngle(Vector2 vector, float angle)
		{
			float num = Vector2.Angle(vector, Vector3.up);
			if (num < angle / 2f)
			{
				return Vector2.up * vector.magnitude;
			}
			if (num > 180f - angle / 2f)
			{
				return -Vector2.up * vector.magnitude;
			}
			float num2 = Mathf.Round(num / angle) * angle - num;
			Vector3 vector2 = Vector3.Cross(Vector3.up, vector);
			return Quaternion.AngleAxis(num2, vector2) * vector;
		}

		// Token: 0x06002CDE RID: 11486 RVA: 0x000ACC48 File Offset: 0x000AAE48
		public static float SignedAngle(Vector3 from, Vector3 to, Vector3 axis)
		{
			float num = Vector3.Angle(from, to);
			float num2 = from.y * to.z - from.z * to.y;
			float num3 = from.z * to.x - from.x * to.z;
			float num4 = from.x * to.y - from.y * to.x;
			float num5 = Mathf.Sign(axis.x * num2 + axis.y * num3 + axis.z * num4);
			return num * num5;
		}

		// Token: 0x04001A8E RID: 6798
		private const float yESFckwGDlPQDxgCVCrltIxyPXVO = 1E-10f;

		// Token: 0x04001A8F RID: 6799
		private const double PmmcZHxparddVEswipcavBrUhXFq = 1E-10;

		// Token: 0x04001A90 RID: 6800
		private const float qLUqVTJKWjlUfhxKVrSUYmJRSkFo = 0.0001f;

		// Token: 0x04001A91 RID: 6801
		public const float PI = 3.1415927f;

		// Token: 0x04001A92 RID: 6802
		public const float Infinity = float.PositiveInfinity;

		// Token: 0x04001A93 RID: 6803
		public const float NegativeInfinity = float.NegativeInfinity;

		// Token: 0x04001A94 RID: 6804
		public const float Deg2Rad = 0.017453292f;

		// Token: 0x04001A95 RID: 6805
		public const float Rad2Deg = 57.29578f;

		// Token: 0x04001A96 RID: 6806
		public const float Epsilon = 1E-45f;
	}
}
