using System;
using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x02000271 RID: 625
	internal static class ComputedTransitionUtils
	{
		// Token: 0x06001373 RID: 4979 RVA: 0x00055150 File Offset: 0x00053350
		internal static void UpdateComputedTransitions(ref ComputedStyle computedStyle)
		{
			bool flag = computedStyle.computedTransitions == null;
			if (flag)
			{
				computedStyle.computedTransitions = ComputedTransitionUtils.GetOrComputeTransitionPropertyData(ref computedStyle);
			}
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x0005517C File Offset: 0x0005337C
		internal static bool HasTransitionProperty(this ComputedStyle computedStyle, StylePropertyId id)
		{
			for (int i = computedStyle.computedTransitions.Length - 1; i >= 0; i--)
			{
				ComputedTransitionProperty computedTransitionProperty = computedStyle.computedTransitions[i];
				bool flag = computedTransitionProperty.id == id || StylePropertyUtil.IsMatchingShorthand(computedTransitionProperty.id, id);
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x000551DC File Offset: 0x000533DC
		internal static bool GetTransitionProperty(this ComputedStyle computedStyle, StylePropertyId id, out ComputedTransitionProperty result)
		{
			for (int i = computedStyle.computedTransitions.Length - 1; i >= 0; i--)
			{
				ComputedTransitionProperty computedTransitionProperty = computedStyle.computedTransitions[i];
				bool flag = computedTransitionProperty.id == id || StylePropertyUtil.IsMatchingShorthand(computedTransitionProperty.id, id);
				if (flag)
				{
					result = computedTransitionProperty;
					return true;
				}
			}
			result = default(ComputedTransitionProperty);
			return false;
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x0005524C File Offset: 0x0005344C
		private static ComputedTransitionProperty[] GetOrComputeTransitionPropertyData(ref ComputedStyle computedStyle)
		{
			int transitionHashCode = ComputedTransitionUtils.GetTransitionHashCode(ref computedStyle);
			ComputedTransitionProperty[] array;
			bool flag = !StyleCache.TryGetValue(transitionHashCode, out array);
			if (flag)
			{
				ComputedTransitionUtils.ComputeTransitionPropertyData(ref computedStyle, ComputedTransitionUtils.s_ComputedTransitionsBuffer);
				array = new ComputedTransitionProperty[ComputedTransitionUtils.s_ComputedTransitionsBuffer.Count];
				ComputedTransitionUtils.s_ComputedTransitionsBuffer.CopyTo(array);
				ComputedTransitionUtils.s_ComputedTransitionsBuffer.Clear();
				StyleCache.SetValue(transitionHashCode, array);
			}
			return array;
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x000552B4 File Offset: 0x000534B4
		private static int GetTransitionHashCode(ref ComputedStyle cs)
		{
			int num = 0;
			foreach (TimeValue timeValue in cs.transitionDelay)
			{
				num = (num * 397) ^ timeValue.GetHashCode();
			}
			foreach (TimeValue timeValue2 in cs.transitionDuration)
			{
				num = (num * 397) ^ timeValue2.GetHashCode();
			}
			foreach (StylePropertyName stylePropertyName in cs.transitionProperty)
			{
				num = (num * 397) ^ stylePropertyName.GetHashCode();
			}
			foreach (EasingFunction easingFunction in cs.transitionTimingFunction)
			{
				num = (num * 397) ^ easingFunction.GetHashCode();
			}
			return num;
		}

		// Token: 0x06001378 RID: 4984 RVA: 0x00055424 File Offset: 0x00053624
		internal static bool SameTransitionProperty(ref ComputedStyle x, ref ComputedStyle y)
		{
			bool flag = x.computedTransitions == y.computedTransitions && x.computedTransitions != null;
			return flag || (ComputedTransitionUtils.SameTransitionProperty(x.transitionProperty, y.transitionProperty) && ComputedTransitionUtils.SameTransitionProperty(x.transitionDuration, y.transitionDuration) && ComputedTransitionUtils.SameTransitionProperty(x.transitionDelay, y.transitionDelay));
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x00055494 File Offset: 0x00053694
		private static bool SameTransitionProperty(List<StylePropertyName> a, List<StylePropertyName> b)
		{
			bool flag = a == b;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = a == null || b == null;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = a.Count != b.Count;
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						int count = a.Count;
						for (int i = 0; i < count; i++)
						{
							bool flag5 = a[i] != b[i];
							if (flag5)
							{
								return false;
							}
						}
						flag2 = true;
					}
				}
			}
			return flag2;
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x0005551C File Offset: 0x0005371C
		private static bool SameTransitionProperty(List<TimeValue> a, List<TimeValue> b)
		{
			bool flag = a == b;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = a == null || b == null;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = a.Count != b.Count;
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						int count = a.Count;
						for (int i = 0; i < count; i++)
						{
							bool flag5 = a[i] != b[i];
							if (flag5)
							{
								return false;
							}
						}
						flag2 = true;
					}
				}
			}
			return flag2;
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x000555A4 File Offset: 0x000537A4
		private static void ComputeTransitionPropertyData(ref ComputedStyle computedStyle, List<ComputedTransitionProperty> outData)
		{
			List<StylePropertyName> transitionProperty = computedStyle.transitionProperty;
			bool flag = transitionProperty == null || transitionProperty.Count == 0;
			if (!flag)
			{
				List<TimeValue> transitionDuration = computedStyle.transitionDuration;
				List<TimeValue> transitionDelay = computedStyle.transitionDelay;
				List<EasingFunction> transitionTimingFunction = computedStyle.transitionTimingFunction;
				int count = transitionProperty.Count;
				for (int i = 0; i < count; i++)
				{
					StylePropertyId id = transitionProperty[i].id;
					bool flag2 = id == StylePropertyId.Unknown || !StylePropertyUtil.IsAnimatable(id);
					if (!flag2)
					{
						int num = ComputedTransitionUtils.ConvertTransitionTime(ComputedTransitionUtils.GetWrappingTransitionData<TimeValue>(transitionDuration, i, new TimeValue(0f)));
						int num2 = ComputedTransitionUtils.ConvertTransitionTime(ComputedTransitionUtils.GetWrappingTransitionData<TimeValue>(transitionDelay, i, new TimeValue(0f)));
						float num3 = (float)(Mathf.Max(0, num) + num2);
						bool flag3 = num3 <= 0f;
						if (!flag3)
						{
							EasingFunction wrappingTransitionData = ComputedTransitionUtils.GetWrappingTransitionData<EasingFunction>(transitionTimingFunction, i, EasingMode.Ease);
							outData.Add(new ComputedTransitionProperty
							{
								id = id,
								durationMs = num,
								delayMs = num2,
								easingCurve = ComputedTransitionUtils.ConvertTransitionFunction(wrappingTransitionData.mode)
							});
						}
					}
				}
			}
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x000556E4 File Offset: 0x000538E4
		private static T GetWrappingTransitionData<T>(List<T> list, int i, T defaultValue)
		{
			return (list.Count == 0) ? defaultValue : list[i % list.Count];
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x00055710 File Offset: 0x00053910
		private static int ConvertTransitionTime(TimeValue time)
		{
			return Mathf.RoundToInt((time.unit == TimeUnit.Millisecond) ? time.value : (time.value * 1000f));
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x00055748 File Offset: 0x00053948
		private static Func<float, float> ConvertTransitionFunction(EasingMode mode)
		{
			Func<float, float> func;
			switch (mode)
			{
			default:
				func = (float t) => t * (1.8f + t * (-0.6f + t * -0.2f));
				break;
			case EasingMode.EaseIn:
				func = (float t) => Easing.InQuad(t);
				break;
			case EasingMode.EaseOut:
				func = (float t) => Easing.OutQuad(t);
				break;
			case EasingMode.EaseInOut:
				func = (float t) => Easing.InOutQuad(t);
				break;
			case EasingMode.Linear:
				func = (float t) => Easing.Linear(t);
				break;
			case EasingMode.EaseInSine:
				func = (float t) => Easing.InSine(t);
				break;
			case EasingMode.EaseOutSine:
				func = (float t) => Easing.OutSine(t);
				break;
			case EasingMode.EaseInOutSine:
				func = (float t) => Easing.InOutSine(t);
				break;
			case EasingMode.EaseInCubic:
				func = (float t) => Easing.InCubic(t);
				break;
			case EasingMode.EaseOutCubic:
				func = (float t) => Easing.OutCubic(t);
				break;
			case EasingMode.EaseInOutCubic:
				func = (float t) => Easing.InOutCubic(t);
				break;
			case EasingMode.EaseInCirc:
				func = (float t) => Easing.InCirc(t);
				break;
			case EasingMode.EaseOutCirc:
				func = (float t) => Easing.OutCirc(t);
				break;
			case EasingMode.EaseInOutCirc:
				func = (float t) => Easing.InOutCirc(t);
				break;
			case EasingMode.EaseInElastic:
				func = (float t) => Easing.InElastic(t);
				break;
			case EasingMode.EaseOutElastic:
				func = (float t) => Easing.OutElastic(t);
				break;
			case EasingMode.EaseInOutElastic:
				func = (float t) => Easing.InOutElastic(t);
				break;
			case EasingMode.EaseInBack:
				func = (float t) => Easing.InBack(t);
				break;
			case EasingMode.EaseOutBack:
				func = (float t) => Easing.OutBack(t);
				break;
			case EasingMode.EaseInOutBack:
				func = (float t) => Easing.InOutBack(t);
				break;
			case EasingMode.EaseInBounce:
				func = (float t) => Easing.InBounce(t);
				break;
			case EasingMode.EaseOutBounce:
				func = (float t) => Easing.OutBounce(t);
				break;
			case EasingMode.EaseInOutBounce:
				func = (float t) => Easing.InOutBounce(t);
				break;
			}
			return func;
		}

		// Token: 0x040008E4 RID: 2276
		private static List<ComputedTransitionProperty> s_ComputedTransitionsBuffer = new List<ComputedTransitionProperty>();
	}
}
