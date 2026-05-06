using System;
using System.Text;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000105 RID: 261
	[Serializable]
	public sealed class ActionElementMap
	{
		// Token: 0x06000968 RID: 2408 RVA: 0x000188A6 File Offset: 0x00016AA6
		internal static bool FNzOSxObDNOIEOlvRxKzPQCAAiBu(ActionElementMap A_0)
		{
			return A_0 != null && (A_0._actionId == -1 || ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.oirkpidGrGGBVBwILhlOiBoRmAJx(A_0._actionId));
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0004FE00 File Offset: 0x0004E000
		internal static void GDoHCDgIRUyLxTQONHGchvwcyfblb(ActionElementMap A_0, ActionElementMap A_1)
		{
			if (A_0 == null)
			{
				throw new ArgumentNullException("source");
			}
			if (A_1 == null)
			{
				throw new ArgumentNullException("destination");
			}
			A_1._actionId = A_0._actionId;
			A_1._actionCategoryId = A_0._actionCategoryId;
			A_1._elementType = A_0._elementType;
			A_1._elementIdentifierId = A_0._elementIdentifierId;
			A_1._axisRange = A_0._axisRange;
			A_1._invert = A_0._invert;
			A_1._axisContribution = A_0._axisContribution;
			A_1._keyboardKeyCode = A_0._keyboardKeyCode;
			A_1._modifierKey1 = A_0._modifierKey1;
			A_1._modifierKey2 = A_0._modifierKey2;
			A_1._modifierKey3 = A_0._modifierKey3;
			A_1.tFsoHCTfHePtKkQJgAyWMLArbiLv = A_0.tFsoHCTfHePtKkQJgAyWMLArbiLv;
			A_1.UEFlkmhvKEPMwDnDCDSuJslUBJYr = A_0.UEFlkmhvKEPMwDnDCDSuJslUBJYr;
			A_1.KqwXGEWavZsSiXfNxwxbVwhwPtzs = A_0.KqwXGEWavZsSiXfNxwxbVwhwPtzs;
			A_1.rxtlvrHnUnMbylxERfREDYZtKkxg = A_0.rxtlvrHnUnMbylxERfREDYZtKkxg;
			A_1.LryKGtPcoFaoohQlbuSZnRZUeXZr = A_0.LryKGtPcoFaoohQlbuSZnRZUeXZr;
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x0600096A RID: 2410 RVA: 0x000188CB File Offset: 0x00016ACB
		// (set) Token: 0x0600096B RID: 2411 RVA: 0x000188D3 File Offset: 0x00016AD3
		public int actionId
		{
			get
			{
				return this._actionId;
			}
			set
			{
				if (value == this._actionId)
				{
					return;
				}
				this._actionId = value;
				if (Application.isPlaying)
				{
					this.PMdiFTeVWXogOdFVYezBXnLtUdjn();
				}
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x0600096C RID: 2412 RVA: 0x000188F3 File Offset: 0x00016AF3
		// (set) Token: 0x0600096D RID: 2413 RVA: 0x000188FB File Offset: 0x00016AFB
		public ControllerElementType elementType
		{
			get
			{
				return this._elementType;
			}
			internal set
			{
				this._elementType = value;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x0600096E RID: 2414 RVA: 0x00018904 File Offset: 0x00016B04
		// (set) Token: 0x0600096F RID: 2415 RVA: 0x0004FEEC File Offset: 0x0004E0EC
		public int elementIdentifierId
		{
			get
			{
				return this._elementIdentifierId;
			}
			set
			{
				if (this._elementIdentifierId == value)
				{
					return;
				}
				this._elementIdentifierId = value;
				if (Application.isPlaying && this.tFsoHCTfHePtKkQJgAyWMLArbiLv != null)
				{
					Controller controller = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.RlEkxOznXejsVEaEPDBrHSAOjDAV(this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerType, this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerId, true);
					if (controller != null)
					{
						Controller.Element elementById = controller.GetElementById(value);
						if (elementById != null && elementById.type != this._elementType)
						{
							this.tFsoHCTfHePtKkQJgAyWMLArbiLv.YLbeAkqucDDuUExEPRILVlQuFjwBA(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, elementById.type);
						}
					}
				}
				if (Application.isPlaying)
				{
					this.ooaKGGgAtqXRxOiqOJCJQwAmxMUg(false);
				}
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000970 RID: 2416 RVA: 0x0001890C File Offset: 0x00016B0C
		// (set) Token: 0x06000971 RID: 2417 RVA: 0x00018914 File Offset: 0x00016B14
		public AxisRange axisRange
		{
			get
			{
				return this._axisRange;
			}
			set
			{
				if (this._axisRange == value)
				{
					return;
				}
				if (this._elementType != ControllerElementType.Axis && Application.isPlaying)
				{
					Logger.LogWarning("You cannot change AxisRange of a non-Axis mapping.");
					return;
				}
				this._axisRange = value;
				if (Application.isPlaying)
				{
					this.ooaKGGgAtqXRxOiqOJCJQwAmxMUg(false);
				}
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x0001894F File Offset: 0x00016B4F
		// (set) Token: 0x06000973 RID: 2419 RVA: 0x00018957 File Offset: 0x00016B57
		public bool invert
		{
			get
			{
				return this._invert;
			}
			set
			{
				this._invert = value;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x00018960 File Offset: 0x00016B60
		// (set) Token: 0x06000975 RID: 2421 RVA: 0x00018968 File Offset: 0x00016B68
		public Pole axisContribution
		{
			get
			{
				return this._axisContribution;
			}
			set
			{
				if (this._axisContribution == value)
				{
					return;
				}
				this._axisContribution = value;
				if (Application.isPlaying)
				{
					this.ooaKGGgAtqXRxOiqOJCJQwAmxMUg(false);
				}
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x00018989 File Offset: 0x00016B89
		// (set) Token: 0x06000977 RID: 2423 RVA: 0x0004FF7C File Offset: 0x0004E17C
		public KeyboardKeyCode keyboardKeyCode
		{
			get
			{
				return this._keyboardKeyCode;
			}
			set
			{
				if (this._keyboardKeyCode == value)
				{
					return;
				}
				if (this.tFsoHCTfHePtKkQJgAyWMLArbiLv != null && this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerType != ControllerType.Keyboard)
				{
					Logger.LogWarning("You cannot set the key code on a non-Keyboard mapping.");
					return;
				}
				this._keyboardKeyCode = value;
				if (Application.isPlaying)
				{
					this.ooaKGGgAtqXRxOiqOJCJQwAmxMUg(true);
				}
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x00018991 File Offset: 0x00016B91
		// (set) Token: 0x06000979 RID: 2425 RVA: 0x0004FFC8 File Offset: 0x0004E1C8
		public ModifierKey modifierKey1
		{
			get
			{
				return this._modifierKey1;
			}
			set
			{
				if (this._modifierKey1 == value)
				{
					return;
				}
				if (this.tFsoHCTfHePtKkQJgAyWMLArbiLv != null && this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerType != ControllerType.Keyboard)
				{
					Logger.LogWarning("You cannot set a modifier key on a non-Keyboard mapping.");
					return;
				}
				this._modifierKey1 = value;
				if (Application.isPlaying)
				{
					this.FcpaKCgSpgOnjthrEvqwmuOLWaVlA();
					this.ooaKGGgAtqXRxOiqOJCJQwAmxMUg(true);
				}
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x00018999 File Offset: 0x00016B99
		// (set) Token: 0x0600097B RID: 2427 RVA: 0x0005001C File Offset: 0x0004E21C
		public ModifierKey modifierKey2
		{
			get
			{
				return this._modifierKey2;
			}
			set
			{
				if (this._modifierKey2 == value)
				{
					return;
				}
				if (this.tFsoHCTfHePtKkQJgAyWMLArbiLv != null && this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerType != ControllerType.Keyboard)
				{
					Logger.LogWarning("You cannot set a modifier key on a non-Keyboard mapping.");
					return;
				}
				this._modifierKey2 = value;
				if (Application.isPlaying)
				{
					this.FcpaKCgSpgOnjthrEvqwmuOLWaVlA();
					this.ooaKGGgAtqXRxOiqOJCJQwAmxMUg(true);
				}
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x0600097C RID: 2428 RVA: 0x000189A1 File Offset: 0x00016BA1
		// (set) Token: 0x0600097D RID: 2429 RVA: 0x00050070 File Offset: 0x0004E270
		public ModifierKey modifierKey3
		{
			get
			{
				return this._modifierKey3;
			}
			set
			{
				if (this._modifierKey3 == value)
				{
					return;
				}
				if (this.tFsoHCTfHePtKkQJgAyWMLArbiLv != null && this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerType != ControllerType.Keyboard)
				{
					Logger.LogWarning("You cannot set a modifier key on a non-Keyboard mapping.");
					return;
				}
				this._modifierKey3 = value;
				if (Application.isPlaying)
				{
					this.FcpaKCgSpgOnjthrEvqwmuOLWaVlA();
					this.ooaKGGgAtqXRxOiqOJCJQwAmxMUg(true);
				}
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x000189A9 File Offset: 0x00016BA9
		public AxisType axisType
		{
			get
			{
				if (this._elementType != ControllerElementType.Axis)
				{
					return AxisType.None;
				}
				if (this._axisRange == AxisRange.Full)
				{
					return AxisType.Normal;
				}
				return AxisType.Split;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x0600097F RID: 2431 RVA: 0x000189C0 File Offset: 0x00016BC0
		public ModifierKeyFlags modifierKeyFlags
		{
			get
			{
				return ModifierKeyFlags.None | Keyboard.ModifierKeyToModifierKeyFlags(this._modifierKey1) | Keyboard.ModifierKeyToModifierKeyFlags(this._modifierKey2) | Keyboard.ModifierKeyToModifierKeyFlags(this._modifierKey3);
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x000189E7 File Offset: 0x00016BE7
		// (set) Token: 0x06000981 RID: 2433 RVA: 0x000189F4 File Offset: 0x00016BF4
		public KeyCode keyCode
		{
			get
			{
				return Keyboard.EbHpvaoMNLaZxbdXwZpHnMdiEpYP(this._keyboardKeyCode);
			}
			set
			{
				this.keyboardKeyCode = Keyboard.yLePueYInNJLKeVfeqjUgcZQNYyE(value);
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x00018A02 File Offset: 0x00016C02
		public bool hasModifiers
		{
			get
			{
				return this._keyboardKeyCode != KeyboardKeyCode.None && (this._modifierKey1 != ModifierKey.None || this._modifierKey2 != ModifierKey.None || this._modifierKey3 != ModifierKey.None);
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000983 RID: 2435 RVA: 0x00018A29 File Offset: 0x00016C29
		public ControllerMap controllerMap
		{
			get
			{
				return this.tFsoHCTfHePtKkQJgAyWMLArbiLv;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x00018A31 File Offset: 0x00016C31
		// (set) Token: 0x06000985 RID: 2437 RVA: 0x00018A39 File Offset: 0x00016C39
		public bool enabled
		{
			get
			{
				return this.rxtlvrHnUnMbylxERfREDYZtKkxg;
			}
			set
			{
				this.rxtlvrHnUnMbylxERfREDYZtKkxg = value;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x00018A42 File Offset: 0x00016C42
		public string elementIdentifierName
		{
			get
			{
				if (this.tFsoHCTfHePtKkQJgAyWMLArbiLv == null || this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerType != ControllerType.Keyboard)
				{
					return this.UEFlkmhvKEPMwDnDCDSuJslUBJYr;
				}
				return this.GlkmKJBgrpqtTDUGlmbOAGepoUOO();
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x00018A66 File Offset: 0x00016C66
		public string actionDescriptiveName
		{
			get
			{
				return this.LryKGtPcoFaoohQlbuSZnRZUeXZr;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x00018A6E File Offset: 0x00016C6E
		public int elementIndex
		{
			get
			{
				return this.KqwXGEWavZsSiXfNxwxbVwhwPtzs;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x00018A76 File Offset: 0x00016C76
		public int id
		{
			get
			{
				return this.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x00018A7E File Offset: 0x00016C7E
		private bool cXqrJTbMMEvmpNjdjEeVmjBZNeJT
		{
			get
			{
				return this.tFsoHCTfHePtKkQJgAyWMLArbiLv != null && this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerType == ControllerType.Keyboard;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x00018A98 File Offset: 0x00016C98
		private static int YMyiXoTmTwncdfyRVXCEhDTkknmt
		{
			get
			{
				int num = ActionElementMap.uidCounter;
				if (ActionElementMap.uidCounter == 2147483647)
				{
					ActionElementMap.uidCounter = 0;
					return num;
				}
				ActionElementMap.uidCounter++;
				return num;
			}
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00018ABE File Offset: 0x00016CBE
		public ActionElementMap()
		{
			this.HmgGGbdglhzdnCdelKEWIQOfpoRbc = ActionElementMap.YMyiXoTmTwncdfyRVXCEhDTkknmt;
			this._actionId = -1;
			this._elementIdentifierId = -1;
			this.rxtlvrHnUnMbylxERfREDYZtKkxg = true;
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x00018AED File Offset: 0x00016CED
		public ActionElementMap(ActionElementMap A_1)
			: this()
		{
			ActionElementMap.GDoHCDgIRUyLxTQONHGchvwcyfblb(A_1, this);
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00018AFC File Offset: 0x00016CFC
		public ActionElementMap(int A_1, ControllerElementType A_2, int A_3)
			: this()
		{
			this._actionId = A_1;
			this._elementType = A_2;
			this._elementIdentifierId = A_3;
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x00018B19 File Offset: 0x00016D19
		public ActionElementMap(int A_1, ControllerElementType A_2, int A_3, Pole A_4, AxisRange A_5)
			: this()
		{
			this._actionId = A_1;
			this._elementType = A_2;
			this._elementIdentifierId = A_3;
			this._axisContribution = A_4;
			this._axisRange = A_5;
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x00018B46 File Offset: 0x00016D46
		public ActionElementMap(int A_1, ControllerElementType A_2, int A_3, Pole A_4, AxisRange A_5, bool A_6)
			: this()
		{
			this._actionId = A_1;
			this._elementType = A_2;
			this._elementIdentifierId = A_3;
			this._axisContribution = A_4;
			this._axisRange = A_5;
			this._invert = A_6;
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x000500C4 File Offset: 0x0004E2C4
		public ActionElementMap(int A_1, ControllerElementType A_2, Pole A_3, KeyboardKeyCode A_4, ModifierKey A_5, ModifierKey A_6, ModifierKey A_7)
			: this()
		{
			this._actionId = A_1;
			this._elementType = A_2;
			this._axisContribution = A_3;
			this._keyboardKeyCode = A_4;
			this._modifierKey1 = A_5;
			this._modifierKey2 = A_6;
			this._modifierKey3 = A_7;
			this.RabGPByahWaGEyNRNGVQPUokDvmA();
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x00050114 File Offset: 0x0004E314
		public bool CheckForAssignmentConflict(ElementAssignment elementAssignment)
		{
			if (!this.YDwnNXcFMOXbXFSlqPXVmbordMcl(elementAssignment.type))
			{
				return false;
			}
			if (this.cXqrJTbMMEvmpNjdjEeVmjBZNeJT || this._keyboardKeyCode != KeyboardKeyCode.None)
			{
				KeyCode keyCode = elementAssignment.keyboardKey;
				if (keyCode == KeyCode.None)
				{
					keyCode = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.JHZZMWLFCfcovoLyOlyeqMGjZxfE.GetKeyCodeById(elementAssignment.elementIdentifierId);
				}
				return this.qFkWjXsQXMuMWkXzWERbzfVsTpcp(Keyboard.yLePueYInNJLKeVfeqjUgcZQNYyE(keyCode), elementAssignment.modifierKeyFlags);
			}
			return this.WdDTVCfxFeeghKtJzTaloUhUntpo(elementAssignment.elementIdentifierId, elementAssignment.axisRange);
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x00050188 File Offset: 0x0004E388
		public bool CheckForAssignmentConflict(ActionElementMap elementMap)
		{
			if (elementMap == null || elementMap == this)
			{
				return false;
			}
			if (this._elementType != elementMap._elementType)
			{
				return false;
			}
			if (this.cXqrJTbMMEvmpNjdjEeVmjBZNeJT || this._keyboardKeyCode != KeyboardKeyCode.None)
			{
				return this.qFkWjXsQXMuMWkXzWERbzfVsTpcp(elementMap._keyboardKeyCode, elementMap.modifierKeyFlags);
			}
			return this.WdDTVCfxFeeghKtJzTaloUhUntpo(elementMap._elementIdentifierId, elementMap._axisRange);
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x000501E4 File Offset: 0x0004E3E4
		public bool ShowInField(AxisRange fieldActionRange)
		{
			if (!ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.oirkpidGrGGBVBwILhlOiBoRmAJx(this._actionId))
			{
				return false;
			}
			if (fieldActionRange == AxisRange.Full)
			{
				if (this._elementType == ControllerElementType.Axis)
				{
					if (this.axisRange != AxisRange.Full)
					{
						return false;
					}
				}
				else if (this._elementType == ControllerElementType.Button && ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.DnpnlQeETKPlXpmLGXkIHYrxDjKM(this._actionId).type == InputActionType.Axis)
				{
					return false;
				}
			}
			else
			{
				if (this.elementType == ControllerElementType.Axis && this.axisRange == AxisRange.Full)
				{
					return false;
				}
				if (ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.DnpnlQeETKPlXpmLGXkIHYrxDjKM(this._actionId).type == InputActionType.Axis)
				{
					if (fieldActionRange == AxisRange.Positive && this.axisContribution != Pole.Positive)
					{
						return false;
					}
					if (fieldActionRange == AxisRange.Negative && this.axisContribution != Pole.Negative)
					{
						return false;
					}
				}
				else if (this.axisContribution != this.axisContribution)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x00050294 File Offset: 0x0004E494
		public bool IsTarget(ControllerElementTarget elementTarget)
		{
			lmkdoADpBIptybpFoZYnzosbkFuL lmkdoADpBIptybpFoZYnzosbkFuL = lmkdoADpBIptybpFoZYnzosbkFuL.MhsqbZbPJOnvVXrSREDMULmCAAzU(elementTarget);
			bool flag = this.IsTarget(lmkdoADpBIptybpFoZYnzosbkFuL);
			lmkdoADpBIptybpFoZYnzosbkFuL.DmyCQiKYQkNoCeRVTEuGRXSuDhIr(lmkdoADpBIptybpFoZYnzosbkFuL);
			return flag;
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x000502B8 File Offset: 0x0004E4B8
		public bool IsTarget(IControllerElementTarget elementTarget)
		{
			if (elementTarget == null)
			{
				return false;
			}
			if (this.tFsoHCTfHePtKkQJgAyWMLArbiLv != null)
			{
				Controller controller = elementTarget.controller;
				if (controller == null)
				{
					return false;
				}
				if (controller.id != this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerId || controller.type != this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerType)
				{
					return false;
				}
			}
			if (this._elementType != elementTarget.elementType)
			{
				return false;
			}
			if (this._elementType == ControllerElementType.Axis)
			{
				return this._elementIdentifierId == elementTarget.elementIdentifierId && this._axisRange == elementTarget.axisRange;
			}
			if (this._elementType == ControllerElementType.Button)
			{
				return this._elementIdentifierId == elementTarget.elementIdentifierId;
			}
			throw new NotImplementedException();
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x0005035C File Offset: 0x0004E55C
		internal void ooaKGGgAtqXRxOiqOJCJQwAmxMUg(ControllerMap A_1)
		{
			this.tFsoHCTfHePtKkQJgAyWMLArbiLv = A_1;
			ControllerType controllerType = A_1.controllerType;
			HardwareControllerMap_Game hardwareControllerMap_Game = ((A_1.controller != null) ? A_1.controller.jFRrwseBEkEHprWciuqausBhNhMQ : null);
			this.ooaKGGgAtqXRxOiqOJCJQwAmxMUg(controllerType, hardwareControllerMap_Game, controllerType == ControllerType.Keyboard && this._elementIdentifierId <= 0);
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00018B7B File Offset: 0x00016D7B
		internal void MEccwxdTtKCaixVnkRNViEysMKVF(ControllerMap A_1, HardwareControllerMap_Game A_2)
		{
			this.tFsoHCTfHePtKkQJgAyWMLArbiLv = A_1;
			this.ooaKGGgAtqXRxOiqOJCJQwAmxMUg(A_1.controllerType, A_2, A_1.controllerType == ControllerType.Keyboard && this._elementIdentifierId <= 0);
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00018BA8 File Offset: 0x00016DA8
		private void ooaKGGgAtqXRxOiqOJCJQwAmxMUg(bool A_1)
		{
			if (this.tFsoHCTfHePtKkQJgAyWMLArbiLv == null)
			{
				return;
			}
			this.ooaKGGgAtqXRxOiqOJCJQwAmxMUg(this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerType, (this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controller != null) ? this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controller.jFRrwseBEkEHprWciuqausBhNhMQ : null, A_1);
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x000503A8 File Offset: 0x0004E5A8
		private void ooaKGGgAtqXRxOiqOJCJQwAmxMUg(ControllerType A_1, HardwareControllerMap_Game A_2, bool A_3)
		{
			if (this.tFsoHCTfHePtKkQJgAyWMLArbiLv == null)
			{
				return;
			}
			if (A_1 == ControllerType.Keyboard)
			{
				Keyboard keyboard = ReInput.controllers.Keyboard;
				if (A_3)
				{
					this.KqwXGEWavZsSiXfNxwxbVwhwPtzs = keyboard.GetButtonIndex(this._keyboardKeyCode);
					this.RabGPByahWaGEyNRNGVQPUokDvmA();
				}
				else
				{
					this.KqwXGEWavZsSiXfNxwxbVwhwPtzs = keyboard.GetButtonIndexById(this._elementIdentifierId);
					this.uIfpBBpYurQHhxQnOfJhtpHfFome();
				}
			}
			else
			{
				if (A_2 == null)
				{
					return;
				}
				ControllerElementType elementType = this._elementType;
				if (elementType != ControllerElementType.Axis)
				{
					if (elementType != ControllerElementType.Button)
					{
						throw new NotImplementedException();
					}
					this.KqwXGEWavZsSiXfNxwxbVwhwPtzs = A_2.GetButtonIndex(this._elementIdentifierId);
					this.UEFlkmhvKEPMwDnDCDSuJslUBJYr = A_2.GetElementIdentifierName(this._elementIdentifierId);
				}
				else
				{
					this.KqwXGEWavZsSiXfNxwxbVwhwPtzs = A_2.GetAxisIndex(this._elementIdentifierId);
					if (this.axisType == AxisType.Split)
					{
						if (this._axisRange == AxisRange.Positive)
						{
							this.UEFlkmhvKEPMwDnDCDSuJslUBJYr = A_2.GetElementIdentifierPositiveName(this._elementIdentifierId);
							if (string.IsNullOrEmpty(this.elementIdentifierName))
							{
								this.UEFlkmhvKEPMwDnDCDSuJslUBJYr = A_2.GetElementIdentifierName(this._elementIdentifierId) + " +";
							}
						}
						else
						{
							this.UEFlkmhvKEPMwDnDCDSuJslUBJYr = A_2.GetElementIdentifierNegativeName(this._elementIdentifierId);
							if (string.IsNullOrEmpty(this.elementIdentifierName))
							{
								this.UEFlkmhvKEPMwDnDCDSuJslUBJYr = A_2.GetElementIdentifierName(this._elementIdentifierId) + " -";
							}
						}
					}
					else
					{
						this.UEFlkmhvKEPMwDnDCDSuJslUBJYr = A_2.GetElementIdentifierName(this._elementIdentifierId);
					}
				}
			}
			this.PMdiFTeVWXogOdFVYezBXnLtUdjn();
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00050510 File Offset: 0x0004E710
		private void PMdiFTeVWXogOdFVYezBXnLtUdjn()
		{
			InputAction inputAction = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.DnpnlQeETKPlXpmLGXkIHYrxDjKM(this._actionId);
			if (inputAction == null)
			{
				this.LryKGtPcoFaoohQlbuSZnRZUeXZr = string.Empty;
				return;
			}
			if (inputAction.type == InputActionType.Axis)
			{
				if (this._elementType == ControllerElementType.Axis && this._axisRange == AxisRange.Full)
				{
					this.LryKGtPcoFaoohQlbuSZnRZUeXZr = inputAction.descriptiveName;
					return;
				}
				if (this._elementType != ControllerElementType.Axis && this._elementType != ControllerElementType.Button)
				{
					throw new NotImplementedException();
				}
				if (this._axisContribution == Pole.Positive)
				{
					this.LryKGtPcoFaoohQlbuSZnRZUeXZr = inputAction.positiveDescriptiveName;
					return;
				}
				if (this._axisContribution == Pole.Negative)
				{
					this.LryKGtPcoFaoohQlbuSZnRZUeXZr = inputAction.negativeDescriptiveName;
					return;
				}
				throw new NotImplementedException();
			}
			else
			{
				if (inputAction.type != InputActionType.Button)
				{
					throw new NotImplementedException();
				}
				if (this._elementType == ControllerElementType.Axis && this._axisRange == AxisRange.Full)
				{
					this.LryKGtPcoFaoohQlbuSZnRZUeXZr = inputAction.descriptiveName;
					return;
				}
				if (this._elementType != ControllerElementType.Axis && this._elementType != ControllerElementType.Button)
				{
					throw new NotImplementedException();
				}
				if (this._axisContribution == Pole.Negative)
				{
					this.LryKGtPcoFaoohQlbuSZnRZUeXZr = inputAction.negativeDescriptiveName;
					return;
				}
				this.LryKGtPcoFaoohQlbuSZnRZUeXZr = inputAction.descriptiveName;
				return;
			}
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00050610 File Offset: 0x0004E810
		private string GlkmKJBgrpqtTDUGlmbOAGepoUOO()
		{
			string text = Keyboard.GetKeyName((KeyCode)this._keyboardKeyCode);
			if (string.Equals(text, this.aIYdqSGMrzFNcsuXBkETomCIkmcp, 4) && this.exQEbrdGPIVYwqnaBLaXLqmnZeBR == this.modifierKeyFlags)
			{
				return this.UEFlkmhvKEPMwDnDCDSuJslUBJYr;
			}
			this.aIYdqSGMrzFNcsuXBkETomCIkmcp = text;
			this.exQEbrdGPIVYwqnaBLaXLqmnZeBR = this.modifierKeyFlags;
			if (this._modifierKey3 != ModifierKey.None)
			{
				text = string.Format("{0} + {1}", Consts.modifierKeyShortNames[(int)this._modifierKey3], text);
			}
			if (this._modifierKey2 != ModifierKey.None)
			{
				text = string.Format("{0} + {1}", Consts.modifierKeyShortNames[(int)this._modifierKey2], text);
			}
			if (this._modifierKey1 != ModifierKey.None)
			{
				text = string.Format("{0} + {1}", Consts.modifierKeyShortNames[(int)this._modifierKey1], text);
			}
			this.UEFlkmhvKEPMwDnDCDSuJslUBJYr = text;
			return text;
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x000506D4 File Offset: 0x0004E8D4
		internal void XAirnyQMgVEOfKycQSuOAyFtPbzG()
		{
			this._actionCategoryId = -1;
			this._actionId = -1;
			this._elementType = ControllerElementType.Axis;
			this._elementIdentifierId = -1;
			this._axisRange = AxisRange.Full;
			this._invert = false;
			this._axisContribution = Pole.Positive;
			this._keyboardKeyCode = KeyboardKeyCode.None;
			this._modifierKey1 = ModifierKey.None;
			this._modifierKey2 = ModifierKey.None;
			this._modifierKey3 = ModifierKey.None;
			this.tFsoHCTfHePtKkQJgAyWMLArbiLv = null;
			this.rxtlvrHnUnMbylxERfREDYZtKkxg = true;
			this.UEFlkmhvKEPMwDnDCDSuJslUBJYr = string.Empty;
			this.aIYdqSGMrzFNcsuXBkETomCIkmcp = null;
			this.exQEbrdGPIVYwqnaBLaXLqmnZeBR = ModifierKeyFlags.None;
			this.KqwXGEWavZsSiXfNxwxbVwhwPtzs = -1;
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00018BE5 File Offset: 0x00016DE5
		private bool qFkWjXsQXMuMWkXzWERbzfVsTpcp(KeyboardKeyCode A_1, ModifierKeyFlags A_2)
		{
			return this._elementType == ControllerElementType.Button && A_1 != KeyboardKeyCode.None && this._keyboardKeyCode == A_1 && Keyboard.rZfBkXLWLtFTOgTAIJVOixKoTMnhA(this.modifierKeyFlags) == Keyboard.rZfBkXLWLtFTOgTAIJVOixKoTMnhA(A_2);
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x0005075C File Offset: 0x0004E95C
		private bool WdDTVCfxFeeghKtJzTaloUhUntpo(int A_1, AxisRange A_2)
		{
			if (this._elementIdentifierId != A_1)
			{
				return false;
			}
			if (this._elementType == ControllerElementType.Button)
			{
				return true;
			}
			if (this._elementType == ControllerElementType.Axis)
			{
				return this._axisRange == AxisRange.Full || A_2 == AxisRange.Full || (this._axisRange == AxisRange.Positive && A_2 == AxisRange.Positive) || (this._axisRange == AxisRange.Negative && A_2 == AxisRange.Negative);
			}
			throw new NotImplementedException();
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x00018C18 File Offset: 0x00016E18
		private bool YDwnNXcFMOXbXFSlqPXVmbordMcl(ElementAssignmentType A_1)
		{
			if (this._elementType == ControllerElementType.Button)
			{
				if (A_1 == ElementAssignmentType.Button || A_1 == ElementAssignmentType.KeyboardKey)
				{
					return true;
				}
			}
			else
			{
				if (this._elementType != ControllerElementType.Axis)
				{
					throw new NotImplementedException();
				}
				if (A_1 == ElementAssignmentType.FullAxis || A_1 == ElementAssignmentType.SplitAxis)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x00018C45 File Offset: 0x00016E45
		private void RabGPByahWaGEyNRNGVQPUokDvmA()
		{
			this._elementIdentifierId = Keyboard.nYAUwyzKSOBogojfrfatIEaFoBriA(this._keyboardKeyCode);
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x00018C58 File Offset: 0x00016E58
		private void uIfpBBpYurQHhxQnOfJhtpHfFome()
		{
			if (this._elementIdentifierId < 0)
			{
				this._keyboardKeyCode = KeyboardKeyCode.None;
				return;
			}
			if (!ReInput.isReady)
			{
				return;
			}
			this._keyboardKeyCode = Keyboard.yLePueYInNJLKeVfeqjUgcZQNYyE(ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.JHZZMWLFCfcovoLyOlyeqMGjZxfE.GetKeyCodeById(this._elementIdentifierId));
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x000507BC File Offset: 0x0004E9BC
		private void FcpaKCgSpgOnjthrEvqwmuOLWaVlA()
		{
			if (this._modifierKey1 != ModifierKey.None)
			{
				if (this._modifierKey1 == this._modifierKey2)
				{
					this._modifierKey2 = ModifierKey.None;
				}
				if (this._modifierKey1 == this._modifierKey3)
				{
					this._modifierKey3 = ModifierKey.None;
				}
			}
			if (this._modifierKey2 != ModifierKey.None && this._modifierKey2 == this._modifierKey3)
			{
				this._modifierKey3 = ModifierKey.None;
			}
			if (this._modifierKey3 != ModifierKey.None && this._modifierKey2 == ModifierKey.None)
			{
				this._modifierKey2 = this._modifierKey3;
				this._modifierKey3 = ModifierKey.None;
			}
			if (this._modifierKey2 != ModifierKey.None && this._modifierKey1 == ModifierKey.None)
			{
				this._modifierKey1 = this._modifierKey2;
				this._modifierKey2 = ModifierKey.None;
			}
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00050860 File Offset: 0x0004EA60
		internal SerializedObject OJELLTcbTjFhSTQFZfrZDCWoifPjb()
		{
			return new SerializedObject(base.GetType(), SerializedObject.ObjectType.Object)
			{
				{
					"actionCategoryId",
					this._actionCategoryId,
					SerializedObject.FieldOptions.None
				},
				{
					"actionId",
					this._actionId,
					SerializedObject.FieldOptions.None
				},
				{
					"elementType",
					this._elementType,
					SerializedObject.FieldOptions.None
				},
				{
					"elementIdentifierId",
					this._elementIdentifierId,
					SerializedObject.FieldOptions.None
				},
				{
					"axisRange",
					this._axisRange,
					SerializedObject.FieldOptions.None
				},
				{
					"invert",
					this._invert,
					SerializedObject.FieldOptions.None
				},
				{
					"axisContribution",
					this._axisContribution,
					SerializedObject.FieldOptions.None
				},
				{
					"keyboardKeyCode",
					this._keyboardKeyCode,
					SerializedObject.FieldOptions.None
				},
				{
					"modifierKey1",
					this._modifierKey1,
					SerializedObject.FieldOptions.None
				},
				{
					"modifierKey2",
					this._modifierKey2,
					SerializedObject.FieldOptions.None
				},
				{
					"modifierKey3",
					this._modifierKey3,
					SerializedObject.FieldOptions.None
				},
				{
					"enabled",
					this.rxtlvrHnUnMbylxERfREDYZtKkxg,
					SerializedObject.FieldOptions.None
				}
			};
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00050954 File Offset: 0x0004EB54
		internal void xvjEpchaKEbiUHSDNCdUFCQfqFiEB(SerializedObject A_1)
		{
			this._actionCategoryId = -1;
			this._actionId = -1;
			this._elementIdentifierId = -1;
			this._axisRange = AxisRange.Full;
			this._invert = false;
			this._axisContribution = Pole.Positive;
			this._keyboardKeyCode = KeyboardKeyCode.None;
			this._modifierKey1 = ModifierKey.None;
			this._modifierKey2 = ModifierKey.None;
			this._modifierKey3 = ModifierKey.None;
			this.rxtlvrHnUnMbylxERfREDYZtKkxg = true;
			A_1.TryGetDeserializedValueByRef<int>("actionCategoryId", ref this._actionCategoryId);
			A_1.TryGetDeserializedValueByRef<int>("actionId", ref this._actionId);
			A_1.TryGetDeserializedValueByRef<ControllerElementType>("elementType", ref this._elementType);
			A_1.TryGetDeserializedValueByRef<int>("elementIdentifierId", ref this._elementIdentifierId);
			A_1.TryGetDeserializedValueByRef<AxisRange>("axisRange", ref this._axisRange);
			A_1.TryGetDeserializedValueByRef<bool>("invert", ref this._invert);
			A_1.TryGetDeserializedValueByRef<Pole>("axisContribution", ref this._axisContribution);
			A_1.TryGetDeserializedValueByRef<KeyboardKeyCode>("keyboardKeyCode", ref this._keyboardKeyCode);
			A_1.TryGetDeserializedValueByRef<ModifierKey>("modifierKey1", ref this._modifierKey1);
			A_1.TryGetDeserializedValueByRef<ModifierKey>("modifierKey2", ref this._modifierKey2);
			A_1.TryGetDeserializedValueByRef<ModifierKey>("modifierKey3", ref this._modifierKey3);
			A_1.TryGetDeserializedValueByRef<bool>("enabled", ref this.rxtlvrHnUnMbylxERfREDYZtKkxg);
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x00050A88 File Offset: 0x0004EC88
		public override string ToString()
		{
			if (ActionElementMap.s_toStringSB == null)
			{
				ActionElementMap.s_toStringSB = new StringBuilder();
			}
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "Id", this.HmgGGbdglhzdnCdelKEWIQOfpoRbc);
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "Enabled", this.rxtlvrHnUnMbylxERfREDYZtKkxg);
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "Controller Map Id", (this.tFsoHCTfHePtKkQJgAyWMLArbiLv != null) ? this.tFsoHCTfHePtKkQJgAyWMLArbiLv.id : (-1));
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "Action Id", this._actionId);
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "Action Descriptive Name", this.LryKGtPcoFaoohQlbuSZnRZUeXZr);
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "Element Type", this._elementType);
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "Element Identifier Id", this._elementIdentifierId);
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "Element Identifier Name", this.UEFlkmhvKEPMwDnDCDSuJslUBJYr);
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "Element Index", this.KqwXGEWavZsSiXfNxwxbVwhwPtzs);
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "Axis Range", this._axisRange);
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "Invert", this._invert);
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "Axis Contribution", this._axisContribution);
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "Keyboard Key Code", this._keyboardKeyCode);
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "Has Modifiers", this.hasModifiers);
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "Modifier Key 1", this._modifierKey1);
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "modifier Key 2", this._modifierKey2);
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "modifier Key 3", this._modifierKey3);
			StringTools.WriteVar(ActionElementMap.s_toStringSB, "modifier Key Flags", this.modifierKeyFlags);
			string text = ActionElementMap.s_toStringSB.ToString();
			ActionElementMap.s_toStringSB.Length = 0;
			return text;
		}

		// Token: 0x040006FE RID: 1790
		[SerializeField]
		[CustomObfuscation(rename = false)]
		internal int _actionCategoryId;

		// Token: 0x040006FF RID: 1791
		[SerializeField]
		[CustomObfuscation(rename = false)]
		internal int _actionId;

		// Token: 0x04000700 RID: 1792
		[SerializeField]
		[CustomObfuscation(rename = false)]
		internal ControllerElementType _elementType;

		// Token: 0x04000701 RID: 1793
		[CustomObfuscation(rename = false)]
		[SerializeField]
		internal int _elementIdentifierId;

		// Token: 0x04000702 RID: 1794
		[CustomObfuscation(rename = false)]
		[SerializeField]
		internal AxisRange _axisRange;

		// Token: 0x04000703 RID: 1795
		[SerializeField]
		[CustomObfuscation(rename = false)]
		internal bool _invert;

		// Token: 0x04000704 RID: 1796
		[SerializeField]
		[CustomObfuscation(rename = false)]
		internal Pole _axisContribution;

		// Token: 0x04000705 RID: 1797
		[CustomObfuscation(rename = false)]
		[SerializeField]
		internal KeyboardKeyCode _keyboardKeyCode;

		// Token: 0x04000706 RID: 1798
		[SerializeField]
		[CustomObfuscation(rename = false)]
		internal ModifierKey _modifierKey1;

		// Token: 0x04000707 RID: 1799
		[CustomObfuscation(rename = false)]
		[SerializeField]
		internal ModifierKey _modifierKey2;

		// Token: 0x04000708 RID: 1800
		[CustomObfuscation(rename = false)]
		[SerializeField]
		internal ModifierKey _modifierKey3;

		// Token: 0x04000709 RID: 1801
		[NonSerialized]
		internal ControllerMap tFsoHCTfHePtKkQJgAyWMLArbiLv;

		// Token: 0x0400070A RID: 1802
		[NonSerialized]
		internal bool rxtlvrHnUnMbylxERfREDYZtKkxg = true;

		// Token: 0x0400070B RID: 1803
		[NonSerialized]
		private string UEFlkmhvKEPMwDnDCDSuJslUBJYr;

		// Token: 0x0400070C RID: 1804
		[NonSerialized]
		internal string LryKGtPcoFaoohQlbuSZnRZUeXZr;

		// Token: 0x0400070D RID: 1805
		[NonSerialized]
		internal int KqwXGEWavZsSiXfNxwxbVwhwPtzs;

		// Token: 0x0400070E RID: 1806
		[NonSerialized]
		internal readonly int HmgGGbdglhzdnCdelKEWIQOfpoRbc;

		// Token: 0x0400070F RID: 1807
		[NonSerialized]
		private string aIYdqSGMrzFNcsuXBkETomCIkmcp;

		// Token: 0x04000710 RID: 1808
		[NonSerialized]
		private ModifierKeyFlags exQEbrdGPIVYwqnaBLaXLqmnZeBR;

		// Token: 0x04000711 RID: 1809
		private static int uidCounter;

		// Token: 0x04000712 RID: 1810
		private static StringBuilder s_toStringSB;
	}
}
