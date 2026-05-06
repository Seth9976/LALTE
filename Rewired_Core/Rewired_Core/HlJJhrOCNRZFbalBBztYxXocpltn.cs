using System;
using Rewired;

// Token: 0x020000E6 RID: 230
internal static class HlJJhrOCNRZFbalBBztYxXocpltn
{
	// Token: 0x06000762 RID: 1890 RVA: 0x00017321 File Offset: 0x00015521
	public static ControllerElementType wOFagOTdPKicYJKEDQMDzvMCwEDgA(ElementAssignmentType A_0)
	{
		if (A_0 == ElementAssignmentType.Button || A_0 == ElementAssignmentType.KeyboardKey)
		{
			return ControllerElementType.Button;
		}
		if (A_0 == ElementAssignmentType.FullAxis || A_0 == ElementAssignmentType.SplitAxis)
		{
			return ControllerElementType.Axis;
		}
		throw new NotImplementedException();
	}

	// Token: 0x06000763 RID: 1891 RVA: 0x00047FB8 File Offset: 0x000461B8
	public static ElementAssignmentType VJBKpXXCsapLiwsTIsZwSwamhpmA(ControllerType A_0, ControllerElementType A_1, AxisRange A_2)
	{
		ElementAssignmentType elementAssignmentType;
		if (A_0 == ControllerType.Keyboard)
		{
			elementAssignmentType = ElementAssignmentType.KeyboardKey;
		}
		else if (A_1 == ControllerElementType.Axis)
		{
			if (A_2 == AxisRange.Full)
			{
				elementAssignmentType = ElementAssignmentType.FullAxis;
			}
			else
			{
				elementAssignmentType = ElementAssignmentType.SplitAxis;
			}
		}
		else
		{
			if (A_1 == ControllerElementType.Button)
			{
				return ElementAssignmentType.Button;
			}
			throw new NotImplementedException();
		}
		return elementAssignmentType;
	}

	// Token: 0x06000764 RID: 1892 RVA: 0x0001733B File Offset: 0x0001553B
	public static AxisRange NEyGckJHlnqwGFUCHwhuMyadxifgb(Pole A_0)
	{
		if (A_0 == Pole.Positive)
		{
			return AxisRange.Positive;
		}
		if (A_0 == Pole.Negative)
		{
			return AxisRange.Negative;
		}
		throw new NotImplementedException();
	}

	// Token: 0x06000765 RID: 1893 RVA: 0x0001734D File Offset: 0x0001554D
	public static Type aYUsjZWvqrLJYFCLQJDUJDDLrZKm<\u0001>() where \u0001 : Controller
	{
		return HlJJhrOCNRZFbalBBztYxXocpltn.aYUsjZWvqrLJYFCLQJDUJDDLrZKm(typeof(\u0001));
	}

	// Token: 0x06000766 RID: 1894 RVA: 0x00047FE8 File Offset: 0x000461E8
	public static Type aYUsjZWvqrLJYFCLQJDUJDDLrZKm(Type A_0)
	{
		if (A_0 == typeof(Joystick))
		{
			return typeof(JoystickMap);
		}
		if (A_0 == typeof(Keyboard))
		{
			return typeof(KeyboardMap);
		}
		if (A_0 == typeof(Mouse))
		{
			return typeof(MouseMap);
		}
		if (A_0 == typeof(CustomController))
		{
			return typeof(CustomControllerMap);
		}
		if (A_0 == typeof(Controller))
		{
			throw new Exception(A_0.Name + " is not an allowed type.");
		}
		if (A_0 == typeof(ControllerWithMap))
		{
			throw new Exception(A_0.Name + " is not an allowed type.");
		}
		if (A_0 == typeof(ControllerWithAxes))
		{
			throw new Exception(A_0.Name + " is not an allowed type.");
		}
		throw new NotImplementedException();
	}

	// Token: 0x06000767 RID: 1895 RVA: 0x000480C4 File Offset: 0x000462C4
	public static Type KrruYtXuDzJWJKuBdowCqAqaAsaB(ControllerType A_0)
	{
		switch (A_0)
		{
		case ControllerType.Keyboard:
			return typeof(KeyboardMap);
		case ControllerType.Mouse:
			return typeof(MouseMap);
		case ControllerType.Joystick:
			return typeof(JoystickMap);
		default:
			if (A_0 != ControllerType.Custom)
			{
				throw new NotImplementedException();
			}
			return typeof(CustomControllerMap);
		}
	}

	// Token: 0x06000768 RID: 1896 RVA: 0x0004811C File Offset: 0x0004631C
	public static Type PGjfeKYtxuuhkVQsagLNmwdnjRg(ControllerType A_0)
	{
		switch (A_0)
		{
		case ControllerType.Keyboard:
			return typeof(Keyboard);
		case ControllerType.Mouse:
			return typeof(Mouse);
		case ControllerType.Joystick:
			return typeof(Joystick);
		default:
			if (A_0 != ControllerType.Custom)
			{
				throw new NotImplementedException();
			}
			return typeof(CustomController);
		}
	}

	// Token: 0x06000769 RID: 1897 RVA: 0x00048174 File Offset: 0x00046374
	public static ControllerType SAIzpTvsQdYzteoYEwKwiqZujIEA(Type A_0)
	{
		if (A_0 == null)
		{
			throw new ArgumentNullException("controllerType");
		}
		if (A_0 == typeof(Joystick))
		{
			return ControllerType.Joystick;
		}
		if (A_0 == typeof(Keyboard))
		{
			return ControllerType.Keyboard;
		}
		if (A_0 == typeof(Mouse))
		{
			return ControllerType.Mouse;
		}
		if (A_0 == typeof(CustomController))
		{
			return ControllerType.Custom;
		}
		if (A_0 == typeof(Controller))
		{
			throw new Exception(A_0.Name + " is not an allowed type.");
		}
		if (A_0 == typeof(ControllerWithMap))
		{
			throw new Exception(A_0.Name + " is not an allowed type.");
		}
		if (A_0 == typeof(ControllerWithAxes))
		{
			throw new Exception(A_0.Name + " is not an allowed type.");
		}
		throw new NotImplementedException();
	}

	// Token: 0x0600076A RID: 1898 RVA: 0x0001735E File Offset: 0x0001555E
	public static ControllerType SAIzpTvsQdYzteoYEwKwiqZujIEA<\u0001>()
	{
		return HlJJhrOCNRZFbalBBztYxXocpltn.SAIzpTvsQdYzteoYEwKwiqZujIEA(typeof(\u0001));
	}

	// Token: 0x0600076B RID: 1899 RVA: 0x0004823C File Offset: 0x0004643C
	public static ControllerType yWqeBoyQoefabekPiFDIetqzCukPA(Type A_0)
	{
		ControllerType controllerType;
		if (!HlJJhrOCNRZFbalBBztYxXocpltn.wrlmJxNhzqfohJfSPdvxSiihxDuf(A_0, out controllerType))
		{
			throw new Exception(A_0.Name + " is not an allowed type.");
		}
		return controllerType;
	}

	// Token: 0x0600076C RID: 1900 RVA: 0x0001736F File Offset: 0x0001556F
	public static ControllerType yWqeBoyQoefabekPiFDIetqzCukPA<\u0001>() where \u0001 : ControllerMap
	{
		return HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA(typeof(\u0001));
	}

	// Token: 0x0600076D RID: 1901 RVA: 0x0004826C File Offset: 0x0004646C
	public static bool wrlmJxNhzqfohJfSPdvxSiihxDuf(Type A_0, out ControllerType A_1)
	{
		if (A_0 == null)
		{
			throw new ArgumentNullException("mapType");
		}
		if (A_0 == typeof(JoystickMap))
		{
			A_1 = ControllerType.Joystick;
			return true;
		}
		if (A_0 == typeof(KeyboardMap))
		{
			A_1 = ControllerType.Keyboard;
			return true;
		}
		if (A_0 == typeof(MouseMap))
		{
			A_1 = ControllerType.Mouse;
			return true;
		}
		if (A_0 == typeof(CustomControllerMap))
		{
			A_1 = ControllerType.Custom;
			return true;
		}
		if (A_0 == typeof(ControllerMap))
		{
			A_1 = ControllerType.Keyboard;
			return false;
		}
		if (A_0 == typeof(ControllerMapWithAxes))
		{
			A_1 = ControllerType.Keyboard;
			return false;
		}
		throw new NotImplementedException();
	}

	// Token: 0x0600076E RID: 1902 RVA: 0x00017380 File Offset: 0x00015580
	public static bool wrlmJxNhzqfohJfSPdvxSiihxDuf<\u0001>(out ControllerType A_0) where \u0001 : ControllerMap
	{
		return HlJJhrOCNRZFbalBBztYxXocpltn.wrlmJxNhzqfohJfSPdvxSiihxDuf(typeof(\u0001), out A_0);
	}

	// Token: 0x0600076F RID: 1903 RVA: 0x000482FC File Offset: 0x000464FC
	public static ControllerType uPgalUMMvNYfpofFfUBBmbNyrtBf(Type A_0)
	{
		if (A_0 == null)
		{
			throw new ArgumentNullException("controllerMapSaveDataType");
		}
		if (A_0 == typeof(JoystickMapSaveData))
		{
			return ControllerType.Joystick;
		}
		if (A_0 == typeof(KeyboardMapSaveData))
		{
			return ControllerType.Keyboard;
		}
		if (A_0 == typeof(MouseMapSaveData))
		{
			return ControllerType.Mouse;
		}
		if (A_0 == typeof(CustomControllerMapSaveData))
		{
			return ControllerType.Custom;
		}
		if (A_0 == typeof(ControllerMapSaveData))
		{
			throw new Exception(A_0.Name + " is not an allowed type.");
		}
		throw new NotImplementedException();
	}

	// Token: 0x06000770 RID: 1904 RVA: 0x00017392 File Offset: 0x00015592
	public static ControllerType uPgalUMMvNYfpofFfUBBmbNyrtBf<\u0001>() where \u0001 : ControllerMapSaveData
	{
		return HlJJhrOCNRZFbalBBztYxXocpltn.uPgalUMMvNYfpofFfUBBmbNyrtBf(typeof(\u0001));
	}

	// Token: 0x06000771 RID: 1905 RVA: 0x000173A3 File Offset: 0x000155A3
	public static bool kDrsWkMmAXAdaUqGRIoDPUeKTcGO(ControllerTemplateElementType A_0, ControllerElementType A_1)
	{
		if (A_1 == ControllerElementType.Axis)
		{
			return A_0 == ControllerTemplateElementType.Axis;
		}
		if (A_1 == ControllerElementType.Button)
		{
			return A_0 == ControllerTemplateElementType.Button;
		}
		if (A_1 != ControllerElementType.CompoundElement)
		{
			throw new NotImplementedException();
		}
		return false;
	}

	// Token: 0x06000772 RID: 1906 RVA: 0x0004837C File Offset: 0x0004657C
	public static ControllerElementType LBYuDfwiXVGXlSytTmsLapuaSgHr(object A_0)
	{
		if (A_0 == null)
		{
			throw new ArgumentNullException("type");
		}
		Type type = A_0.GetType();
		if (type == typeof(ControllerElementType))
		{
			return (ControllerElementType)A_0;
		}
		if (type == typeof(ControllerTemplateElementType))
		{
			return HlJJhrOCNRZFbalBBztYxXocpltn.LBYuDfwiXVGXlSytTmsLapuaSgHr((ControllerTemplateElementType)A_0);
		}
		throw new NotImplementedException();
	}

	// Token: 0x06000773 RID: 1907 RVA: 0x00012B66 File Offset: 0x00010D66
	public static ControllerElementType LBYuDfwiXVGXlSytTmsLapuaSgHr(ControllerTemplateElementType A_0)
	{
		if (A_0 == ControllerTemplateElementType.Axis)
		{
			return ControllerElementType.Axis;
		}
		if (A_0 != ControllerTemplateElementType.Button)
		{
			throw new NotImplementedException();
		}
		return ControllerElementType.Button;
	}

	// Token: 0x06000774 RID: 1908 RVA: 0x000173C4 File Offset: 0x000155C4
	public static ControllerTemplateElementSourceType zpcmcolEtwqbjPHwnQsrNFwPxMEY(ControllerTemplateElementType A_0, bool A_1)
	{
		if (A_0 == ControllerTemplateElementType.Axis)
		{
			return ControllerTemplateElementSourceType.Axis;
		}
		if (A_0 == ControllerTemplateElementType.Button)
		{
			return ControllerTemplateElementSourceType.Button;
		}
		if (A_1)
		{
			throw new NotImplementedException();
		}
		return (ControllerTemplateElementSourceType)(-1);
	}

	// Token: 0x06000775 RID: 1909 RVA: 0x000173C4 File Offset: 0x000155C4
	public static ControllerTemplateElementType fLRNNPBTUDRCREUOypFEUpDFmQBe(ControllerElementType A_0, bool A_1)
	{
		if (A_0 == ControllerElementType.Axis)
		{
			return ControllerTemplateElementType.Axis;
		}
		if (A_0 == ControllerElementType.Button)
		{
			return ControllerTemplateElementType.Button;
		}
		if (A_1)
		{
			throw new NotImplementedException();
		}
		return (ControllerTemplateElementType)(-1);
	}
}
