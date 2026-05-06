using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000358 RID: 856
	internal static class ShorthandApplicator
	{
		// Token: 0x06001BD4 RID: 7124 RVA: 0x00081680 File Offset: 0x0007F880
		public static void ApplyBorderColor(StylePropertyReader reader, ref ComputedStyle computedStyle)
		{
			Color color;
			Color color2;
			Color color3;
			Color color4;
			ShorthandApplicator.CompileBoxArea(reader, out color, out color2, out color3, out color4);
			computedStyle.visualData.Write().borderTopColor = color;
			computedStyle.visualData.Write().borderRightColor = color2;
			computedStyle.visualData.Write().borderBottomColor = color3;
			computedStyle.visualData.Write().borderLeftColor = color4;
		}

		// Token: 0x06001BD5 RID: 7125 RVA: 0x000816E4 File Offset: 0x0007F8E4
		public static void ApplyBorderRadius(StylePropertyReader reader, ref ComputedStyle computedStyle)
		{
			Length length;
			Length length2;
			Length length3;
			Length length4;
			ShorthandApplicator.CompileBorderRadius(reader, out length, out length2, out length3, out length4);
			computedStyle.visualData.Write().borderTopLeftRadius = length;
			computedStyle.visualData.Write().borderTopRightRadius = length2;
			computedStyle.visualData.Write().borderBottomRightRadius = length3;
			computedStyle.visualData.Write().borderBottomLeftRadius = length4;
		}

		// Token: 0x06001BD6 RID: 7126 RVA: 0x00081748 File Offset: 0x0007F948
		public static void ApplyBorderWidth(StylePropertyReader reader, ref ComputedStyle computedStyle)
		{
			float num;
			float num2;
			float num3;
			float num4;
			ShorthandApplicator.CompileBoxArea(reader, out num, out num2, out num3, out num4);
			computedStyle.layoutData.Write().borderTopWidth = num;
			computedStyle.layoutData.Write().borderRightWidth = num2;
			computedStyle.layoutData.Write().borderBottomWidth = num3;
			computedStyle.layoutData.Write().borderLeftWidth = num4;
		}

		// Token: 0x06001BD7 RID: 7127 RVA: 0x000817AC File Offset: 0x0007F9AC
		public static void ApplyFlex(StylePropertyReader reader, ref ComputedStyle computedStyle)
		{
			float num;
			float num2;
			Length length;
			ShorthandApplicator.CompileFlexShorthand(reader, out num, out num2, out length);
			computedStyle.layoutData.Write().flexGrow = num;
			computedStyle.layoutData.Write().flexShrink = num2;
			computedStyle.layoutData.Write().flexBasis = length;
		}

		// Token: 0x06001BD8 RID: 7128 RVA: 0x000817FC File Offset: 0x0007F9FC
		public static void ApplyMargin(StylePropertyReader reader, ref ComputedStyle computedStyle)
		{
			Length length;
			Length length2;
			Length length3;
			Length length4;
			ShorthandApplicator.CompileBoxArea(reader, out length, out length2, out length3, out length4);
			computedStyle.layoutData.Write().marginTop = length;
			computedStyle.layoutData.Write().marginRight = length2;
			computedStyle.layoutData.Write().marginBottom = length3;
			computedStyle.layoutData.Write().marginLeft = length4;
		}

		// Token: 0x06001BD9 RID: 7129 RVA: 0x00081860 File Offset: 0x0007FA60
		public static void ApplyPadding(StylePropertyReader reader, ref ComputedStyle computedStyle)
		{
			Length length;
			Length length2;
			Length length3;
			Length length4;
			ShorthandApplicator.CompileBoxArea(reader, out length, out length2, out length3, out length4);
			computedStyle.layoutData.Write().paddingTop = length;
			computedStyle.layoutData.Write().paddingRight = length2;
			computedStyle.layoutData.Write().paddingBottom = length3;
			computedStyle.layoutData.Write().paddingLeft = length4;
		}

		// Token: 0x06001BDA RID: 7130 RVA: 0x000818C4 File Offset: 0x0007FAC4
		public static void ApplyTransition(StylePropertyReader reader, ref ComputedStyle computedStyle)
		{
			List<TimeValue> list;
			List<TimeValue> list2;
			List<StylePropertyName> list3;
			List<EasingFunction> list4;
			ShorthandApplicator.CompileTransition(reader, out list, out list2, out list3, out list4);
			computedStyle.transitionData.Write().transitionDelay.CopyFrom(list);
			computedStyle.transitionData.Write().transitionDuration.CopyFrom(list2);
			computedStyle.transitionData.Write().transitionProperty.CopyFrom(list3);
			computedStyle.transitionData.Write().transitionTimingFunction.CopyFrom(list4);
		}

		// Token: 0x06001BDB RID: 7131 RVA: 0x00081940 File Offset: 0x0007FB40
		public static void ApplyUnityTextOutline(StylePropertyReader reader, ref ComputedStyle computedStyle)
		{
			Color color;
			float num;
			ShorthandApplicator.CompileTextOutline(reader, out color, out num);
			computedStyle.inheritedData.Write().unityTextOutlineColor = color;
			computedStyle.inheritedData.Write().unityTextOutlineWidth = num;
		}

		// Token: 0x06001BDC RID: 7132 RVA: 0x0008197C File Offset: 0x0007FB7C
		private static bool CompileFlexShorthand(StylePropertyReader reader, out float grow, out float shrink, out Length basis)
		{
			grow = 0f;
			shrink = 1f;
			basis = Length.Auto();
			bool flag = false;
			int valueCount = reader.valueCount;
			bool flag2 = valueCount == 1 && reader.IsValueType(0, StyleValueType.Keyword);
			if (flag2)
			{
				bool flag3 = reader.IsKeyword(0, StyleValueKeyword.None);
				if (flag3)
				{
					flag = true;
					grow = 0f;
					shrink = 0f;
					basis = Length.Auto();
				}
				else
				{
					bool flag4 = reader.IsKeyword(0, StyleValueKeyword.Auto);
					if (flag4)
					{
						flag = true;
						grow = 1f;
						shrink = 1f;
						basis = Length.Auto();
					}
				}
			}
			else
			{
				bool flag5 = valueCount <= 3;
				if (flag5)
				{
					flag = true;
					grow = 0f;
					shrink = 1f;
					basis = Length.Percent(0f);
					bool flag6 = false;
					bool flag7 = false;
					int num = 0;
					while (num < valueCount && flag)
					{
						StyleValueType valueType = reader.GetValueType(num);
						bool flag8 = valueType == StyleValueType.Dimension || valueType == StyleValueType.Keyword;
						if (flag8)
						{
							bool flag9 = flag7;
							if (flag9)
							{
								flag = false;
								break;
							}
							flag7 = true;
							bool flag10 = valueType == StyleValueType.Keyword;
							if (flag10)
							{
								bool flag11 = reader.IsKeyword(num, StyleValueKeyword.Auto);
								if (flag11)
								{
									basis = Length.Auto();
								}
							}
							else
							{
								bool flag12 = valueType == StyleValueType.Dimension;
								if (flag12)
								{
									basis = reader.ReadLength(num);
								}
							}
							bool flag13 = flag6 && num != valueCount - 1;
							if (flag13)
							{
								flag = false;
							}
						}
						else
						{
							bool flag14 = valueType == StyleValueType.Float;
							if (flag14)
							{
								float num2 = reader.ReadFloat(num);
								bool flag15 = !flag6;
								if (flag15)
								{
									flag6 = true;
									grow = num2;
								}
								else
								{
									shrink = num2;
								}
							}
							else
							{
								flag = false;
							}
						}
						num++;
					}
				}
			}
			return flag;
		}

		// Token: 0x06001BDD RID: 7133 RVA: 0x00081B48 File Offset: 0x0007FD48
		private static void CompileBorderRadius(StylePropertyReader reader, out Length top, out Length right, out Length bottom, out Length left)
		{
			ShorthandApplicator.CompileBoxArea(reader, out top, out right, out bottom, out left);
			bool flag = top.IsAuto() || top.IsNone();
			if (flag)
			{
				top = 0f;
			}
			bool flag2 = right.IsAuto() || right.IsNone();
			if (flag2)
			{
				right = 0f;
			}
			bool flag3 = bottom.IsAuto() || bottom.IsNone();
			if (flag3)
			{
				bottom = 0f;
			}
			bool flag4 = left.IsAuto() || left.IsNone();
			if (flag4)
			{
				left = 0f;
			}
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x00081BFC File Offset: 0x0007FDFC
		private static void CompileBoxArea(StylePropertyReader reader, out Length top, out Length right, out Length bottom, out Length left)
		{
			top = 0f;
			right = 0f;
			bottom = 0f;
			left = 0f;
			switch (reader.valueCount)
			{
			case 0:
				break;
			case 1:
				top = (right = (bottom = (left = reader.ReadLength(0))));
				break;
			case 2:
				top = (bottom = reader.ReadLength(0));
				left = (right = reader.ReadLength(1));
				break;
			case 3:
				top = reader.ReadLength(0);
				left = (right = reader.ReadLength(1));
				bottom = reader.ReadLength(2);
				break;
			default:
				top = reader.ReadLength(0);
				right = reader.ReadLength(1);
				bottom = reader.ReadLength(2);
				left = reader.ReadLength(3);
				break;
			}
		}

		// Token: 0x06001BDF RID: 7135 RVA: 0x00081D44 File Offset: 0x0007FF44
		private static void CompileBoxArea(StylePropertyReader reader, out float top, out float right, out float bottom, out float left)
		{
			Length length;
			Length length2;
			Length length3;
			Length length4;
			ShorthandApplicator.CompileBoxArea(reader, out length, out length2, out length3, out length4);
			top = length.value;
			right = length2.value;
			bottom = length3.value;
			left = length4.value;
		}

		// Token: 0x06001BE0 RID: 7136 RVA: 0x00081D88 File Offset: 0x0007FF88
		private static void CompileBoxArea(StylePropertyReader reader, out Color top, out Color right, out Color bottom, out Color left)
		{
			top = Color.clear;
			right = Color.clear;
			bottom = Color.clear;
			left = Color.clear;
			switch (reader.valueCount)
			{
			case 0:
				break;
			case 1:
				top = (right = (bottom = (left = reader.ReadColor(0))));
				break;
			case 2:
				top = (bottom = reader.ReadColor(0));
				left = (right = reader.ReadColor(1));
				break;
			case 3:
				top = reader.ReadColor(0);
				left = (right = reader.ReadColor(1));
				bottom = reader.ReadColor(2);
				break;
			default:
				top = reader.ReadColor(0);
				right = reader.ReadColor(1);
				bottom = reader.ReadColor(2);
				left = reader.ReadColor(3);
				break;
			}
		}

		// Token: 0x06001BE1 RID: 7137 RVA: 0x00081EBC File Offset: 0x000800BC
		private static void CompileTextOutline(StylePropertyReader reader, out Color outlineColor, out float outlineWidth)
		{
			outlineColor = Color.clear;
			outlineWidth = 0f;
			int valueCount = reader.valueCount;
			for (int i = 0; i < valueCount; i++)
			{
				StyleValueType valueType = reader.GetValueType(i);
				bool flag = valueType == StyleValueType.Dimension;
				if (flag)
				{
					outlineWidth = reader.ReadFloat(i);
				}
				else
				{
					bool flag2 = valueType == StyleValueType.Enum || valueType == StyleValueType.Color;
					if (flag2)
					{
						outlineColor = reader.ReadColor(i);
					}
				}
			}
		}

		// Token: 0x06001BE2 RID: 7138 RVA: 0x00081F30 File Offset: 0x00080130
		private static void CompileTransition(StylePropertyReader reader, out List<TimeValue> outDelay, out List<TimeValue> outDuration, out List<StylePropertyName> outProperty, out List<EasingFunction> outTimingFunction)
		{
			ShorthandApplicator.s_TransitionDelayList.Clear();
			ShorthandApplicator.s_TransitionDurationList.Clear();
			ShorthandApplicator.s_TransitionPropertyList.Clear();
			ShorthandApplicator.s_TransitionTimingFunctionList.Clear();
			bool flag = true;
			bool flag2 = false;
			int valueCount = reader.valueCount;
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				bool flag3 = flag2;
				if (flag3)
				{
					break;
				}
				StylePropertyName stylePropertyName = InitialStyle.transitionProperty[0];
				TimeValue timeValue = InitialStyle.transitionDuration[0];
				TimeValue timeValue2 = InitialStyle.transitionDelay[0];
				EasingFunction easingFunction = InitialStyle.transitionTimingFunction[0];
				bool flag4 = false;
				bool flag5 = false;
				bool flag6 = false;
				bool flag7 = false;
				bool flag8 = false;
				while (num2 < valueCount && !flag8)
				{
					StyleValueType valueType = reader.GetValueType(num2);
					StyleValueType styleValueType = valueType;
					StyleValueType styleValueType2 = styleValueType;
					if (styleValueType2 <= StyleValueType.Dimension)
					{
						if (styleValueType2 != StyleValueType.Keyword)
						{
							if (styleValueType2 != StyleValueType.Dimension)
							{
								goto IL_01A3;
							}
							TimeValue timeValue3 = reader.ReadTimeValue(num2);
							bool flag9 = !flag4;
							if (flag9)
							{
								flag4 = true;
								timeValue = timeValue3;
							}
							else
							{
								bool flag10 = !flag5;
								if (flag10)
								{
									flag5 = true;
									timeValue2 = timeValue3;
								}
								else
								{
									flag = false;
								}
							}
						}
						else
						{
							bool flag11 = reader.IsKeyword(num2, StyleValueKeyword.None) && num == 0;
							if (flag11)
							{
								flag2 = true;
								flag6 = true;
								stylePropertyName = new StylePropertyName("none");
							}
							else
							{
								flag = false;
							}
						}
					}
					else if (styleValueType2 != StyleValueType.Enum)
					{
						if (styleValueType2 != StyleValueType.CommaSeparator)
						{
							goto IL_01A3;
						}
						flag8 = true;
						num++;
					}
					else
					{
						string text = reader.ReadAsString(num2);
						int num3;
						bool flag12 = !flag7 && StylePropertyUtil.TryGetEnumIntValue(StyleEnumType.EasingMode, text, out num3);
						if (flag12)
						{
							flag7 = true;
							easingFunction = (EasingMode)num3;
						}
						else
						{
							bool flag13 = !flag6;
							if (flag13)
							{
								flag6 = true;
								stylePropertyName = new StylePropertyName(text);
							}
							else
							{
								flag = false;
							}
						}
					}
					IL_01A7:
					num2++;
					continue;
					IL_01A3:
					flag = false;
					goto IL_01A7;
				}
				ShorthandApplicator.s_TransitionDelayList.Add(timeValue2);
				ShorthandApplicator.s_TransitionDurationList.Add(timeValue);
				ShorthandApplicator.s_TransitionPropertyList.Add(stylePropertyName);
				ShorthandApplicator.s_TransitionTimingFunctionList.Add(easingFunction);
				if (num2 >= valueCount || !flag)
				{
					goto IL_0209;
				}
			}
			flag = false;
			IL_0209:
			bool flag14 = flag;
			if (flag14)
			{
				outProperty = ShorthandApplicator.s_TransitionPropertyList;
				outDelay = ShorthandApplicator.s_TransitionDelayList;
				outDuration = ShorthandApplicator.s_TransitionDurationList;
				outTimingFunction = ShorthandApplicator.s_TransitionTimingFunctionList;
			}
			else
			{
				outProperty = InitialStyle.transitionProperty;
				outDelay = InitialStyle.transitionDelay;
				outDuration = InitialStyle.transitionDuration;
				outTimingFunction = InitialStyle.transitionTimingFunction;
			}
		}

		// Token: 0x04000D64 RID: 3428
		private static List<TimeValue> s_TransitionDelayList = new List<TimeValue>();

		// Token: 0x04000D65 RID: 3429
		private static List<TimeValue> s_TransitionDurationList = new List<TimeValue>();

		// Token: 0x04000D66 RID: 3430
		private static List<StylePropertyName> s_TransitionPropertyList = new List<StylePropertyName>();

		// Token: 0x04000D67 RID: 3431
		private static List<EasingFunction> s_TransitionTimingFunctionList = new List<EasingFunction>();
	}
}
