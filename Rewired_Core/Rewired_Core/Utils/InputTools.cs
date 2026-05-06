using System;
using System.Text.RegularExpressions;
using Rewired.Data.Mapping;
using UnityEngine;

namespace Rewired.Utils
{
	// Token: 0x0200045B RID: 1115
	[CustomClassObfuscation(renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal static class InputTools
	{
		// Token: 0x06002C26 RID: 11302 RVA: 0x000AB5D8 File Offset: 0x000A97D8
		public static float TransformAxis2DComponentValue(float value, float zero, float min, float max)
		{
			if (value < min)
			{
				value = min;
			}
			else if (value > max)
			{
				value = max;
			}
			if (MathTools.Approximately(value, zero))
			{
				return 0f;
			}
			if (value > zero)
			{
				value = MathTools.ValueInNewRange(value, zero, max, 0f, 1f);
			}
			else
			{
				value = MathTools.ValueInNewRange(value, min, zero, -1f, 0f);
			}
			return value;
		}

		// Token: 0x06002C27 RID: 11303 RVA: 0x000AB634 File Offset: 0x000A9834
		public static float GetCalibratedAxisValueClamped(float value, float zero, float min, float max, float deadZone, bool invert, bool applySensitivity, AxisSensitivityType sensitivityType, float sensitivity, AnimationCurve sensitivityCurve)
		{
			if (value < min)
			{
				value = min;
			}
			else if (value > max)
			{
				value = max;
			}
			if (MathTools.Approximately(value, zero))
			{
				return 0f;
			}
			if ((value > zero && value <= zero + deadZone) || (value < zero && value >= zero - deadZone))
			{
				return 0f;
			}
			if (value > zero)
			{
				value = MathTools.ValueInNewRange(value, zero + deadZone, max, 0f, 1f);
			}
			else
			{
				value = MathTools.ValueInNewRange(value, min, zero - deadZone, -1f, 0f);
			}
			if (applySensitivity)
			{
				value = InputTools.ApplySensitivity(value, sensitivityType, sensitivity, sensitivityCurve);
			}
			if (value > 0f)
			{
				if (value > 1f || 1f - value <= 0.001f)
				{
					value = 1f;
				}
			}
			else if (value < 0f && (value < -1f || value + 1f <= 0.001f))
			{
				value = -1f;
			}
			if (invert)
			{
				value *= -1f;
			}
			return value;
		}

		// Token: 0x06002C28 RID: 11304 RVA: 0x000AB71C File Offset: 0x000A991C
		public static float GetCalibratedAxisValue(float value, float deadZone, bool invert, bool applySensitivity, AxisSensitivityType sensitivityType, float sensitivity, AnimationCurve sensitivityCurve)
		{
			if (MathTools.Approximately(value, 0f))
			{
				return 0f;
			}
			if ((value > 0f && value <= 0f + deadZone) || (value < 0f && value >= 0f - deadZone))
			{
				return 0f;
			}
			value -= deadZone * MathTools.Sign(value);
			if (applySensitivity)
			{
				value = InputTools.ApplySensitivity(value, sensitivityType, sensitivity, sensitivityCurve);
			}
			if (invert)
			{
				value *= -1f;
			}
			return value;
		}

		// Token: 0x06002C29 RID: 11305 RVA: 0x000AB790 File Offset: 0x000A9990
		public static Vector2 ApplyRadialDeadZone(float xValue, float yValue, float deadzone)
		{
			Vector2 vector = new Vector2(xValue, yValue);
			if (vector.magnitude < deadzone)
			{
				return Vector2.zero;
			}
			float num = (vector.magnitude - deadzone) / (1f - deadzone);
			vector.Normalize();
			vector.x = MathTools.Clamp(vector.x * num, -1f, 1f);
			vector.y = MathTools.Clamp(vector.y * num, -1f, 1f);
			return vector;
		}

		// Token: 0x06002C2A RID: 11306 RVA: 0x000AB80C File Offset: 0x000A9A0C
		public static float ApplySensitivity(float value, AxisSensitivityType sensitivityType, float sensitivity, AnimationCurve sensitivityCurve)
		{
			if (value == 0f)
			{
				return 0f;
			}
			switch (sensitivityType)
			{
			case AxisSensitivityType.Multiplier:
				return value * sensitivity;
			case AxisSensitivityType.Power:
				if (sensitivity < 0f)
				{
					return 0f;
				}
				if (value > 0f)
				{
					return MathTools.Pow(value, sensitivity);
				}
				return MathTools.Pow(value * -1f, sensitivity) * -1f;
			case AxisSensitivityType.Curve:
			{
				if (sensitivityCurve == null)
				{
					return value;
				}
				float num = MathTools.Clamp(value, -1f, 1f);
				if (!InputTools.rzEOtVRrRAUgGoJAnDUvWFCDKnSv(sensitivityCurve))
				{
					num = MathTools.Abs(num);
				}
				return value * sensitivityCurve.Evaluate(num);
			}
			default:
				throw new NotImplementedException();
			}
		}

		// Token: 0x06002C2B RID: 11307 RVA: 0x000AB8A8 File Offset: 0x000A9AA8
		private static bool rzEOtVRrRAUgGoJAnDUvWFCDKnSv(AnimationCurve A_0)
		{
			if (A_0 == null)
			{
				return false;
			}
			int length = A_0.length;
			for (int i = 0; i < length; i++)
			{
				if (A_0[i].time < -0.2f)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002C2C RID: 11308 RVA: 0x000AB8E8 File Offset: 0x000A9AE8
		public static void ApplyRadialSensitivity(ref Vector2 value, AxisSensitivityType sensitivityType, float sensitivity, AnimationCurve sensitivityCurve)
		{
			switch (sensitivityType)
			{
			case AxisSensitivityType.Multiplier:
				value.x *= sensitivity;
				value.y *= sensitivity;
				return;
			case AxisSensitivityType.Power:
			{
				if (sensitivity < 0f)
				{
					value.x = 0f;
					value.y = 0f;
					return;
				}
				float num = MathTools.Pow(value.magnitude, sensitivity);
				value.Normalize();
				value.x *= num;
				value.y *= num;
				return;
			}
			case AxisSensitivityType.Curve:
			{
				if (sensitivityCurve == null)
				{
					return;
				}
				float num2 = MathTools.Clamp01(value.magnitude);
				float num3 = sensitivityCurve.Evaluate(num2);
				value.x *= num3;
				value.y *= num3;
				return;
			}
			default:
				throw new NotImplementedException();
			}
		}

		// Token: 0x06002C2D RID: 11309 RVA: 0x0002FFBE File Offset: 0x0002E1BE
		public static string FormatHardwareIdentifierString(string str)
		{
			if (str == null)
			{
				str = string.Empty;
			}
			str = Regex.Replace(str, "\\s*", string.Empty);
			return str;
		}

		// Token: 0x06002C2E RID: 11310 RVA: 0x0002FFDD File Offset: 0x0002E1DD
		public static AxisRange InvertAxisRange(AxisRange axisRange)
		{
			if (axisRange == AxisRange.Full)
			{
				return AxisRange.Full;
			}
			if (axisRange == AxisRange.Positive)
			{
				return AxisRange.Negative;
			}
			if (axisRange == AxisRange.Negative)
			{
				return AxisRange.Positive;
			}
			throw new NotImplementedException();
		}

		// Token: 0x06002C2F RID: 11311 RVA: 0x000AB9A0 File Offset: 0x000A9BA0
		public static void CompareLastActiveController(Controller controller, ref Controller lastController, ref double lastTime)
		{
			if (controller == null)
			{
				return;
			}
			double lastTimeAnyElementChanged = controller.GetLastTimeAnyElementChanged();
			if (lastTimeAnyElementChanged == 0.0)
			{
				return;
			}
			if (lastController != null && lastTimeAnyElementChanged <= lastTime)
			{
				return;
			}
			lastController = controller;
			lastTime = lastTimeAnyElementChanged;
		}

		// Token: 0x06002C30 RID: 11312 RVA: 0x000AB9D8 File Offset: 0x000A9BD8
		public static bool IsMappableControllerElementType(object type)
		{
			if (type == null)
			{
				return false;
			}
			Type type2 = type.GetType();
			if (type2 == typeof(ControllerElementType))
			{
				return InputTools.IsMappableType((ControllerElementType)type);
			}
			if (type2 == typeof(ControllerTemplateElementType))
			{
				return InputTools.IsMappableType((ControllerTemplateElementType)type);
			}
			throw new NotImplementedException();
		}

		// Token: 0x06002C31 RID: 11313 RVA: 0x0002FFF5 File Offset: 0x0002E1F5
		public static bool IsMappableType(ControllerElementType type)
		{
			return type < ControllerElementType.CompoundElement;
		}

		// Token: 0x06002C32 RID: 11314 RVA: 0x0002FFFC File Offset: 0x0002E1FC
		public static bool IsMappableType(ControllerTemplateElementType type)
		{
			return type == ControllerTemplateElementType.Axis || type == ControllerTemplateElementType.Button;
		}

		// Token: 0x06002C33 RID: 11315 RVA: 0x00030007 File Offset: 0x0002E207
		public static bool HandleForced4WayHatsOnUnknownControllers(int direction, ref HatType hatType)
		{
			if (hatType != HatType.EightWay)
			{
				return true;
			}
			if (!ReInput.configVars.force4WayHats)
			{
				return true;
			}
			if (direction % 2 != 0)
			{
				return false;
			}
			hatType = HatType.FourWay;
			return true;
		}

		// Token: 0x06002C34 RID: 11316 RVA: 0x00030029 File Offset: 0x0002E229
		public static float AxisToDigitalValue(float value)
		{
			if (MathTools.ApproximatelyZero(value))
			{
				return 0f;
			}
			if (value > 0f)
			{
				return 1f;
			}
			return -1f;
		}

		// Token: 0x06002C35 RID: 11317 RVA: 0x0003004C File Offset: 0x0002E24C
		public static float AxisToDigitalValue(float value, float threshold)
		{
			if (MathTools.IsNearZero(value, threshold))
			{
				return 0f;
			}
			if (value > 0f)
			{
				return 1f;
			}
			return -1f;
		}
	}
}
