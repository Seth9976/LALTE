using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Rewired.Data.Mapping;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using UnityEngine;

namespace Rewired
{
	// Token: 0x0200011B RID: 283
	public abstract class ControllerMap
	{
		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000AC6 RID: 2758 RVA: 0x00019A7A File Offset: 0x00017C7A
		private static int YMyiXoTmTwncdfyRVXCEhDTkknmt
		{
			get
			{
				int qbNAeQRKyATDhRZgVonKyMQPfStL = ControllerMap.QbNAeQRKyATDhRZgVonKyMQPfStL;
				if (ControllerMap.QbNAeQRKyATDhRZgVonKyMQPfStL == 2147483647)
				{
					ControllerMap.QbNAeQRKyATDhRZgVonKyMQPfStL = 0;
					return qbNAeQRKyATDhRZgVonKyMQPfStL;
				}
				ControllerMap.QbNAeQRKyATDhRZgVonKyMQPfStL++;
				return qbNAeQRKyATDhRZgVonKyMQPfStL;
			}
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x00054448 File Offset: 0x00052648
		public ControllerMap()
		{
			this._id = ControllerMap.YMyiXoTmTwncdfyRVXCEhDTkknmt;
			this._sourceMapId = -1;
			this.OXqQRlZdjxEklKsdYkBcbDRMtvldb = new AList<ActionElementMap>();
			this.UsRuGuWEavpBGkIVUxhFgEVlGMIbA = new ReadOnlyCollection<ActionElementMap>(this.OXqQRlZdjxEklKsdYkBcbDRMtvldb);
			this.vCuvhkZFYJGtoPprGvUBifidjKhAA = new AList<ActionElementMap>();
			this.xAiDuYmgfMfKHRBKzajGAbcVYNDo = new ReadOnlyCollection<ActionElementMap>(this.vCuvhkZFYJGtoPprGvUBifidjKhAA);
			this.TJBlqEMqdAobgIXGnGqmmgxkkdye = ReInput.id;
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x000544CC File Offset: 0x000526CC
		public ControllerMap(ControllerMap A_1)
			: this()
		{
			this._id = ControllerMap.YMyiXoTmTwncdfyRVXCEhDTkknmt;
			this._sourceMapId = A_1._sourceMapId;
			this._categoryId = A_1._categoryId;
			this._layoutId = A_1._layoutId;
			this._name = A_1._name;
			this._hardwareGuid = A_1._hardwareGuid;
			this._enabled = A_1._enabled;
			this._playerId = A_1._playerId;
			this._controllerId = A_1._controllerId;
			this._controllerType = A_1._controllerType;
			if (A_1.OXqQRlZdjxEklKsdYkBcbDRMtvldb != null)
			{
				int count = A_1.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Count;
				for (int i = 0; i < count; i++)
				{
					this.BJNHwkRsVQjwEQAMdnxfJzirBEGe(new ActionElementMap(A_1.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i]));
				}
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x00019AA0 File Offset: 0x00017CA0
		public int id
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return -1;
				}
				return this._id;
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000ACA RID: 2762 RVA: 0x00019AC3 File Offset: 0x00017CC3
		// (set) Token: 0x06000ACB RID: 2763 RVA: 0x00019AE6 File Offset: 0x00017CE6
		public int sourceMapId
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return -1;
				}
				return this._sourceMapId;
			}
			internal set
			{
				this._sourceMapId = value;
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000ACC RID: 2764 RVA: 0x00019AEF File Offset: 0x00017CEF
		// (set) Token: 0x06000ACD RID: 2765 RVA: 0x00019B12 File Offset: 0x00017D12
		public int categoryId
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return -1;
				}
				return this._categoryId;
			}
			internal set
			{
				this._categoryId = value;
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000ACE RID: 2766 RVA: 0x00019B1B File Offset: 0x00017D1B
		// (set) Token: 0x06000ACF RID: 2767 RVA: 0x00019B3E File Offset: 0x00017D3E
		public int layoutId
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return -1;
				}
				return this._layoutId;
			}
			internal set
			{
				this._layoutId = value;
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000AD0 RID: 2768 RVA: 0x00019B47 File Offset: 0x00017D47
		// (set) Token: 0x06000AD1 RID: 2769 RVA: 0x00019B6E File Offset: 0x00017D6E
		public string name
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return string.Empty;
				}
				return this._name;
			}
			internal set
			{
				this._name = value;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x00019B77 File Offset: 0x00017D77
		// (set) Token: 0x06000AD3 RID: 2771 RVA: 0x00019B9E File Offset: 0x00017D9E
		public Guid hardwareGuid
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return Guid.Empty;
				}
				return this._hardwareGuid;
			}
			internal set
			{
				this._hardwareGuid = value;
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x00019BA7 File Offset: 0x00017DA7
		// (set) Token: 0x06000AD5 RID: 2773 RVA: 0x00019BCA File Offset: 0x00017DCA
		public bool enabled
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return false;
				}
				return this._enabled;
			}
			set
			{
				this._enabled = value;
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x00019BD3 File Offset: 0x00017DD3
		// (set) Token: 0x06000AD7 RID: 2775 RVA: 0x00019BF6 File Offset: 0x00017DF6
		public int playerId
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return -1;
				}
				return this._playerId;
			}
			internal set
			{
				this._playerId = value;
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x00019BFF File Offset: 0x00017DFF
		// (set) Token: 0x06000AD9 RID: 2777 RVA: 0x00019C22 File Offset: 0x00017E22
		public int controllerId
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return -1;
				}
				return this._controllerId;
			}
			internal set
			{
				this._controllerId = value;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000ADA RID: 2778 RVA: 0x00019C2B File Offset: 0x00017E2B
		public Controller controller
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return ReInput.controllers.GetController(this._controllerType, this._controllerId);
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000ADB RID: 2779 RVA: 0x00019C5E File Offset: 0x00017E5E
		public ControllerType controllerType
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return ControllerType.Keyboard;
				}
				return this._controllerType;
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000ADC RID: 2780 RVA: 0x00019C81 File Offset: 0x00017E81
		public Player player
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return ReInput.players.GetPlayer(this._playerId);
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000ADD RID: 2781 RVA: 0x00019CAE File Offset: 0x00017EAE
		public int elementMapCount
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return 0;
				}
				return this.vCuvhkZFYJGtoPprGvUBifidjKhAA.Count;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000ADE RID: 2782 RVA: 0x00019CD6 File Offset: 0x00017ED6
		public int buttonMapCount
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return 0;
				}
				return this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Count;
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x00019CFE File Offset: 0x00017EFE
		public IList<ActionElementMap> AllMaps
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
				}
				return this.xAiDuYmgfMfKHRBKzajGAbcVYNDo;
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x00019CFE File Offset: 0x00017EFE
		public IList<ActionElementMap> ElementMaps
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
				}
				return this.xAiDuYmgfMfKHRBKzajGAbcVYNDo;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x00019D25 File Offset: 0x00017F25
		public IList<ActionElementMap> ButtonMaps
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
				}
				return this.UsRuGuWEavpBGkIVUxhFgEVlGMIbA;
			}
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x00054590 File Offset: 0x00052790
		public bool ContainsAction(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			InputAction inputAction = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.pUPiNUtjuwTnatUqXcHdmhDkfcIDA(actionName, true);
			return inputAction != null && this.ContainsAction(inputAction.id);
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x000545D8 File Offset: 0x000527D8
		public virtual bool ContainsAction(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (actionId < 0)
			{
				return false;
			}
			int buttonMapCount = this.buttonMapCount;
			for (int i = 0; i < buttonMapCount; i++)
			{
				if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i]._actionId == actionId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x00054630 File Offset: 0x00052830
		public bool ContainsElementIdentifier(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			AList<ActionElementMap> alist = this.vCuvhkZFYJGtoPprGvUBifidjKhAA;
			for (int i = 0; i < alist.Count; i++)
			{
				if (this.vCuvhkZFYJGtoPprGvUBifidjKhAA[i].elementIdentifierId == elementIdentifierId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x00054688 File Offset: 0x00052888
		public bool ContainsKeyboardKey(KeyCode keyCode, ModifierKeyFlags modifierKeys)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			AList<ActionElementMap> alist = this.vCuvhkZFYJGtoPprGvUBifidjKhAA;
			for (int i = 0; i < alist.Count; i++)
			{
				if (this.vCuvhkZFYJGtoPprGvUBifidjKhAA[i].keyCode == keyCode && this.vCuvhkZFYJGtoPprGvUBifidjKhAA[i].modifierKeyFlags == modifierKeys)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x000546F4 File Offset: 0x000528F4
		public bool ContainsElementMap(ActionElementMap elementMap)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (elementMap == null)
			{
				return false;
			}
			AList<ActionElementMap> alist = this.vCuvhkZFYJGtoPprGvUBifidjKhAA;
			for (int i = 0; i < alist.Count; i++)
			{
				if (this.vCuvhkZFYJGtoPprGvUBifidjKhAA[i].HmgGGbdglhzdnCdelKEWIQOfpoRbc == elementMap.id)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x00054758 File Offset: 0x00052958
		public bool ContainsElementMap(int elementMapId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			AList<ActionElementMap> alist = this.vCuvhkZFYJGtoPprGvUBifidjKhAA;
			for (int i = 0; i < alist.Count; i++)
			{
				if (this.vCuvhkZFYJGtoPprGvUBifidjKhAA[i].HmgGGbdglhzdnCdelKEWIQOfpoRbc == elementMapId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x000547B0 File Offset: 0x000529B0
		public bool ReplaceOrCreateElementMap(ElementAssignment elementAssignment)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			ActionElementMap actionElementMap;
			return this.ReplaceOrCreateElementMap(elementAssignment, out actionElementMap);
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x00019D4C File Offset: 0x00017F4C
		public bool ReplaceOrCreateElementMap(ElementAssignment elementAssignment, out ActionElementMap result)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				result = null;
				return false;
			}
			if (this.GetElementMap(elementAssignment.elementMapId) == null)
			{
				return this.CreateElementMap(elementAssignment, out result);
			}
			return this.ReplaceElementMap(elementAssignment, out result);
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x000547E4 File Offset: 0x000529E4
		public bool CreateElementMap(ElementAssignment elementAssignment)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			ActionElementMap actionElementMap;
			return this.CreateElementMap(elementAssignment, out actionElementMap);
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x00054818 File Offset: 0x00052A18
		public bool CreateElementMap(ElementAssignment elementAssignment, out ActionElementMap result)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				result = null;
				return false;
			}
			if (this._controllerType == ControllerType.Keyboard)
			{
				return this.CreateElementMap(elementAssignment.actionId, elementAssignment.axisContribution, elementAssignment.keyboardKey, elementAssignment.modifierKeyFlags, out result);
			}
			if (this._controllerType == ControllerType.Joystick || this._controllerType == ControllerType.Mouse || this._controllerType == ControllerType.Custom)
			{
				return this.CreateElementMap(elementAssignment.actionId, elementAssignment.axisContribution, elementAssignment.elementIdentifierId, HlJJhrOCNRZFbalBBztYxXocpltn.wOFagOTdPKicYJKEDQMDzvMCwEDgA(elementAssignment.type), elementAssignment.axisRange, elementAssignment.invert, out result);
			}
			throw new NotImplementedException();
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x000548C0 File Offset: 0x00052AC0
		public bool CreateElementMap(int actionId, Pole axisContribution, KeyCode keyCode, ModifierKey modifierKey1, ModifierKey modifierKey2, ModifierKey modifierKey3)
		{
			ActionElementMap actionElementMap;
			return this.CreateElementMap(actionId, axisContribution, keyCode, modifierKey1, modifierKey2, modifierKey3, out actionElementMap);
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x000548E0 File Offset: 0x00052AE0
		public bool CreateElementMap(int actionId, Pole axisContribution, KeyCode keyCode, ModifierKey modifierKey1, ModifierKey modifierKey2, ModifierKey modifierKey3, out ActionElementMap result)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				result = null;
				return false;
			}
			ActionElementMap actionElementMap = new ActionElementMap(actionId, ControllerElementType.Button, axisContribution, (KeyboardKeyCode)keyCode, modifierKey1, modifierKey2, modifierKey3);
			ReInput.controllers.Keyboard.KCPUtbEmKNFoZAkoxilSEpINlBaCA(this, actionElementMap);
			this.BJNHwkRsVQjwEQAMdnxfJzirBEGe(actionElementMap);
			result = actionElementMap;
			return true;
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x0005493C File Offset: 0x00052B3C
		public bool CreateElementMap(int actionId, Pole axisContribution, KeyCode keyCode, ModifierKeyFlags modifierKeyFlags)
		{
			ActionElementMap actionElementMap;
			return this.CreateElementMap(actionId, axisContribution, keyCode, modifierKeyFlags, out actionElementMap);
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x00054958 File Offset: 0x00052B58
		public bool CreateElementMap(int actionId, Pole axisContribution, KeyCode keyCode, ModifierKeyFlags modifierKeyFlags, out ActionElementMap result)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				result = null;
				return false;
			}
			jtbGowdaNUNPCyIPjjErWrHAAzTaA jtbGowdaNUNPCyIPjjErWrHAAzTaA = jtbGowdaNUNPCyIPjjErWrHAAzTaA.NhgcKNmXXKfpwVwNNcOugMTFwdnwA(modifierKeyFlags);
			return this.CreateElementMap(actionId, axisContribution, keyCode, jtbGowdaNUNPCyIPjjErWrHAAzTaA.bGqjcqheUCHzmPcbCsHcuHVdHHqf, jtbGowdaNUNPCyIPjjErWrHAAzTaA.YbYThfqfbkrBzaJszTExVlZyeQTX, jtbGowdaNUNPCyIPjjErWrHAAzTaA.cxweUvBJHITokqtSfYcMCYEIjwcD, out result);
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x000549AC File Offset: 0x00052BAC
		public bool CreateElementMap(int actionId, Pole axisContribution, int elementIdentifierId, ControllerElementType elementType, AxisRange axisRange, bool invert)
		{
			ActionElementMap actionElementMap;
			return this.CreateElementMap(actionId, axisContribution, elementIdentifierId, elementType, axisRange, invert, out actionElementMap);
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x000549CC File Offset: 0x00052BCC
		public virtual bool CreateElementMap(int actionId, Pole axisContribution, int elementIdentifierId, ControllerElementType elementType, AxisRange axisRange, bool invert, out ActionElementMap result)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				result = null;
				return false;
			}
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(elementType))
			{
				result = null;
				return false;
			}
			ActionElementMap actionElementMap = new ActionElementMap(actionId, elementType, elementIdentifierId, axisContribution, axisRange);
			this.BakeElementMap(actionElementMap);
			this.BJNHwkRsVQjwEQAMdnxfJzirBEGe(actionElementMap);
			result = actionElementMap;
			return true;
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x00054A28 File Offset: 0x00052C28
		public bool ReplaceElementMap(ElementAssignment elementAssignment)
		{
			ActionElementMap actionElementMap;
			return this.ReplaceElementMap(elementAssignment, out actionElementMap);
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00054A40 File Offset: 0x00052C40
		public bool ReplaceElementMap(ElementAssignment elementAssignment, out ActionElementMap result)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				result = null;
				return false;
			}
			if (this._controllerType == ControllerType.Keyboard)
			{
				return this.ReplaceElementMap(elementAssignment.elementMapId, elementAssignment.actionId, elementAssignment.axisContribution, elementAssignment.keyboardKey, elementAssignment.modifierKeyFlags, out result);
			}
			if (this._controllerType == ControllerType.Joystick || this._controllerType == ControllerType.Mouse || this._controllerType == ControllerType.Custom)
			{
				return this.ReplaceElementMap(elementAssignment.elementMapId, elementAssignment.actionId, elementAssignment.axisContribution, elementAssignment.elementIdentifierId, HlJJhrOCNRZFbalBBztYxXocpltn.wOFagOTdPKicYJKEDQMDzvMCwEDgA(elementAssignment.type), elementAssignment.axisRange, elementAssignment.invert, out result);
			}
			throw new NotImplementedException();
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00054AF4 File Offset: 0x00052CF4
		public bool ReplaceElementMap(int elementMapId, int actionId, Pole axisContribution, KeyCode keyCode, ModifierKey modifierKey1, ModifierKey modifierKey2, ModifierKey modifierKey3)
		{
			ActionElementMap actionElementMap;
			return this.ReplaceElementMap(elementMapId, actionId, axisContribution, keyCode, modifierKey1, modifierKey2, modifierKey3, out actionElementMap);
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x00054B14 File Offset: 0x00052D14
		public bool ReplaceElementMap(int elementMapId, int actionId, Pole axisContribution, KeyCode keyCode, ModifierKey modifierKey1, ModifierKey modifierKey2, ModifierKey modifierKey3, out ActionElementMap result)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				result = null;
				return false;
			}
			ActionElementMap elementMap = this.GetElementMap(elementMapId);
			if (elementMap == null)
			{
				result = null;
				return false;
			}
			if (this.cVanHqONIfCyOBDXVuFmfZHwzYFq(elementMapId) < 0)
			{
				this.DeleteElementMap(elementMapId);
				elementMap._elementType = ControllerElementType.Button;
				this.BJNHwkRsVQjwEQAMdnxfJzirBEGe(elementMap);
			}
			if (this.cVanHqONIfCyOBDXVuFmfZHwzYFq(elementMapId) < 0)
			{
				result = null;
				return false;
			}
			elementMap.XAirnyQMgVEOfKycQSuOAyFtPbzG();
			elementMap._actionId = actionId;
			elementMap._elementType = ControllerElementType.Button;
			elementMap._axisContribution = axisContribution;
			elementMap._keyboardKeyCode = (KeyboardKeyCode)keyCode;
			elementMap._modifierKey1 = modifierKey1;
			elementMap._modifierKey2 = modifierKey2;
			elementMap._modifierKey3 = modifierKey3;
			ReInput.controllers.Keyboard.KCPUtbEmKNFoZAkoxilSEpINlBaCA(this, elementMap);
			result = elementMap;
			return true;
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x00054BD4 File Offset: 0x00052DD4
		public bool ReplaceElementMap(int elementMapId, int actionId, Pole axisContribution, KeyCode keyCode, ModifierKeyFlags modifierKeyFlags)
		{
			ActionElementMap actionElementMap;
			return this.ReplaceElementMap(elementMapId, actionId, axisContribution, keyCode, modifierKeyFlags, out actionElementMap);
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x00054BF0 File Offset: 0x00052DF0
		public bool ReplaceElementMap(int elementMapId, int actionId, Pole axisContribution, KeyCode keyCode, ModifierKeyFlags modifierKeyFlags, out ActionElementMap result)
		{
			jtbGowdaNUNPCyIPjjErWrHAAzTaA jtbGowdaNUNPCyIPjjErWrHAAzTaA = jtbGowdaNUNPCyIPjjErWrHAAzTaA.NhgcKNmXXKfpwVwNNcOugMTFwdnwA(modifierKeyFlags);
			return this.ReplaceElementMap(elementMapId, actionId, axisContribution, keyCode, jtbGowdaNUNPCyIPjjErWrHAAzTaA.bGqjcqheUCHzmPcbCsHcuHVdHHqf, jtbGowdaNUNPCyIPjjErWrHAAzTaA.YbYThfqfbkrBzaJszTExVlZyeQTX, jtbGowdaNUNPCyIPjjErWrHAAzTaA.cxweUvBJHITokqtSfYcMCYEIjwcD, out result);
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00054C24 File Offset: 0x00052E24
		public bool ReplaceElementMap(int elementMapId, int actionId, Pole axisContribution, int elementIdentifierId, ControllerElementType elementType, AxisRange axisRange, bool invert)
		{
			ActionElementMap actionElementMap;
			return this.ReplaceElementMap(elementMapId, actionId, axisContribution, elementIdentifierId, elementType, axisRange, invert, out actionElementMap);
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00054C44 File Offset: 0x00052E44
		public virtual bool ReplaceElementMap(int elementMapId, int actionId, Pole axisContribution, int elementIdentifierId, ControllerElementType elementType, AxisRange axisRange, bool invert, out ActionElementMap result)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				result = null;
				return false;
			}
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(elementType))
			{
				result = null;
				return false;
			}
			ActionElementMap elementMap = this.GetElementMap(elementMapId);
			if (elementMap == null)
			{
				result = null;
				return false;
			}
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(elementMap._elementType))
			{
				this.DeleteElementMap(elementMapId);
				elementMap._elementType = ControllerElementType.Button;
				this.BJNHwkRsVQjwEQAMdnxfJzirBEGe(elementMap);
			}
			if (this.cVanHqONIfCyOBDXVuFmfZHwzYFq(elementMapId) < 0)
			{
				result = null;
				return false;
			}
			ControllerMap.NwduVKWvEnxkIdNqcaQiCKHbclxb(elementMap, actionId, axisContribution, elementIdentifierId, elementType, axisRange, invert);
			this.BakeElementMap(elementMap);
			result = elementMap;
			return true;
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x00054CE4 File Offset: 0x00052EE4
		public virtual bool DeleteElementMap(int elementMapId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			int num = this.cVanHqONIfCyOBDXVuFmfZHwzYFq(elementMapId);
			if (num < 0)
			{
				return false;
			}
			this.oulpIPTeaUfyfzIfcBFwNJQvLxwg(elementMapId, num);
			return true;
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x00019D8B File Offset: 0x00017F8B
		public virtual bool DeleteElementMapsWithAction(string actionName)
		{
			return this.DeleteElementMapsWithAction(ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false));
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x00019D9F File Offset: 0x00017F9F
		public virtual bool DeleteElementMapsWithAction(int actionId)
		{
			return this.DeleteButtonMapsWithAction(actionId);
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x00054D24 File Offset: 0x00052F24
		public virtual ActionElementMap GetElementMap(int elementMapId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			if (elementMapId < 0)
			{
				return null;
			}
			int buttonMapCount = this.buttonMapCount;
			for (int i = 0; i < buttonMapCount; i++)
			{
				if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i].HmgGGbdglhzdnCdelKEWIQOfpoRbc == elementMapId)
				{
					return this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				}
			}
			return null;
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x00019DA8 File Offset: 0x00017FA8
		public ActionElementMap[] GetElementMaps()
		{
			return this.GetElementMaps(false);
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x00054D88 File Offset: 0x00052F88
		public ActionElementMap[] GetElementMaps(bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.array;
			}
			int elementMapCount = this.elementMapCount;
			if (elementMapCount == 0)
			{
				return EmptyObjects<ActionElementMap>.array;
			}
			List<ActionElementMap> list = new List<ActionElementMap>(elementMapCount);
			foreach (ActionElementMap actionElementMap in this.AllMaps)
			{
				if (!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					list.Add(actionElementMap);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x00019DB1 File Offset: 0x00017FB1
		public int GetElementMaps(List<ActionElementMap> results)
		{
			return this.GetElementMaps(false, results);
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x00019DBB File Offset: 0x00017FBB
		public int GetElementMaps(bool skipDisabledMaps, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			results.Clear();
			return this.FQqnRkBpqvgwXRZwnsRKZiefYBoe(results, skipDisabledMaps);
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x00054E1C File Offset: 0x0005301C
		public ActionElementMap[] GetElementMapsWithAction(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.array;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.GetElementMapsWithAction(num);
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x00019DF4 File Offset: 0x00017FF4
		public ActionElementMap[] GetElementMapsWithAction(int actionId)
		{
			return this.GetElementMapsWithAction(actionId, false);
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x00054E5C File Offset: 0x0005305C
		public ActionElementMap[] GetElementMapsWithAction(string actionName, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.array;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.GetElementMapsWithAction(num, skipDisabledMaps);
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x00054EA0 File Offset: 0x000530A0
		public ActionElementMap[] GetElementMapsWithAction(int actionId, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.array;
			}
			if (actionId < 0)
			{
				return EmptyObjects<ActionElementMap>.array;
			}
			if (this.elementMapCount == 0)
			{
				return EmptyObjects<ActionElementMap>.array;
			}
			int num = 0;
			foreach (ActionElementMap actionElementMap in this.AllMaps)
			{
				if (actionElementMap._actionId == actionId && (!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
				{
					num++;
				}
			}
			if (num == 0)
			{
				return EmptyObjects<ActionElementMap>.array;
			}
			ActionElementMap[] array = new ActionElementMap[num];
			int num2 = 0;
			foreach (ActionElementMap actionElementMap2 in this.AllMaps)
			{
				if (actionElementMap2._actionId == actionId && (!skipDisabledMaps || actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg))
				{
					array[num2] = actionElementMap2;
					num2++;
				}
			}
			return array;
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x00054FA4 File Offset: 0x000531A4
		public int GetElementMapsWithAction(string actionName, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.GetElementMapsWithAction(num, results);
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x00019DFE File Offset: 0x00017FFE
		public int GetElementMapsWithAction(int actionId, List<ActionElementMap> results)
		{
			return this.GetElementMapsWithAction(actionId, false, results);
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x00054FE4 File Offset: 0x000531E4
		public int GetElementMapsWithAction(string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.GetElementMapsWithAction(num, skipDisabledMaps, results);
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x00019E09 File Offset: 0x00018009
		public int GetElementMapsWithAction(int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
		{
			return this.nDgYqhAMSneaPKKYlPYvjxsDhLvr(actionId, skipDisabledMaps, results, false);
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x00055024 File Offset: 0x00053224
		public IEnumerable<ActionElementMap> ElementMapsWithAction(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.ElementMapsWithAction(num);
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x00019E15 File Offset: 0x00018015
		public IEnumerable<ActionElementMap> ElementMapsWithAction(int actionId)
		{
			return this.ElementMapsWithAction(actionId, false);
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x00055064 File Offset: 0x00053264
		public IEnumerable<ActionElementMap> ElementMapsWithAction(string actionName, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.ElementMapsWithAction(num, skipDisabledMaps);
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x00019E1F File Offset: 0x0001801F
		public IEnumerable<ActionElementMap> ElementMapsWithAction(int actionId, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			foreach (ActionElementMap actionElementMap in this.AllMaps)
			{
				if (actionElementMap._actionId == actionId && (!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
				{
					yield return actionElementMap;
				}
			}
			IEnumerator<ActionElementMap> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x00019E3D File Offset: 0x0001803D
		public virtual ActionElementMap GetFirstElementMapWithAction(int actionId)
		{
			return this.GetFirstElementMapWithAction(actionId, false);
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x000550A8 File Offset: 0x000532A8
		public virtual ActionElementMap GetFirstElementMapWithAction(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.GetFirstElementMapWithAction(num);
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x000550E4 File Offset: 0x000532E4
		public virtual ActionElementMap GetFirstElementMapWithAction(int actionId, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			if (actionId < 0)
			{
				return null;
			}
			int buttonMapCount = this.buttonMapCount;
			for (int i = 0; i < buttonMapCount; i++)
			{
				if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i]._actionId == actionId && (!skipDisabledMaps || this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i].rxtlvrHnUnMbylxERfREDYZtKkxg))
				{
					return this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				}
			}
			return null;
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x00055160 File Offset: 0x00053360
		public ActionElementMap GetFirstElementMapWithAction(string actionName, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.GetFirstElementMapWithAction(num, skipDisabledMaps);
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x000551A0 File Offset: 0x000533A0
		public IEnumerable<ActionElementMap> ElementMapsWithElementTarget(ControllerElementTarget elementTarget, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
			}
			lmkdoADpBIptybpFoZYnzosbkFuL lmkdoADpBIptybpFoZYnzosbkFuL = lmkdoADpBIptybpFoZYnzosbkFuL.MhsqbZbPJOnvVXrSREDMULmCAAzU(elementTarget);
			IEnumerable<ActionElementMap> enumerable = this.ElementMapsWithElementTarget(lmkdoADpBIptybpFoZYnzosbkFuL, skipDisabledMaps);
			lmkdoADpBIptybpFoZYnzosbkFuL.DmyCQiKYQkNoCeRVTEuGRXSuDhIr(lmkdoADpBIptybpFoZYnzosbkFuL);
			return enumerable;
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x00019E47 File Offset: 0x00018047
		public IEnumerable<ActionElementMap> ElementMapsWithElementTarget(IControllerElementTarget elementTarget, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			using (TempListPool.TList<ActionElementMap> tlist = TempListPool.GetTList<ActionElementMap>())
			{
				List<ActionElementMap> list = tlist.list;
				bool flag;
				this.XphqCEMbOFbMrDeYgzmnDAFZglzb(elementTarget, false, -1, skipDisabledMaps, list, false, out flag);
				foreach (ActionElementMap actionElementMap in list)
				{
					yield return actionElementMap;
				}
				List<ActionElementMap>.Enumerator enumerator = default(List<ActionElementMap>.Enumerator);
			}
			TempListPool.TList<ActionElementMap> tlist = null;
			yield break;
			yield break;
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x000551E4 File Offset: 0x000533E4
		public IEnumerable<ActionElementMap> ElementMapsWithElementTarget(ControllerElementTarget elementTarget, int actionId, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
			}
			lmkdoADpBIptybpFoZYnzosbkFuL lmkdoADpBIptybpFoZYnzosbkFuL = lmkdoADpBIptybpFoZYnzosbkFuL.MhsqbZbPJOnvVXrSREDMULmCAAzU(elementTarget);
			IEnumerable<ActionElementMap> enumerable = this.ElementMapsWithElementTarget(lmkdoADpBIptybpFoZYnzosbkFuL, actionId, skipDisabledMaps);
			lmkdoADpBIptybpFoZYnzosbkFuL.DmyCQiKYQkNoCeRVTEuGRXSuDhIr(lmkdoADpBIptybpFoZYnzosbkFuL);
			return enumerable;
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x00055228 File Offset: 0x00053428
		public IEnumerable<ActionElementMap> ElementMapsWithElementTarget(ControllerElementTarget elementTarget, string actionName, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.ElementMapsWithElementTarget(elementTarget, num, skipDisabledMaps);
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x00019E65 File Offset: 0x00018065
		public IEnumerable<ActionElementMap> ElementMapsWithElementTarget(IControllerElementTarget elementTarget, int actionId, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			using (TempListPool.TList<ActionElementMap> tlist = TempListPool.GetTList<ActionElementMap>())
			{
				List<ActionElementMap> list = tlist.list;
				bool flag;
				this.XphqCEMbOFbMrDeYgzmnDAFZglzb(elementTarget, true, actionId, skipDisabledMaps, list, false, out flag);
				foreach (ActionElementMap actionElementMap in list)
				{
					yield return actionElementMap;
				}
				List<ActionElementMap>.Enumerator enumerator = default(List<ActionElementMap>.Enumerator);
			}
			TempListPool.TList<ActionElementMap> tlist = null;
			yield break;
			yield break;
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0005526C File Offset: 0x0005346C
		public IEnumerable<ActionElementMap> ElementMapsWithElementTarget(IControllerElementTarget elementTarget, string actionName, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.ElementMapsWithElementTarget(elementTarget, num, skipDisabledMaps);
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x000552B0 File Offset: 0x000534B0
		public ActionElementMap GetFirstElementMapWithElementTarget(ControllerElementTarget elementTarget, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			lmkdoADpBIptybpFoZYnzosbkFuL lmkdoADpBIptybpFoZYnzosbkFuL = lmkdoADpBIptybpFoZYnzosbkFuL.MhsqbZbPJOnvVXrSREDMULmCAAzU(elementTarget);
			ActionElementMap firstElementMapWithElementTarget = this.GetFirstElementMapWithElementTarget(lmkdoADpBIptybpFoZYnzosbkFuL, skipDisabledMaps);
			lmkdoADpBIptybpFoZYnzosbkFuL.DmyCQiKYQkNoCeRVTEuGRXSuDhIr(lmkdoADpBIptybpFoZYnzosbkFuL);
			return firstElementMapWithElementTarget;
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x000552F0 File Offset: 0x000534F0
		public ActionElementMap GetFirstElementMapWithElementTarget(IControllerElementTarget elementTarget, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			bool flag;
			return this.XiIaNFXLuWCPuWgcTKVWqbuTgWuN(elementTarget, false, -1, skipDisabledMaps, out flag);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00055324 File Offset: 0x00053524
		public ActionElementMap GetFirstElementMapWithElementTarget(ControllerElementTarget elementTarget, int actionId, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			lmkdoADpBIptybpFoZYnzosbkFuL lmkdoADpBIptybpFoZYnzosbkFuL = lmkdoADpBIptybpFoZYnzosbkFuL.MhsqbZbPJOnvVXrSREDMULmCAAzU(elementTarget);
			ActionElementMap firstElementMapWithElementTarget = this.GetFirstElementMapWithElementTarget(lmkdoADpBIptybpFoZYnzosbkFuL, actionId, skipDisabledMaps);
			lmkdoADpBIptybpFoZYnzosbkFuL.DmyCQiKYQkNoCeRVTEuGRXSuDhIr(lmkdoADpBIptybpFoZYnzosbkFuL);
			return firstElementMapWithElementTarget;
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x00055364 File Offset: 0x00053564
		public ActionElementMap GetFirstElementMapWithElementTarget(ControllerElementTarget elementTarget, string actionName, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.GetFirstElementMapWithElementTarget(elementTarget, num, skipDisabledMaps);
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x000553A4 File Offset: 0x000535A4
		public ActionElementMap GetFirstElementMapWithElementTarget(IControllerElementTarget elementTarget, int actionId, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			bool flag;
			return this.XiIaNFXLuWCPuWgcTKVWqbuTgWuN(elementTarget, true, actionId, skipDisabledMaps, out flag);
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x000553D8 File Offset: 0x000535D8
		public ActionElementMap GetFirstElementMapWithElementTarget(IControllerElementTarget elementTarget, string actionName, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.GetFirstElementMapWithElementTarget(elementTarget, num, skipDisabledMaps);
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x00055418 File Offset: 0x00053618
		public int GetElementMapsWithElementTarget(ControllerElementTarget elementTarget, bool skipDisabledMaps, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			lmkdoADpBIptybpFoZYnzosbkFuL lmkdoADpBIptybpFoZYnzosbkFuL = lmkdoADpBIptybpFoZYnzosbkFuL.MhsqbZbPJOnvVXrSREDMULmCAAzU(elementTarget);
			int elementMapsWithElementTarget = this.GetElementMapsWithElementTarget(lmkdoADpBIptybpFoZYnzosbkFuL, skipDisabledMaps, results);
			lmkdoADpBIptybpFoZYnzosbkFuL.DmyCQiKYQkNoCeRVTEuGRXSuDhIr(lmkdoADpBIptybpFoZYnzosbkFuL);
			return elementMapsWithElementTarget;
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x00055458 File Offset: 0x00053658
		public int GetElementMapsWithElementTarget(IControllerElementTarget elementTarget, bool skipDisabledMaps, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			bool flag;
			return this.XphqCEMbOFbMrDeYgzmnDAFZglzb(elementTarget, false, -1, skipDisabledMaps, results, false, out flag);
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x00055490 File Offset: 0x00053690
		public int GetElementMapsWithElementTarget(ControllerElementTarget elementTarget, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			lmkdoADpBIptybpFoZYnzosbkFuL lmkdoADpBIptybpFoZYnzosbkFuL = lmkdoADpBIptybpFoZYnzosbkFuL.MhsqbZbPJOnvVXrSREDMULmCAAzU(elementTarget);
			int elementMapsWithElementTarget = this.GetElementMapsWithElementTarget(lmkdoADpBIptybpFoZYnzosbkFuL, actionId, skipDisabledMaps, results);
			lmkdoADpBIptybpFoZYnzosbkFuL.DmyCQiKYQkNoCeRVTEuGRXSuDhIr(lmkdoADpBIptybpFoZYnzosbkFuL);
			return elementMapsWithElementTarget;
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x000554D0 File Offset: 0x000536D0
		public int GetElementMapsWithElementTarget(ControllerElementTarget elementTarget, string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.GetElementMapsWithElementTarget(elementTarget, num, skipDisabledMaps, results);
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x00055510 File Offset: 0x00053710
		public int GetElementMapsWithElementTarget(IControllerElementTarget elementTarget, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			bool flag;
			return this.XphqCEMbOFbMrDeYgzmnDAFZglzb(elementTarget, true, actionId, skipDisabledMaps, results, false, out flag);
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x00055548 File Offset: 0x00053748
		public int GetElementMapsWithElementTarget(IControllerElementTarget elementTarget, string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.GetElementMapsWithElementTarget(elementTarget, num, skipDisabledMaps, results);
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x00019E8A File Offset: 0x0001808A
		public ActionElementMap GetFirstElementMapMatch(Predicate<ActionElementMap> predicate)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			return this.HhoMnIHacFSEqzFRznrQNGGPgbyZ(predicate, false);
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00019EAF File Offset: 0x000180AF
		internal virtual ActionElementMap HhoMnIHacFSEqzFRznrQNGGPgbyZ(Predicate<ActionElementMap> A_1, bool A_2)
		{
			return this.UyZCwOorSrOiwfLxUpCcWvixwMY(A_1, A_2);
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x00019EB9 File Offset: 0x000180B9
		public int GetElementMapMatches(Predicate<ActionElementMap> predicate, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			return this.vvFEFLfZeimStnOqUPspJngBkMQDb(predicate, false, results, false);
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x00019EE0 File Offset: 0x000180E0
		internal virtual int vvFEFLfZeimStnOqUPspJngBkMQDb(Predicate<ActionElementMap> A_1, bool A_2, List<ActionElementMap> A_3, bool A_4)
		{
			return this.coWgecRLhIHBOWETDpEIVWmkfrQL(A_1, A_2, A_3, A_4);
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x00055588 File Offset: 0x00053788
		public void ForEachElementMapMatch(Predicate<ActionElementMap> predicate, Action<ActionElementMap> actionToPerform)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			if (actionToPerform == null)
			{
				throw new ArgumentNullException("actionToPerform");
			}
			int count = this.vCuvhkZFYJGtoPprGvUBifidjKhAA.Count;
			try
			{
				for (int i = 0; i < count; i++)
				{
					ActionElementMap actionElementMap = this.vCuvhkZFYJGtoPprGvUBifidjKhAA[i];
					if (predicate.Invoke(actionElementMap))
					{
						actionToPerform.Invoke(actionElementMap);
					}
				}
			}
			catch (Exception ex)
			{
				ReInput.HandleCallbackException("ControllerMap.ForEachElementMapMatch", ex);
			}
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x00019EED File Offset: 0x000180ED
		public virtual void ClearElementMaps()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Clear();
			this.vCuvhkZFYJGtoPprGvUBifidjKhAA.Clear();
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x00055620 File Offset: 0x00053820
		public int SetAllElementMapsEnabled(bool state)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			int num = 0;
			int count = this.vCuvhkZFYJGtoPprGvUBifidjKhAA.Count;
			for (int i = 0; i < count; i++)
			{
				ActionElementMap actionElementMap = this.vCuvhkZFYJGtoPprGvUBifidjKhAA[i];
				if (actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg != state)
				{
					actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg = state;
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x00055684 File Offset: 0x00053884
		public ActionElementMap GetButtonMap(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb == null || index < 0 || index >= this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Count)
			{
				return null;
			}
			return this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[index];
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x00019F1F File Offset: 0x0001811F
		public ActionElementMap[] GetButtonMaps()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.array;
			}
			return ListTools.ToArray<ActionElementMap>(this.OXqQRlZdjxEklKsdYkBcbDRMtvldb);
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x000556D4 File Offset: 0x000538D4
		public ActionElementMap[] GetButtonMaps(bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.array;
			}
			int count = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Count;
			List<ActionElementMap> list = new List<ActionElementMap>(count);
			for (int i = 0; i < count; i++)
			{
				ActionElementMap actionElementMap = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if (!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					list.Add(actionElementMap);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x00019F4B File Offset: 0x0001814B
		public int GetButtonMaps(bool skipDisabledMaps, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			return this.MmmbaSbpXhkmwndtROhzzpcPduhab(skipDisabledMaps, results, false);
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x00055744 File Offset: 0x00053944
		public ActionElementMap[] GetButtonMapsWithAction(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.array;
			}
			InputAction inputAction = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.pUPiNUtjuwTnatUqXcHdmhDkfcIDA(actionName, true);
			if (inputAction == null)
			{
				return EmptyObjects<ActionElementMap>.array;
			}
			return this.GetButtonMapsWithAction(inputAction.id);
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x00019F71 File Offset: 0x00018171
		public ActionElementMap[] GetButtonMapsWithAction(int actionId)
		{
			return this.GetButtonMapsWithAction(actionId, false);
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x00055794 File Offset: 0x00053994
		public ActionElementMap[] GetButtonMapsWithAction(string actionName, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.array;
			}
			InputAction inputAction = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.pUPiNUtjuwTnatUqXcHdmhDkfcIDA(actionName, true);
			if (inputAction == null)
			{
				return EmptyObjects<ActionElementMap>.array;
			}
			return this.GetButtonMapsWithAction(inputAction.id, skipDisabledMaps);
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x000557E4 File Offset: 0x000539E4
		public ActionElementMap[] GetButtonMapsWithAction(int actionId, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.array;
			}
			int buttonMapCount = this.buttonMapCount;
			if (buttonMapCount == 0)
			{
				return EmptyObjects<ActionElementMap>.array;
			}
			int num = 0;
			for (int i = 0; i < buttonMapCount; i++)
			{
				ActionElementMap actionElementMap = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if (actionElementMap._actionId == actionId && (!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
				{
					num++;
				}
			}
			if (num == 0)
			{
				return EmptyObjects<ActionElementMap>.array;
			}
			ActionElementMap[] array = new ActionElementMap[num];
			int num2 = 0;
			for (int j = 0; j < buttonMapCount; j++)
			{
				ActionElementMap actionElementMap2 = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[j];
				if (actionElementMap2._actionId == actionId && (!skipDisabledMaps || actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg))
				{
					array[num2] = actionElementMap2;
					num2++;
				}
			}
			return array;
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x000558AC File Offset: 0x00053AAC
		public int GetButtonMapsWithAction(string actionName, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			InputAction inputAction = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.pUPiNUtjuwTnatUqXcHdmhDkfcIDA(actionName, true);
			if (inputAction == null)
			{
				ListTools.TryClear<ActionElementMap>(results);
				return 0;
			}
			return this.GetButtonMapsWithAction(inputAction.id, results);
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x00019F7B File Offset: 0x0001817B
		public int GetButtonMapsWithAction(int actionId, List<ActionElementMap> results)
		{
			return this.GetButtonMapsWithAction(actionId, false, results);
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x000558FC File Offset: 0x00053AFC
		public int GetButtonMapsWithAction(string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			InputAction inputAction = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.pUPiNUtjuwTnatUqXcHdmhDkfcIDA(actionName, true);
			if (inputAction == null)
			{
				ListTools.TryClear<ActionElementMap>(results);
				return 0;
			}
			return this.GetButtonMapsWithAction(inputAction.id, skipDisabledMaps, results);
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x00019F86 File Offset: 0x00018186
		public int GetButtonMapsWithAction(int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			return this.OMCGHTyAEtExLxjvCRgxrpPCbCYb(actionId, skipDisabledMaps, results, false);
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x00019FAD File Offset: 0x000181AD
		public IEnumerable<ActionElementMap> ButtonMapsWithAction(int actionId)
		{
			return this.ButtonMapsWithAction(actionId, false);
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0005594C File Offset: 0x00053B4C
		public IEnumerable<ActionElementMap> ButtonMapsWithAction(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.ButtonMapsWithAction(num);
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x00019FB7 File Offset: 0x000181B7
		public IEnumerable<ActionElementMap> ButtonMapsWithAction(int actionId, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			if (actionId < 0)
			{
				yield break;
			}
			IList<ActionElementMap> buttonMaps = this.ButtonMaps;
			int buttonMapCount = this.buttonMapCount;
			int num;
			for (int i = 0; i < buttonMapCount; i = num + 1)
			{
				ActionElementMap actionElementMap = buttonMaps[i];
				if (actionElementMap._actionId == actionId && (!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
				{
					yield return actionElementMap;
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x0005598C File Offset: 0x00053B8C
		public IEnumerable<ActionElementMap> ButtonMapsWithAction(string actionName, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.ButtonMapsWithAction(num, skipDisabledMaps);
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x00019FD5 File Offset: 0x000181D5
		public ActionElementMap GetFirstButtonMapWithAction(int actionId)
		{
			return this.GetFirstButtonMapWithAction(actionId, false);
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x000559D0 File Offset: 0x00053BD0
		public ActionElementMap GetFirstButtonMapWithAction(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.GetFirstButtonMapWithAction(num);
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x00055A0C File Offset: 0x00053C0C
		public ActionElementMap GetFirstButtonMapWithAction(int actionId, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			if (actionId < 0)
			{
				return null;
			}
			IList<ActionElementMap> buttonMaps = this.ButtonMaps;
			int buttonMapCount = this.buttonMapCount;
			for (int i = 0; i < buttonMapCount; i++)
			{
				ActionElementMap actionElementMap = buttonMaps[i];
				if (actionElementMap._actionId == actionId && (!skipDisabledMaps || actionElementMap.enabled))
				{
					return actionElementMap;
				}
			}
			return null;
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x00055A74 File Offset: 0x00053C74
		public ActionElementMap GetFirstButtonMapWithAction(string actionName, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.GetFirstButtonMapWithAction(num, skipDisabledMaps);
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x00019FDF File Offset: 0x000181DF
		public ActionElementMap GetFirstButtonMapMatch(Predicate<ActionElementMap> predicate)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			return this.UyZCwOorSrOiwfLxUpCcWvixwMY(predicate, false);
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x00055AB4 File Offset: 0x00053CB4
		internal ActionElementMap UyZCwOorSrOiwfLxUpCcWvixwMY(Predicate<ActionElementMap> A_1, bool A_2)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			if (A_1 == null)
			{
				throw new ArgumentNullException("predicate");
			}
			IList<ActionElementMap> buttonMaps = this.ButtonMaps;
			int buttonMapCount = this.buttonMapCount;
			try
			{
				for (int i = 0; i < buttonMapCount; i++)
				{
					ActionElementMap actionElementMap = buttonMaps[i];
					if ((!A_2 || actionElementMap.enabled) && A_1.Invoke(actionElementMap))
					{
						return actionElementMap;
					}
				}
			}
			catch (Exception ex)
			{
				ReInput.HandleCallbackException("ControllerMap.GetFirstButtonMapMatch", ex);
			}
			return null;
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x0001A004 File Offset: 0x00018204
		public int GetButtonMapMatches(Predicate<ActionElementMap> predicate, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			return this.coWgecRLhIHBOWETDpEIVWmkfrQL(predicate, false, results, false);
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x00055B4C File Offset: 0x00053D4C
		internal int coWgecRLhIHBOWETDpEIVWmkfrQL(Predicate<ActionElementMap> A_1, bool A_2, List<ActionElementMap> A_3, bool A_4)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("predicate");
			}
			if (A_3 == null)
			{
				throw new ArgumentNullException("results");
			}
			int num = 0;
			if (!A_4)
			{
				A_3.Clear();
			}
			else
			{
				num = A_3.Count;
			}
			IList<ActionElementMap> buttonMaps = this.ButtonMaps;
			int buttonMapCount = this.buttonMapCount;
			try
			{
				for (int i = 0; i < buttonMapCount; i++)
				{
					ActionElementMap actionElementMap = buttonMaps[i];
					if ((!A_2 || actionElementMap.enabled) && A_1.Invoke(actionElementMap))
					{
						A_3.Add(actionElementMap);
					}
				}
			}
			catch (Exception ex)
			{
				ReInput.HandleCallbackException("ControllerMap.GetButtonMapMatches", ex);
			}
			return A_3.Count - num;
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x00055BF8 File Offset: 0x00053DF8
		public void ForEachButtonMapMatch(Predicate<ActionElementMap> predicate, Action<ActionElementMap> actionToPerform)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			if (actionToPerform == null)
			{
				throw new ArgumentNullException("actionToPerform");
			}
			int count = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Count;
			try
			{
				for (int i = 0; i < count; i++)
				{
					ActionElementMap actionElementMap = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
					if (predicate.Invoke(actionElementMap))
					{
						actionToPerform.Invoke(actionElementMap);
					}
				}
			}
			catch (Exception ex)
			{
				ReInput.HandleCallbackException("ControllerMap.GetButtonMapMatches", ex);
			}
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x0001A02B File Offset: 0x0001822B
		public bool DeleteButtonMapsWithAction(string actionName)
		{
			return this.DeleteButtonMapsWithAction(ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false));
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x00055C90 File Offset: 0x00053E90
		public bool DeleteButtonMapsWithAction(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (actionId < 0)
			{
				return false;
			}
			int buttonMapCount = this.buttonMapCount;
			if (buttonMapCount == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = buttonMapCount - 1; i >= 0; i--)
			{
				ActionElementMap actionElementMap = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if (actionElementMap != null && actionElementMap._actionId == actionId)
				{
					this.oulpIPTeaUfyfzIfcBFwNJQvLxwg(actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc, i);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x00055D04 File Offset: 0x00053F04
		public int SetAllButtonMapsEnabled(bool state)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			int num = 0;
			int count = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Count;
			for (int i = 0; i < count; i++)
			{
				ActionElementMap actionElementMap = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if (actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg != state)
				{
					actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg = state;
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x0001A03F File Offset: 0x0001823F
		public bool DoesElementAssignmentConflict(ControllerMap controllerMap)
		{
			return this.DoesElementAssignmentConflict(controllerMap, false);
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x0001A049 File Offset: 0x00018249
		public bool DoesElementAssignmentConflict(ActionElementMap actionElementMap)
		{
			return this.DoesElementAssignmentConflict(actionElementMap, false);
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x0001A053 File Offset: 0x00018253
		public bool DoesElementAssignmentConflict(ElementAssignmentConflictCheck conflictCheck)
		{
			return this.DoesElementAssignmentConflict(conflictCheck, false);
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x00055D68 File Offset: 0x00053F68
		public virtual bool DoesElementAssignmentConflict(ControllerMap controllerMap, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (controllerMap == null)
			{
				return false;
			}
			if (skipDisabledMaps && (!this._enabled || !controllerMap._enabled))
			{
				return false;
			}
			if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb == null)
			{
				return false;
			}
			IList<ActionElementMap> buttonMaps = controllerMap.ButtonMaps;
			if (buttonMaps == null)
			{
				return false;
			}
			int buttonMapCount = this.buttonMapCount;
			int count = buttonMaps.Count;
			for (int i = 0; i < buttonMapCount; i++)
			{
				ActionElementMap actionElementMap = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if (!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					for (int j = 0; j < count; j++)
					{
						ActionElementMap actionElementMap2 = buttonMaps[j];
						if ((!skipDisabledMaps || actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap != actionElementMap2 && actionElementMap.CheckForAssignmentConflict(actionElementMap2))
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x00055E30 File Offset: 0x00054030
		public virtual bool DoesElementAssignmentConflict(ActionElementMap actionElementMap, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (actionElementMap == null || this.OXqQRlZdjxEklKsdYkBcbDRMtvldb == null)
			{
				return false;
			}
			if (skipDisabledMaps && (!this._enabled || !actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
			{
				return false;
			}
			for (int i = 0; i < this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Count; i++)
			{
				ActionElementMap actionElementMap2 = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if ((!skipDisabledMaps || actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap2 != actionElementMap && actionElementMap2.CheckForAssignmentConflict(actionElementMap))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x00055EB8 File Offset: 0x000540B8
		public virtual bool DoesElementAssignmentConflict(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb == null)
			{
				return false;
			}
			if (skipDisabledMaps && !this._enabled)
			{
				return false;
			}
			if (conflictCheck.elementAssignmentType != ElementAssignmentType.Button && conflictCheck.elementAssignmentType != ElementAssignmentType.KeyboardKey)
			{
				return false;
			}
			ElementAssignment elementAssignment = conflictCheck.ToElementAssignment();
			for (int i = 0; i < this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Count; i++)
			{
				ActionElementMap actionElementMap = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if ((!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc != conflictCheck.elementMapId && actionElementMap.CheckForAssignmentConflict(elementAssignment))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0001A05D File Offset: 0x0001825D
		public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ControllerMap controllerMap)
		{
			return this.ElementAssignmentConflicts(controllerMap, false);
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0001A067 File Offset: 0x00018267
		public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ActionElementMap actionElementMap)
		{
			return this.ElementAssignmentConflicts(actionElementMap, false);
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0001A071 File Offset: 0x00018271
		public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck)
		{
			return this.ElementAssignmentConflicts(conflictCheck, false);
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0001A07B File Offset: 0x0001827B
		public virtual IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ControllerMap controllerMap, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			if (controllerMap == null || this.OXqQRlZdjxEklKsdYkBcbDRMtvldb == null)
			{
				yield break;
			}
			if (skipDisabledMaps && (!this._enabled || !controllerMap._enabled))
			{
				yield break;
			}
			IList<ActionElementMap> buttonMaps = controllerMap.ButtonMaps;
			if (buttonMaps == null)
			{
				yield break;
			}
			int count = buttonMaps.Count;
			int num;
			for (int i = 0; i < this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Count; i = num + 1)
			{
				ActionElementMap actionElementMap = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if (!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					for (int j = 0; j < count; j = num + 1)
					{
						ActionElementMap actionElementMap2 = buttonMaps[j];
						if ((!skipDisabledMaps || actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap.CheckForAssignmentConflict(actionElementMap2))
						{
							yield return new ElementAssignmentConflictInfo(true, ReInput.mapping.GetMapCategory(this._categoryId).userAssignable, -1, this._controllerType, this._controllerId, this._id, actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionElementMap._actionId, actionElementMap._elementType, actionElementMap._elementIdentifierId, actionElementMap.keyCode, actionElementMap.modifierKeyFlags);
						}
						num = j;
					}
					actionElementMap = null;
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0001A099 File Offset: 0x00018299
		public virtual IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ActionElementMap actionElementMap, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			if (actionElementMap == null || this.OXqQRlZdjxEklKsdYkBcbDRMtvldb == null)
			{
				yield break;
			}
			if (skipDisabledMaps && (!this._enabled || !actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
			{
				yield break;
			}
			int num;
			for (int i = 0; i < this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Count; i = num + 1)
			{
				ActionElementMap actionElementMap2 = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if ((!skipDisabledMaps || actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap2.CheckForAssignmentConflict(actionElementMap))
				{
					yield return new ElementAssignmentConflictInfo(true, ReInput.mapping.GetMapCategory(this._categoryId).userAssignable, -1, this._controllerType, this._controllerId, this._id, actionElementMap2.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionElementMap2._actionId, actionElementMap2._elementType, actionElementMap2._elementIdentifierId, actionElementMap2.keyCode, actionElementMap2.modifierKeyFlags);
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0001A0B7 File Offset: 0x000182B7
		public virtual IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			if (skipDisabledMaps && !this._enabled)
			{
				yield break;
			}
			if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb == null)
			{
				yield break;
			}
			ElementAssignment elementAssignment = conflictCheck.ToElementAssignment();
			int num;
			for (int i = 0; i < this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Count; i = num + 1)
			{
				ActionElementMap actionElementMap = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if ((!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc != conflictCheck.elementMapId && actionElementMap.CheckForAssignmentConflict(elementAssignment))
				{
					yield return new ElementAssignmentConflictInfo(true, ReInput.mapping.GetMapCategory(this._categoryId).userAssignable, -1, this._controllerType, this._controllerId, this._id, actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionElementMap._actionId, actionElementMap._elementType, actionElementMap._elementIdentifierId, actionElementMap.keyCode, actionElementMap.modifierKeyFlags);
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x0001A0D5 File Offset: 0x000182D5
		public int RemoveElementAssignmentConflicts(ControllerMap controllerMap)
		{
			return this.RemoveElementAssignmentConflicts(controllerMap, false);
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0001A0DF File Offset: 0x000182DF
		public int RemoveElementAssignmentConflicts(ActionElementMap actionElementMap)
		{
			return this.RemoveElementAssignmentConflicts(actionElementMap, false);
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0001A0E9 File Offset: 0x000182E9
		public int RemoveElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck)
		{
			return this.RemoveElementAssignmentConflicts(conflictCheck, false);
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x00055F60 File Offset: 0x00054160
		public virtual int RemoveElementAssignmentConflicts(ControllerMap controllerMap, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			if (controllerMap == null)
			{
				return 0;
			}
			if (skipDisabledMaps && (!this._enabled || !controllerMap._enabled))
			{
				return 0;
			}
			int num = 0;
			if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb == null)
			{
				return num;
			}
			IList<ActionElementMap> oxqQRlZdjxEklKsdYkBcbDRMtvldb = controllerMap.OXqQRlZdjxEklKsdYkBcbDRMtvldb;
			if (oxqQRlZdjxEklKsdYkBcbDRMtvldb == null)
			{
				return num;
			}
			InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(this._categoryId);
			if (mapCategory != null && !mapCategory.userAssignable)
			{
				return num;
			}
			int buttonMapCount = this.buttonMapCount;
			int count = oxqQRlZdjxEklKsdYkBcbDRMtvldb.Count;
			for (int i = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Count - 1; i >= 0; i--)
			{
				ActionElementMap actionElementMap = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if (!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					for (int j = 0; j < count; j++)
					{
						if ((!skipDisabledMaps || oxqQRlZdjxEklKsdYkBcbDRMtvldb[j].rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap.CheckForAssignmentConflict(oxqQRlZdjxEklKsdYkBcbDRMtvldb[j]))
						{
							this.oulpIPTeaUfyfzIfcBFwNJQvLxwg(actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc, i);
							num++;
							break;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x00056068 File Offset: 0x00054268
		public virtual int RemoveElementAssignmentConflicts(ActionElementMap actionElementMap, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			if (actionElementMap == null)
			{
				return 0;
			}
			if (skipDisabledMaps && (!this._enabled || !actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
			{
				return 0;
			}
			int num = 0;
			InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(this._categoryId);
			if (mapCategory == null)
			{
				return num;
			}
			if (!mapCategory.userAssignable)
			{
				return num;
			}
			if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb == null)
			{
				return num;
			}
			for (int i = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Count - 1; i >= 0; i--)
			{
				ActionElementMap actionElementMap2 = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if ((!skipDisabledMaps || actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap2.CheckForAssignmentConflict(actionElementMap))
				{
					this.oulpIPTeaUfyfzIfcBFwNJQvLxwg(actionElementMap2.HmgGGbdglhzdnCdelKEWIQOfpoRbc, i);
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x00056124 File Offset: 0x00054324
		public virtual int RemoveElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			if (skipDisabledMaps && !this._enabled)
			{
				return 0;
			}
			if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb == null)
			{
				return 0;
			}
			if (conflictCheck.elementAssignmentType != ElementAssignmentType.Button && conflictCheck.elementAssignmentType != ElementAssignmentType.KeyboardKey)
			{
				return 0;
			}
			InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(this._categoryId);
			if (mapCategory == null)
			{
				return 0;
			}
			if (!mapCategory.userAssignable)
			{
				return 0;
			}
			ElementAssignment elementAssignment = conflictCheck.ToElementAssignment();
			int num = 0;
			for (int i = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Count - 1; i >= 0; i--)
			{
				ActionElementMap actionElementMap = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if ((!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc != conflictCheck.elementMapId && actionElementMap.CheckForAssignmentConflict(elementAssignment))
				{
					this.oulpIPTeaUfyfzIfcBFwNJQvLxwg(actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc, i);
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x0001A0F3 File Offset: 0x000182F3
		public int DisableElementAssignmentConflicts(ControllerMap controllerMap)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			return this.gevypJiMULcqIcrLjEOYLkLusqcbA(controllerMap, false, null, false);
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0001A11A File Offset: 0x0001831A
		public int DisableElementAssignmentConflicts(ActionElementMap actionElementMap)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			return this.gevypJiMULcqIcrLjEOYLkLusqcbA(actionElementMap, false, null, false);
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0001A141 File Offset: 0x00018341
		public int DisableElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			return this.gevypJiMULcqIcrLjEOYLkLusqcbA(conflictCheck, false, null, false);
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0001A168 File Offset: 0x00018368
		public int DisableElementAssignmentConflicts(ControllerMap controllerMap, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			return this.gevypJiMULcqIcrLjEOYLkLusqcbA(controllerMap, skipDisabledMaps, null, false);
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x0001A18F File Offset: 0x0001838F
		public int DisableElementAssignmentConflicts(ActionElementMap actionElementMap, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			return this.gevypJiMULcqIcrLjEOYLkLusqcbA(actionElementMap, skipDisabledMaps, null, false);
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x0001A1B6 File Offset: 0x000183B6
		public int DisableElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			return this.gevypJiMULcqIcrLjEOYLkLusqcbA(conflictCheck, skipDisabledMaps, null, false);
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x00056204 File Offset: 0x00054404
		internal virtual int gevypJiMULcqIcrLjEOYLkLusqcbA(ControllerMap A_1, bool A_2, List<ActionElementMap> A_3, bool A_4)
		{
			if (A_3 != null && !A_4)
			{
				A_3.Clear();
			}
			if (A_1 == null)
			{
				return 0;
			}
			if (A_2 && (!this._enabled || !A_1._enabled))
			{
				return 0;
			}
			int num = 0;
			if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb == null)
			{
				return num;
			}
			IList<ActionElementMap> oxqQRlZdjxEklKsdYkBcbDRMtvldb = A_1.OXqQRlZdjxEklKsdYkBcbDRMtvldb;
			if (oxqQRlZdjxEklKsdYkBcbDRMtvldb == null)
			{
				return num;
			}
			InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(this._categoryId);
			if (mapCategory != null && !mapCategory.userAssignable)
			{
				return num;
			}
			int buttonMapCount = this.buttonMapCount;
			int count = oxqQRlZdjxEklKsdYkBcbDRMtvldb.Count;
			for (int i = 0; i < buttonMapCount; i++)
			{
				ActionElementMap actionElementMap = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if (actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					for (int j = 0; j < count; j++)
					{
						ActionElementMap actionElementMap2 = oxqQRlZdjxEklKsdYkBcbDRMtvldb[j];
						if ((!A_2 || actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap.CheckForAssignmentConflict(actionElementMap2))
						{
							actionElementMap.enabled = false;
							if (A_3 != null)
							{
								A_3.Add(actionElementMap);
							}
							num++;
							break;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x000562F4 File Offset: 0x000544F4
		internal virtual int gevypJiMULcqIcrLjEOYLkLusqcbA(ActionElementMap A_1, bool A_2, List<ActionElementMap> A_3, bool A_4)
		{
			if (A_3 != null && !A_4)
			{
				A_3.Clear();
			}
			if (A_1 == null)
			{
				return 0;
			}
			if (A_2 && (!this._enabled || !A_1.rxtlvrHnUnMbylxERfREDYZtKkxg))
			{
				return 0;
			}
			int num = 0;
			if (A_1.elementIdentifierId < 0)
			{
				return num;
			}
			InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(this._categoryId);
			if (mapCategory == null)
			{
				return num;
			}
			if (!mapCategory.userAssignable)
			{
				return num;
			}
			int buttonMapCount = this.buttonMapCount;
			for (int i = 0; i < buttonMapCount; i++)
			{
				ActionElementMap actionElementMap = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if (actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg && A_1.CheckForAssignmentConflict(actionElementMap))
				{
					actionElementMap.enabled = false;
					if (A_3 != null)
					{
						A_3.Add(actionElementMap);
					}
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x000563A4 File Offset: 0x000545A4
		internal virtual int gevypJiMULcqIcrLjEOYLkLusqcbA(ElementAssignmentConflictCheck A_1, bool A_2, List<ActionElementMap> A_3, bool A_4)
		{
			if (A_3 != null && !A_4)
			{
				A_3.Clear();
			}
			if (A_2 && !this._enabled)
			{
				return 0;
			}
			if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb == null)
			{
				return 0;
			}
			if (A_1.elementAssignmentType != ElementAssignmentType.Button && A_1.elementAssignmentType != ElementAssignmentType.KeyboardKey)
			{
				return 0;
			}
			InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(this._categoryId);
			if (mapCategory == null)
			{
				return 0;
			}
			if (!mapCategory.userAssignable)
			{
				return 0;
			}
			ElementAssignment elementAssignment = A_1.ToElementAssignment();
			int num = 0;
			int buttonMapCount = this.buttonMapCount;
			for (int i = 0; i < buttonMapCount; i++)
			{
				ActionElementMap actionElementMap = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if (actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg && actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc != A_1.elementMapId && actionElementMap.CheckForAssignmentConflict(elementAssignment))
				{
					actionElementMap.enabled = false;
					if (A_3 != null)
					{
						A_3.Add(actionElementMap);
					}
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0001A1DD File Offset: 0x000183DD
		public int ForEachElementAssignmentConflict(ControllerMap controllerMap, Action<ActionElementMap> actionToPerform)
		{
			return this.ForEachElementAssignmentConflict(controllerMap, actionToPerform, false);
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0001A1E8 File Offset: 0x000183E8
		public int ForEachElementAssignmentConflict(ActionElementMap actionElementMap, Action<ActionElementMap> actionToPerform)
		{
			return this.ForEachElementAssignmentConflict(actionElementMap, actionToPerform, false);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0001A1F3 File Offset: 0x000183F3
		public int ForEachElementAssignmentConflict(ElementAssignmentConflictCheck conflictCheck, Action<ActionElementMap> actionToPerform)
		{
			return this.ForEachElementAssignmentConflict(conflictCheck, actionToPerform, false);
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x00056478 File Offset: 0x00054678
		public int ForEachElementAssignmentConflict(ControllerMap controllerMap, Action<ActionElementMap> actionToPerform, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			if (actionToPerform == null)
			{
				throw new ArgumentNullException("actionToPerform");
			}
			if (controllerMap == null)
			{
				return 0;
			}
			if (skipDisabledMaps && (!this._enabled || !controllerMap._enabled))
			{
				return 0;
			}
			int num = 0;
			if (this.vCuvhkZFYJGtoPprGvUBifidjKhAA == null)
			{
				return num;
			}
			IList<ActionElementMap> list = controllerMap.vCuvhkZFYJGtoPprGvUBifidjKhAA;
			if (list == null)
			{
				return num;
			}
			InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(this._categoryId);
			if (mapCategory != null && !mapCategory.userAssignable)
			{
				return num;
			}
			int count = list.Count;
			for (int i = this.vCuvhkZFYJGtoPprGvUBifidjKhAA.Count - 1; i >= 0; i--)
			{
				ActionElementMap actionElementMap = this.vCuvhkZFYJGtoPprGvUBifidjKhAA[i];
				if (!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					for (int j = 0; j < count; j++)
					{
						if ((!skipDisabledMaps || list[j].rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap.CheckForAssignmentConflict(list[j]))
						{
							try
							{
								actionToPerform.Invoke(actionElementMap);
							}
							catch (Exception ex)
							{
								ReInput.HandleCallbackException("ControllerMap.ForEachElementAssignmentConflict", ex);
								return num;
							}
							num++;
							break;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x000565A8 File Offset: 0x000547A8
		public int ForEachElementAssignmentConflict(ActionElementMap actionElementMap, Action<ActionElementMap> actionToPerform, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			if (actionToPerform == null)
			{
				throw new ArgumentNullException("actionToPerform");
			}
			if (actionElementMap == null)
			{
				return 0;
			}
			if (skipDisabledMaps && (!this._enabled || !actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
			{
				return 0;
			}
			int num = 0;
			InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(this._categoryId);
			if (mapCategory == null)
			{
				return num;
			}
			if (!mapCategory.userAssignable)
			{
				return num;
			}
			if (this.vCuvhkZFYJGtoPprGvUBifidjKhAA == null)
			{
				return num;
			}
			for (int i = this.vCuvhkZFYJGtoPprGvUBifidjKhAA.Count - 1; i >= 0; i--)
			{
				ActionElementMap actionElementMap2 = this.vCuvhkZFYJGtoPprGvUBifidjKhAA[i];
				if ((!skipDisabledMaps || actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap2.CheckForAssignmentConflict(actionElementMap))
				{
					try
					{
						actionToPerform.Invoke(actionElementMap2);
					}
					catch (Exception ex)
					{
						ReInput.HandleCallbackException("ControllerMap.ForEachElementAssignmentConflict", ex);
						return num;
					}
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x00056694 File Offset: 0x00054894
		public int ForEachElementAssignmentConflict(ElementAssignmentConflictCheck conflictCheck, Action<ActionElementMap> actionToPerform, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			if (actionToPerform == null)
			{
				throw new ArgumentNullException("actionToPerform");
			}
			if (skipDisabledMaps && !this._enabled)
			{
				return 0;
			}
			if (this.vCuvhkZFYJGtoPprGvUBifidjKhAA == null)
			{
				return 0;
			}
			if (conflictCheck.elementAssignmentType != ElementAssignmentType.Button && conflictCheck.elementAssignmentType != ElementAssignmentType.KeyboardKey)
			{
				return 0;
			}
			InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(this._categoryId);
			if (mapCategory == null)
			{
				return 0;
			}
			if (!mapCategory.userAssignable)
			{
				return 0;
			}
			ElementAssignment elementAssignment = conflictCheck.ToElementAssignment();
			int num = 0;
			for (int i = this.vCuvhkZFYJGtoPprGvUBifidjKhAA.Count - 1; i >= 0; i--)
			{
				ActionElementMap actionElementMap = this.vCuvhkZFYJGtoPprGvUBifidjKhAA[i];
				if ((!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc != conflictCheck.elementMapId && actionElementMap.CheckForAssignmentConflict(elementAssignment))
				{
					try
					{
						actionToPerform.Invoke(actionElementMap);
					}
					catch (Exception ex)
					{
						ReInput.HandleCallbackException("ControllerMap.ForEachElementAssignmentConflict", ex);
						return num;
					}
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x000567A4 File Offset: 0x000549A4
		public string[] GetButtonNames()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<string>.array;
			}
			int buttonMapCount = this.buttonMapCount;
			if (buttonMapCount == 0)
			{
				return new string[0];
			}
			string[] array = new string[buttonMapCount];
			for (int i = 0; i < buttonMapCount; i++)
			{
				array[i] = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i].elementIdentifierName;
			}
			return array;
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0005680C File Offset: 0x00054A0C
		public string ToXmlString()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return string.Empty;
			}
			string text;
			try
			{
				text = this.OJELLTcbTjFhSTQFZfrZDCWoifPjb().ToXmlString(true);
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Error writing " + base.GetType().Name + " to XML. " + ex.Message);
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x00056888 File Offset: 0x00054A88
		public string ToJsonString()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return string.Empty;
			}
			string text;
			try
			{
				text = this.OJELLTcbTjFhSTQFZfrZDCWoifPjb().ToJsonString();
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Error writing " + base.GetType().Name + " to JSON. " + ex.Message);
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x00056904 File Offset: 0x00054B04
		public ControllerTemplateMap ToControllerTemplateMap(Guid templateTypeGuid)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			if (this.controller == null)
			{
				Logger.LogError("The Controller Map is not associated with a Controller. This method can only be used with a Controller Map that is associated with a Controller.", true);
				return null;
			}
			IControllerTemplate controllerTemplate = this.controller.GetTemplate(templateTypeGuid) ?? (this.controller.GetTemplate(templateTypeGuid) as ControllerTemplate);
			if (controllerTemplate == null)
			{
				HardwareJoystickTemplateMap hardwareJoystickTemplateMap = ReInput.muWCAADyPffHUIngHEVmmivkDQNbb(templateTypeGuid);
				string text = ((hardwareJoystickTemplateMap != null) ? hardwareJoystickTemplateMap.ClassName : templateTypeGuid.ToString());
				Logger.LogError("The Controller does not implement " + text + ".", true);
				return null;
			}
			return ControllerTemplateMap.QFmfaxKsHrQkVjcUrJWGzYctUNlj(controllerTemplate, this);
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x0001A1FE File Offset: 0x000183FE
		public ControllerTemplateMap ToControllerTemplateMap<T>() where T : class
		{
			return this.ToControllerTemplateMap(typeof(T));
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x000569AC File Offset: 0x00054BAC
		public ControllerTemplateMap ToControllerTemplateMap(Type templateInterfaceType)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			if (templateInterfaceType == null)
			{
				throw new ArgumentNullException("templateInterfaceType");
			}
			if (this.controller == null)
			{
				Logger.LogError("The Controller Map is not associated with a Controller. This method can only be used with a Controller Map that is associated with a Controller.", true);
				return null;
			}
			IControllerTemplate controllerTemplate = this.controller.GetTemplate(templateInterfaceType) ?? (this.controller.GetTemplate(templateInterfaceType) as ControllerTemplate);
			if (controllerTemplate == null)
			{
				Logger.LogError("The Controller does not implement " + templateInterfaceType.Name + ".", true);
				return null;
			}
			return ControllerTemplateMap.QFmfaxKsHrQkVjcUrJWGzYctUNlj(controllerTemplate, this);
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x0001A210 File Offset: 0x00018410
		private ControllerTemplateMap oxEktxtkEEEQGuvHEjCsPqLcBfuO(IControllerTemplate A_1)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			if (A_1 == null)
			{
				throw new ArgumentNullException("controllerTemplate");
			}
			return ControllerTemplateMap.QFmfaxKsHrQkVjcUrJWGzYctUNlj(A_1, this);
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000B6F RID: 2927 RVA: 0x0001A242 File Offset: 0x00018442
		internal AList<ActionElementMap> lTilxJeikQpexWaOkiMyZsCwvQsv
		{
			get
			{
				return this.OXqQRlZdjxEklKsdYkBcbDRMtvldb;
			}
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0001A24A File Offset: 0x0001844A
		internal virtual bool keyVcwaaUbFEQGpgSepEkWTAQRXjA(ActionElementMap A_1)
		{
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(A_1._elementType))
			{
				return false;
			}
			this.BJNHwkRsVQjwEQAMdnxfJzirBEGe(A_1);
			return true;
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x00056A40 File Offset: 0x00054C40
		internal virtual int FQqnRkBpqvgwXRZwnsRKZiefYBoe(List<ActionElementMap> A_1, bool A_2)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("results");
			}
			int count = A_1.Count;
			int count2 = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Count;
			for (int i = 0; i < count2; i++)
			{
				if (!A_2 || this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i].rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					A_1.Add(this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i]);
				}
			}
			return A_1.Count - count;
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x00056AAC File Offset: 0x00054CAC
		internal virtual ActionElementMap acRrmgIWFZfKpXPeDDuwrwmeiioH(int A_1, int A_2, ControllerElementType A_3)
		{
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(A_3))
			{
				return null;
			}
			int num = this.otDGvtIhloImvPxvUPVHafjBFKsGA(A_1, A_2, A_3);
			if (num < 0)
			{
				return null;
			}
			return this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[num];
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x00056AE0 File Offset: 0x00054CE0
		internal virtual int PxblpLjaejFcitHavLOFnjcZfrkn(int A_1, List<ActionElementMap> A_2, bool A_3)
		{
			if (A_2 == null)
			{
				throw new ArgumentNullException("results");
			}
			int num = 0;
			if (!A_3)
			{
				A_2.Clear();
			}
			else
			{
				num = A_2.Count;
			}
			if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb == null)
			{
				return 0;
			}
			int buttonMapCount = this.buttonMapCount;
			for (int i = 0; i < buttonMapCount; i++)
			{
				if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i]._elementIdentifierId == A_1)
				{
					A_2.Add(this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i]);
				}
			}
			return A_2.Count - num;
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x00056B5C File Offset: 0x00054D5C
		internal virtual bool FfRRLWELEthhFeaejToIcNruvrLI(int A_1, int A_2, ControllerElementType A_3)
		{
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(A_3))
			{
				return false;
			}
			int buttonMapCount = this.buttonMapCount;
			for (int i = 0; i < buttonMapCount; i++)
			{
				if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i]._elementIdentifierId == A_1 && this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i]._actionId == A_2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x00056BB4 File Offset: 0x00054DB4
		internal virtual int otDGvtIhloImvPxvUPVHafjBFKsGA(int A_1, int A_2, ControllerElementType A_3)
		{
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(A_3))
			{
				return -1;
			}
			if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb == null)
			{
				return -1;
			}
			int buttonMapCount = this.buttonMapCount;
			for (int i = 0; i < buttonMapCount; i++)
			{
				if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i]._elementIdentifierId == A_1 && this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i]._actionId == A_2)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x00056C14 File Offset: 0x00054E14
		internal int cVanHqONIfCyOBDXVuFmfZHwzYFq(int A_1)
		{
			if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb == null)
			{
				return -1;
			}
			int buttonMapCount = this.buttonMapCount;
			for (int i = 0; i < buttonMapCount; i++)
			{
				if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i].HmgGGbdglhzdnCdelKEWIQOfpoRbc == A_1)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x00056C58 File Offset: 0x00054E58
		internal int MmmbaSbpXhkmwndtROhzzpcPduhab(bool A_1, List<ActionElementMap> A_2, bool A_3)
		{
			if (A_2 == null)
			{
				throw new ArgumentNullException("results");
			}
			if (!A_3)
			{
				A_2.Clear();
			}
			int buttonMapCount = this.buttonMapCount;
			int num = 0;
			for (int i = 0; i < buttonMapCount; i++)
			{
				ActionElementMap actionElementMap = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if (!A_1 || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					A_2.Add(actionElementMap);
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x00056CB8 File Offset: 0x00054EB8
		internal int OMCGHTyAEtExLxjvCRgxrpPCbCYb(int A_1, bool A_2, List<ActionElementMap> A_3, bool A_4)
		{
			if (A_3 == null)
			{
				throw new ArgumentNullException("results");
			}
			if (!A_4)
			{
				A_3.Clear();
			}
			int buttonMapCount = this.buttonMapCount;
			if (buttonMapCount == 0)
			{
				return 0;
			}
			int num = 0;
			for (int i = 0; i < buttonMapCount; i++)
			{
				ActionElementMap actionElementMap = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if (actionElementMap._actionId == A_1 && (!A_2 || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
				{
					A_3.Add(actionElementMap);
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x00056D24 File Offset: 0x00054F24
		internal virtual int nDgYqhAMSneaPKKYlPYvjxsDhLvr(int A_1, bool A_2, List<ActionElementMap> A_3, bool A_4)
		{
			if (A_3 == null)
			{
				throw new ArgumentNullException("results");
			}
			if (!A_4)
			{
				A_3.Clear();
			}
			if (A_1 < 0)
			{
				return 0;
			}
			int num = 0;
			int buttonMapCount = this.buttonMapCount;
			for (int i = 0; i < buttonMapCount; i++)
			{
				ActionElementMap actionElementMap = this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				if (actionElementMap._actionId == A_1 && (!A_2 || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
				{
					A_3.Add(actionElementMap);
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x00056D94 File Offset: 0x00054F94
		internal virtual ActionElementMap XiIaNFXLuWCPuWgcTKVWqbuTgWuN(IControllerElementTarget A_1, bool A_2, int A_3, bool A_4, out bool A_5)
		{
			A_5 = false;
			if (A_2 && A_3 < 0)
			{
				A_5 = true;
				return null;
			}
			if (!this.vPyUWjDfZblobiLavezhBxTqxviHA(A_1))
			{
				A_5 = true;
				return null;
			}
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(A_1.elementType))
			{
				return null;
			}
			int buttonMapCount = this.buttonMapCount;
			int elementIdentifierId = A_1.elementIdentifierId;
			for (int i = 0; i < buttonMapCount; i++)
			{
				if ((!A_2 || this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i]._actionId == A_3) && (!A_4 || this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i].rxtlvrHnUnMbylxERfREDYZtKkxg) && this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i].IsTarget(A_1))
				{
					return this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i];
				}
			}
			return null;
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x00056E3C File Offset: 0x0005503C
		internal virtual int XphqCEMbOFbMrDeYgzmnDAFZglzb(IControllerElementTarget A_1, bool A_2, int A_3, bool A_4, List<ActionElementMap> A_5, bool A_6, out bool A_7)
		{
			if (A_5 == null)
			{
				throw new ArgumentNullException("results");
			}
			int num = 0;
			if (!A_6)
			{
				A_5.Clear();
			}
			A_7 = false;
			if (A_2 && A_3 < 0)
			{
				A_7 = true;
				return num;
			}
			if (!this.vPyUWjDfZblobiLavezhBxTqxviHA(A_1))
			{
				A_7 = true;
				return num;
			}
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(A_1.elementType))
			{
				return num;
			}
			int buttonMapCount = this.buttonMapCount;
			int elementIdentifierId = A_1.elementIdentifierId;
			for (int i = 0; i < buttonMapCount; i++)
			{
				if ((!A_2 || this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i]._actionId == A_3) && (!A_4 || this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i].rxtlvrHnUnMbylxERfREDYZtKkxg) && this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i].IsTarget(A_1))
				{
					A_5.Add(this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i]);
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x00056F0C File Offset: 0x0005510C
		internal void YLbeAkqucDDuUExEPRILVlQuFjwBA(int A_1, ControllerElementType A_2)
		{
			ActionElementMap elementMap = this.GetElementMap(A_1);
			if (elementMap == null)
			{
				return;
			}
			if (elementMap._elementType == A_2)
			{
				return;
			}
			elementMap._elementType = A_2;
			if (A_2 == ControllerElementType.Button)
			{
				elementMap._axisRange = AxisRange.Full;
				elementMap._invert = false;
			}
			this.DeleteElementMap(A_1);
			this.CKARhTOaFelHmSmkgDunaMctpNZVA(elementMap);
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x0001A264 File Offset: 0x00018464
		internal virtual bool CKARhTOaFelHmSmkgDunaMctpNZVA(ActionElementMap A_1)
		{
			if (A_1 == null)
			{
				return false;
			}
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(A_1._elementType))
			{
				return false;
			}
			this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Add(A_1);
			this.hvZHdRKFBQJPBmhTSwxEsGDAmIeW(A_1);
			return true;
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x00056F58 File Offset: 0x00055158
		internal bool vPyUWjDfZblobiLavezhBxTqxviHA(IControllerElementTarget A_1)
		{
			if (A_1 == null)
			{
				return false;
			}
			Controller controller = A_1.controller;
			return controller != null && controller.type == this._controllerType && controller.id == this._controllerId;
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x00056F94 File Offset: 0x00055194
		internal bool AyxEqelgPCsjXBsuIqIgDqbREEmv(string A_1)
		{
			bool flag;
			try
			{
				this.xvjEpchaKEbiUHSDNCdUFCQfqFiEB(SerializedObject.FromXml(base.GetType(), A_1));
				flag = true;
			}
			catch (Exception ex)
			{
				Logger.LogError("Error creating  " + base.GetType().Name + "  from XML. " + ex.Message);
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x00056FF4 File Offset: 0x000551F4
		internal bool GXvXjHjZzDgylTndLeeRUsSjVJAC(string A_1)
		{
			bool flag;
			try
			{
				this.xvjEpchaKEbiUHSDNCdUFCQfqFiEB(SerializedObject.FromJson(base.GetType(), A_1));
				flag = true;
			}
			catch (Exception ex)
			{
				Logger.LogError("Error creating  " + base.GetType().Name + "  from JSON. " + ex.Message);
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x0001A290 File Offset: 0x00018490
		internal void hvZHdRKFBQJPBmhTSwxEsGDAmIeW(ActionElementMap A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			this.vCuvhkZFYJGtoPprGvUBifidjKhAA.Add(A_1);
			this.vCuvhkZFYJGtoPprGvUBifidjKhAA.Sort(ControllerMap.dvEfqfhsWQWwtAtnNFUapLfRQcat.yuhWdZJBSrvuNmXQgVGqqxKkNvSo);
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x00057054 File Offset: 0x00055254
		internal void jAWYhzCDowfuXwmEAbOMCPvPqkrtA(int A_1)
		{
			int num = this.rwjTwxLmpYGRXynjQKhazOnbXrQv(A_1);
			if (num < 0)
			{
				return;
			}
			this.vCuvhkZFYJGtoPprGvUBifidjKhAA.RemoveAt(num);
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0005707C File Offset: 0x0005527C
		internal void qnvvtLlNfxCEGAAmkvIKTRxJqKQJA(int A_1, ActionElementMap A_2)
		{
			if (A_2 == null)
			{
				return;
			}
			int num = this.rwjTwxLmpYGRXynjQKhazOnbXrQv(A_1);
			if (num < 0)
			{
				return;
			}
			this.vCuvhkZFYJGtoPprGvUBifidjKhAA[num] = A_2;
			this.vCuvhkZFYJGtoPprGvUBifidjKhAA.Sort(ControllerMap.dvEfqfhsWQWwtAtnNFUapLfRQcat.yuhWdZJBSrvuNmXQgVGqqxKkNvSo);
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x0001A2B3 File Offset: 0x000184B3
		internal static void NwduVKWvEnxkIdNqcaQiCKHbclxb(ActionElementMap A_0, int A_1, Pole A_2, int A_3, ControllerElementType A_4, AxisRange A_5, bool A_6)
		{
			A_0.XAirnyQMgVEOfKycQSuOAyFtPbzG();
			A_0._actionId = A_1;
			A_0._elementType = A_4;
			A_0._elementIdentifierId = A_3;
			A_0._axisContribution = A_2;
			A_0._axisRange = A_5;
			if (A_4 == ControllerElementType.Axis)
			{
				A_0._invert = A_6;
			}
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x000570B8 File Offset: 0x000552B8
		protected void BakeElementMap(ActionElementMap map)
		{
			if (map == null)
			{
				return;
			}
			Controller controller = ReInput.controllers.GetController(this._controllerType, this._controllerId);
			if (controller != null)
			{
				controller.KCPUtbEmKNFoZAkoxilSEpINlBaCA(this, map);
			}
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x000570EC File Offset: 0x000552EC
		internal virtual bool xvjEpchaKEbiUHSDNCdUFCQfqFiEB(SerializedObject A_1)
		{
			bool flag = false;
			this._sourceMapId = -1;
			this._categoryId = -1;
			this._layoutId = -1;
			this._name = string.Empty;
			this._hardwareGuid = Guid.Empty;
			this._enabled = true;
			A_1.TryGetDeserializedValueByRef<int>("sourceMapId", ref this._sourceMapId);
			A_1.TryGetDeserializedValueByRef<int>("categoryId", ref this._categoryId);
			A_1.TryGetDeserializedValueByRef<int>("layoutId", ref this._layoutId);
			A_1.TryGetDeserializedValueByRef<string>("name", ref this._name);
			A_1.TryGetDeserializedValueByRef<Guid>("hardwareGuid", ref this._hardwareGuid);
			A_1.TryGetDeserializedValueByRef<bool>("enabled", ref this._enabled);
			if (!flag)
			{
				this.ClearElementMaps();
				flag = true;
			}
			SerializedObject serializedObject = null;
			if (A_1.TryGetDeserializedValueByRef<SerializedObject>("buttonMaps", ref serializedObject) && serializedObject != null)
			{
				for (int i = 0; i < serializedObject.count; i++)
				{
					SerializedObject serializedObject2;
					if (serializedObject.TryGetDeserializedValue<SerializedObject>(i, out serializedObject2) || serializedObject2 == null)
					{
						ActionElementMap actionElementMap = new ActionElementMap();
						actionElementMap.xvjEpchaKEbiUHSDNCdUFCQfqFiEB(serializedObject2);
						if (ActionElementMap.FNzOSxObDNOIEOlvRxKzPQCAAiBu(actionElementMap))
						{
							this.BJNHwkRsVQjwEQAMdnxfJzirBEGe(actionElementMap);
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x000571F8 File Offset: 0x000553F8
		internal virtual void pFVQOtgFncFGEWHPrisDJFpuUFSSA(SerializedObject A_1)
		{
			if (A_1.xmlInfo == null)
			{
				A_1.xmlInfo = new SerializedObject.XmlInfo();
			}
			A_1.Add<int>("dataVersion", 2, SerializedObject.FieldOptions.ExculdeFromXml);
			A_1.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
			{
				RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "dataVersion",
				tkanFLmeRPeexFzEtxjzudHDkIbNA = 2.ToString()
			});
			if (base.GetType() == typeof(JoystickMap))
			{
				Joystick joystick = ReInput.controllers.GetJoystick(this._controllerId);
				Guid guid = ((joystick != null) ? joystick.hardwareTypeGuid : Guid.Empty);
				string text = ((joystick != null) ? SerializationTools.CleanInvalidXmlChars(joystick.hardwareName) : "Unknown");
				A_1.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
				{
					RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "hardwareGuid",
					tkanFLmeRPeexFzEtxjzudHDkIbNA = guid.ToString()
				});
				A_1.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
				{
					RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "hardwareName",
					tkanFLmeRPeexFzEtxjzudHDkIbNA = text
				});
			}
			A_1.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
			{
				jSQaoMdUbcZHdjuyEZNmSRNtEtrCb = "xmlns",
				RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "xsi",
				ShvZpgLDzWtPyvvsPCGDGlWtqlYc = null,
				tkanFLmeRPeexFzEtxjzudHDkIbNA = "http://www.w3.org/2001/XMLSchema-instance"
			});
			A_1.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
			{
				jSQaoMdUbcZHdjuyEZNmSRNtEtrCb = "xsi",
				RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "schemaLocation",
				ShvZpgLDzWtPyvvsPCGDGlWtqlYc = null,
				tkanFLmeRPeexFzEtxjzudHDkIbNA = string.Format("{0} {1}{2}{3}{4}{5}", new object[]
				{
					"http://guavaman.com/rewired",
					"http://guavaman.com/schemas/rewired/",
					"1.1",
					"/",
					base.GetType().Name,
					".xsd"
				})
			});
			A_1.Add<int>("sourceMapId", this._sourceMapId, SerializedObject.FieldOptions.None);
			A_1.Add<int>("categoryId", this._categoryId, SerializedObject.FieldOptions.None);
			A_1.Add<int>("layoutId", this._layoutId, SerializedObject.FieldOptions.None);
			A_1.Add<string>("name", this._name, SerializedObject.FieldOptions.None);
			A_1.Add<Guid>("hardwareGuid", this._hardwareGuid, SerializedObject.FieldOptions.None);
			A_1.Add<bool>("enabled", this._enabled, SerializedObject.FieldOptions.None);
			int buttonMapCount = this.buttonMapCount;
			List<object> list = new List<object>();
			A_1.Add<List<object>>("buttonMaps", list, SerializedObject.FieldOptions.None);
			for (int i = 0; i < buttonMapCount; i++)
			{
				if (this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i] != null)
				{
					list.Add(this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[i].OJELLTcbTjFhSTQFZfrZDCWoifPjb());
				}
			}
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x0001A2EC File Offset: 0x000184EC
		private bool xCjicnVBkjRaZdGrvBrKFGNuTdUrA(ControllerElementType A_1)
		{
			return A_1 == ControllerElementType.Button;
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x0001A2F5 File Offset: 0x000184F5
		private void oulpIPTeaUfyfzIfcBFwNJQvLxwg(int A_1, int A_2)
		{
			this.jAWYhzCDowfuXwmEAbOMCPvPqkrtA(A_1);
			if (A_2 < 0 || A_2 >= this.buttonMapCount)
			{
				return;
			}
			this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.RemoveAt(A_2);
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x0001A318 File Offset: 0x00018518
		private void BJNHwkRsVQjwEQAMdnxfJzirBEGe(ActionElementMap A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			this.OXqQRlZdjxEklKsdYkBcbDRMtvldb.Add(A_1);
			this.hvZHdRKFBQJPBmhTSwxEsGDAmIeW(A_1);
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0001A332 File Offset: 0x00018532
		private void DAjMJEfCXryPnrbgTIxVffwxYRwLA(ActionElementMap A_1, int A_2)
		{
			if (A_1 == null)
			{
				return;
			}
			if (A_2 < 0 || A_2 >= this.buttonMapCount)
			{
				return;
			}
			this.qnvvtLlNfxCEGAAmkvIKTRxJqKQJA(this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[A_2].HmgGGbdglhzdnCdelKEWIQOfpoRbc, A_1);
			this.OXqQRlZdjxEklKsdYkBcbDRMtvldb[A_2] = A_1;
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x00057480 File Offset: 0x00055680
		private int rwjTwxLmpYGRXynjQKhazOnbXrQv(int A_1)
		{
			if (this.vCuvhkZFYJGtoPprGvUBifidjKhAA == null)
			{
				return -1;
			}
			int count = this.vCuvhkZFYJGtoPprGvUBifidjKhAA.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.vCuvhkZFYJGtoPprGvUBifidjKhAA[i].HmgGGbdglhzdnCdelKEWIQOfpoRbc == A_1)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x000574C8 File Offset: 0x000556C8
		private SerializedObject OJELLTcbTjFhSTQFZfrZDCWoifPjb()
		{
			SerializedObject serializedObject = new SerializedObject(base.GetType(), SerializedObject.ObjectType.Object);
			this.pFVQOtgFncFGEWHPrisDJFpuUFSSA(serializedObject);
			return serializedObject;
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x0001A36B File Offset: 0x0001856B
		internal static ControllerMap cAHKDQxRzrFTQhvTGuCoLfSLJeXq(ControllerType A_0)
		{
			switch (A_0)
			{
			case ControllerType.Keyboard:
				return new KeyboardMap();
			case ControllerType.Mouse:
				return new MouseMap();
			case ControllerType.Joystick:
				return new JoystickMap();
			default:
				if (A_0 != ControllerType.Custom)
				{
					throw new NotImplementedException();
				}
				return new CustomControllerMap();
			}
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x000574EC File Offset: 0x000556EC
		internal static ControllerMap GGaBEpxRLkDxLMAeKAjsDZppqrtOA(Controller A_0, int A_1, int A_2)
		{
			if (A_0 == null)
			{
				return null;
			}
			ControllerType type = A_0.type;
			switch (type)
			{
			case ControllerType.Keyboard:
				return KeyboardMap.GGaBEpxRLkDxLMAeKAjsDZppqrtOA(A_0.hardwareTypeGuid, A_1, A_2);
			case ControllerType.Mouse:
				return MouseMap.GGaBEpxRLkDxLMAeKAjsDZppqrtOA(A_0.hardwareTypeGuid, A_1, A_2);
			case ControllerType.Joystick:
				return JoystickMap.GGaBEpxRLkDxLMAeKAjsDZppqrtOA(A_0.hardwareTypeGuid, A_1, A_2);
			default:
				if (type != ControllerType.Custom)
				{
					throw new NotImplementedException();
				}
				return CustomControllerMap.GGaBEpxRLkDxLMAeKAjsDZppqrtOA(A_0.hardwareTypeGuid, ((CustomController)A_0).sourceControllerId, A_1, A_2);
			}
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x00057568 File Offset: 0x00055768
		public static ControllerMap CreateFromXml(ControllerType controllerType, string xmlString)
		{
			if (string.IsNullOrEmpty(xmlString))
			{
				return null;
			}
			ControllerMap controllerMap = ControllerMap.cAHKDQxRzrFTQhvTGuCoLfSLJeXq(controllerType);
			ControllerMap controllerMap2;
			try
			{
				controllerMap.AyxEqelgPCsjXBsuIqIgDqbREEmv(xmlString);
				controllerMap2 = controllerMap;
			}
			catch
			{
				controllerMap2 = null;
			}
			return controllerMap2;
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x000575A8 File Offset: 0x000557A8
		public static ControllerMap CreateFromJson(ControllerType controllerType, string jsonString)
		{
			if (string.IsNullOrEmpty(jsonString))
			{
				return null;
			}
			ControllerMap controllerMap = ControllerMap.cAHKDQxRzrFTQhvTGuCoLfSLJeXq(controllerType);
			ControllerMap controllerMap2;
			try
			{
				controllerMap.GXvXjHjZzDgylTndLeeRUsSjVJAC(jsonString);
				controllerMap2 = controllerMap;
			}
			catch
			{
				controllerMap2 = null;
			}
			return controllerMap2;
		}

		// Token: 0x0400076C RID: 1900
		protected int _id;

		// Token: 0x0400076D RID: 1901
		protected int _sourceMapId;

		// Token: 0x0400076E RID: 1902
		protected int _categoryId;

		// Token: 0x0400076F RID: 1903
		protected int _layoutId;

		// Token: 0x04000770 RID: 1904
		protected string _name = string.Empty;

		// Token: 0x04000771 RID: 1905
		protected Guid _hardwareGuid;

		// Token: 0x04000772 RID: 1906
		protected bool _enabled;

		// Token: 0x04000773 RID: 1907
		internal readonly int TJBlqEMqdAobgIXGnGqmmgxkkdye;

		// Token: 0x04000774 RID: 1908
		private readonly AList<ActionElementMap> OXqQRlZdjxEklKsdYkBcbDRMtvldb;

		// Token: 0x04000775 RID: 1909
		private readonly ReadOnlyCollection<ActionElementMap> UsRuGuWEavpBGkIVUxhFgEVlGMIbA;

		// Token: 0x04000776 RID: 1910
		private readonly AList<ActionElementMap> vCuvhkZFYJGtoPprGvUBifidjKhAA;

		// Token: 0x04000777 RID: 1911
		private readonly ReadOnlyCollection<ActionElementMap> xAiDuYmgfMfKHRBKzajGAbcVYNDo;

		// Token: 0x04000778 RID: 1912
		protected int _playerId = -1;

		// Token: 0x04000779 RID: 1913
		protected int _controllerId = -1;

		// Token: 0x0400077A RID: 1914
		protected ControllerType _controllerType;

		// Token: 0x0400077B RID: 1915
		private static int QbNAeQRKyATDhRZgVonKyMQPfStL;

		// Token: 0x0200011C RID: 284
		private class dvEfqfhsWQWwtAtnNFUapLfRQcat : IComparer<ActionElementMap>
		{
			// Token: 0x1700033C RID: 828
			// (get) Token: 0x06000B92 RID: 2962 RVA: 0x0001A3A3 File Offset: 0x000185A3
			public static ControllerMap.dvEfqfhsWQWwtAtnNFUapLfRQcat yuhWdZJBSrvuNmXQgVGqqxKkNvSo
			{
				get
				{
					ControllerMap.dvEfqfhsWQWwtAtnNFUapLfRQcat dvEfqfhsWQWwtAtnNFUapLfRQcat;
					if ((dvEfqfhsWQWwtAtnNFUapLfRQcat = ControllerMap.dvEfqfhsWQWwtAtnNFUapLfRQcat.bxXLThzbZBAnPCgExWePhtmYhFuf) == null)
					{
						dvEfqfhsWQWwtAtnNFUapLfRQcat = (ControllerMap.dvEfqfhsWQWwtAtnNFUapLfRQcat.bxXLThzbZBAnPCgExWePhtmYhFuf = new ControllerMap.dvEfqfhsWQWwtAtnNFUapLfRQcat());
					}
					return dvEfqfhsWQWwtAtnNFUapLfRQcat;
				}
			}

			// Token: 0x06000B93 RID: 2963 RVA: 0x000575E8 File Offset: 0x000557E8
			public int Compare(ActionElementMap x, ActionElementMap y)
			{
				if (x == null)
				{
					if (y == null)
					{
						return 0;
					}
					return -1;
				}
				else
				{
					if (y == null)
					{
						return 1;
					}
					if (x._elementType == y._elementType)
					{
						return x.id.CompareTo(y.id);
					}
					ControllerElementType controllerElementType = x._elementType;
					int num;
					if (controllerElementType != ControllerElementType.Axis)
					{
						if (controllerElementType != ControllerElementType.Button)
						{
							if (controllerElementType != ControllerElementType.CompoundElement)
							{
								throw new NotImplementedException();
							}
							num = 2;
						}
						else
						{
							num = 0;
						}
					}
					else
					{
						num = 1;
					}
					controllerElementType = y._elementType;
					int num2;
					if (controllerElementType != ControllerElementType.Axis)
					{
						if (controllerElementType != ControllerElementType.Button)
						{
							if (controllerElementType != ControllerElementType.CompoundElement)
							{
								throw new NotImplementedException();
							}
							num2 = 2;
						}
						else
						{
							num2 = 0;
						}
					}
					else
					{
						num2 = 1;
					}
					if (num <= num2)
					{
						return -1;
					}
					return 1;
				}
			}

			// Token: 0x0400077C RID: 1916
			public static ControllerMap.dvEfqfhsWQWwtAtnNFUapLfRQcat bxXLThzbZBAnPCgExWePhtmYhFuf;
		}
	}
}
