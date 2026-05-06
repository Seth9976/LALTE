using System;
using System.Collections.Generic;
using Rewired.ComponentControls.Data;
using Rewired.Data;
using Rewired.Utils;
using UnityEngine;

namespace Rewired.ComponentControls
{
	// Token: 0x020003E6 RID: 998
	[DisallowMultipleComponent]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[AddComponentMenu("Rewired/Custom Controller")]
	[Serializable]
	public class CustomController : ComponentController
	{
		// Token: 0x1400003D RID: 61
		// (add) Token: 0x06002745 RID: 10053 RVA: 0x0002B973 File Offset: 0x00029B73
		// (remove) Token: 0x06002746 RID: 10054 RVA: 0x0002B98C File Offset: 0x00029B8C
		internal event Action InputSourceUpdateEvent
		{
			add
			{
				this.ArewLzUYZsQlUcQtBsdUODdSghQl = (Action)Delegate.Combine(this.ArewLzUYZsQlUcQtBsdUODdSghQl, value);
			}
			remove
			{
				this.ArewLzUYZsQlUcQtBsdUODdSghQl = (Action)Delegate.Remove(this.ArewLzUYZsQlUcQtBsdUODdSghQl, value);
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06002747 RID: 10055 RVA: 0x0002B9A5 File Offset: 0x00029BA5
		// (set) Token: 0x06002748 RID: 10056 RVA: 0x0002B9AD File Offset: 0x00029BAD
		public InputManager_Base rewiredInputManager
		{
			get
			{
				return this._rewiredInputManager;
			}
			set
			{
				if (this._rewiredInputManager == value)
				{
					return;
				}
				this._rewiredInputManager = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06002749 RID: 10057 RVA: 0x0002B9CB File Offset: 0x00029BCB
		public CustomControllerSelector customControllerSelector
		{
			get
			{
				return this._customControllerSelector;
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x0600274A RID: 10058 RVA: 0x0002B9D3 File Offset: 0x00029BD3
		public CustomController.CreateCustomControllerSettings createCustomControllerSettings
		{
			get
			{
				return this._createCustomControllerSettings;
			}
		}

		// Token: 0x0600274B RID: 10059 RVA: 0x0002B9DB File Offset: 0x00029BDB
		[CustomObfuscation(rename = false)]
		internal CustomController()
		{
		}

		// Token: 0x0600274C RID: 10060 RVA: 0x0002BA0D File Offset: 0x00029C0D
		public CustomController GetCustomController()
		{
			return this.BspgkFqmjvIzpbvUMHulmvwjGcucA(false);
		}

		// Token: 0x0600274D RID: 10061 RVA: 0x0002BA16 File Offset: 0x00029C16
		[CustomObfuscation(rename = false)]
		internal override void OnEnable()
		{
			base.OnEnable();
			base.gndUKWRWorcSDOnRbQywHuwZeDut;
		}

		// Token: 0x0600274E RID: 10062 RVA: 0x0002BA25 File Offset: 0x00029C25
		[CustomObfuscation(rename = false)]
		internal override void OnDisable()
		{
			base.OnDisable();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.rFLOEPwuSYwIKtVxOisLIaPdnBkk.Clear();
		}

		// Token: 0x0600274F RID: 10063 RVA: 0x0002BA41 File Offset: 0x00029C41
		[CustomObfuscation(rename = false)]
		internal override void OnValidate()
		{
			base.OnValidate();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
		}

		// Token: 0x06002750 RID: 10064 RVA: 0x0002BA58 File Offset: 0x00029C58
		[CustomObfuscation(rename = false)]
		internal override void OnDestroy()
		{
			base.OnDestroy();
			this.vCFshgYsFRnDhdWUSaydIEGtCmmFA();
		}

		// Token: 0x06002751 RID: 10065 RVA: 0x0002BA66 File Offset: 0x00029C66
		internal override bool OnInitialize()
		{
			if (!base.qDaaaoaIPjqPYtzbSvUjpVUseEGuA())
			{
				return false;
			}
			if (this.GetUseCustomController())
			{
				if (!this.xAFdvqSZtViXggfQqGyCYQuknntq())
				{
					return false;
				}
				if (this.BspgkFqmjvIzpbvUMHulmvwjGcucA(true) == null)
				{
					this.SetUseCustomController(false);
				}
			}
			return true;
		}

		// Token: 0x06002752 RID: 10066 RVA: 0x0002BA95 File Offset: 0x00029C95
		internal override void OnSubscribeEvents()
		{
			base.pTenyXLBTjpRqwpCEsqjEcNOYEcP();
			this.UoLSJoiBIheYPTxGTPWfzYvWsanT();
			if (!ReInput.isReady)
			{
				return;
			}
			ReInput.InputSourceUpdateEvent += new Action(this.nLAJppPgEaXsOggoAtXGUPgyBBmK);
		}

		// Token: 0x06002753 RID: 10067 RVA: 0x0002BABC File Offset: 0x00029CBC
		internal override void OnUnsubscribeEvents()
		{
			base.UoLSJoiBIheYPTxGTPWfzYvWsanT();
			ReInput.InputSourceUpdateEvent -= new Action(this.nLAJppPgEaXsOggoAtXGUPgyBBmK);
		}

		// Token: 0x06002754 RID: 10068 RVA: 0x0002BAD5 File Offset: 0x00029CD5
		public override void ClearControlValues()
		{
			base.ClearControlValues();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.rFLOEPwuSYwIKtVxOisLIaPdnBkk.Clear();
		}

		// Token: 0x06002755 RID: 10069 RVA: 0x0001301E File Offset: 0x0001121E
		[CustomObfuscation(rename = false)]
		internal virtual bool GetUseCustomController()
		{
			return true;
		}

		// Token: 0x06002756 RID: 10070 RVA: 0x00011D31 File Offset: 0x0000FF31
		[CustomObfuscation(rename = false)]
		internal virtual void SetUseCustomController(bool value)
		{
		}

		// Token: 0x06002757 RID: 10071 RVA: 0x000A1F54 File Offset: 0x000A0154
		internal void SetAxisValue(CustomControllerElementSelector element, float value)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (element == null)
			{
				return;
			}
			if (!this.GetUseCustomController())
			{
				return;
			}
			CustomController customController = this.BspgkFqmjvIzpbvUMHulmvwjGcucA(false);
			if (customController == null)
			{
				return;
			}
			int elementIndex = element.GetElementIndex(customController);
			if (elementIndex < 0)
			{
				return;
			}
			int count = this.rFLOEPwuSYwIKtVxOisLIaPdnBkk.Count;
			for (int i = 0; i < this.rFLOEPwuSYwIKtVxOisLIaPdnBkk.Count; i++)
			{
				CustomController.pNZHKtCaUdHfCmZWrjAMBrvgJcmW pNZHKtCaUdHfCmZWrjAMBrvgJcmW = this.rFLOEPwuSYwIKtVxOisLIaPdnBkk[i];
				if (pNZHKtCaUdHfCmZWrjAMBrvgJcmW.HixJyTqeggDBImILEmCaGRxEFLjz(element.elementType, elementIndex))
				{
					pNZHKtCaUdHfCmZWrjAMBrvgJcmW.rsdRbpYGHZUpHkNeYSsrbqAyjplp(value);
					this.rFLOEPwuSYwIKtVxOisLIaPdnBkk[i] = pNZHKtCaUdHfCmZWrjAMBrvgJcmW;
					return;
				}
			}
			this.rFLOEPwuSYwIKtVxOisLIaPdnBkk.Add(new CustomController.pNZHKtCaUdHfCmZWrjAMBrvgJcmW(element.elementType, elementIndex, value));
		}

		// Token: 0x06002758 RID: 10072 RVA: 0x000A2000 File Offset: 0x000A0200
		internal void SetButtonValue(CustomControllerElementSelector element, bool value)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (element == null)
			{
				return;
			}
			if (!this.GetUseCustomController())
			{
				return;
			}
			CustomController customController = this.BspgkFqmjvIzpbvUMHulmvwjGcucA(false);
			if (customController == null)
			{
				return;
			}
			int elementIndex = element.GetElementIndex(customController);
			if (elementIndex < 0)
			{
				return;
			}
			int count = this.rFLOEPwuSYwIKtVxOisLIaPdnBkk.Count;
			for (int i = 0; i < this.rFLOEPwuSYwIKtVxOisLIaPdnBkk.Count; i++)
			{
				CustomController.pNZHKtCaUdHfCmZWrjAMBrvgJcmW pNZHKtCaUdHfCmZWrjAMBrvgJcmW = this.rFLOEPwuSYwIKtVxOisLIaPdnBkk[i];
				if (pNZHKtCaUdHfCmZWrjAMBrvgJcmW.HixJyTqeggDBImILEmCaGRxEFLjz(element.elementType, elementIndex))
				{
					pNZHKtCaUdHfCmZWrjAMBrvgJcmW.rsdRbpYGHZUpHkNeYSsrbqAyjplp(value);
					this.rFLOEPwuSYwIKtVxOisLIaPdnBkk[i] = pNZHKtCaUdHfCmZWrjAMBrvgJcmW;
					return;
				}
			}
			this.rFLOEPwuSYwIKtVxOisLIaPdnBkk.Add(new CustomController.pNZHKtCaUdHfCmZWrjAMBrvgJcmW(element.elementType, elementIndex, value));
		}

		// Token: 0x06002759 RID: 10073 RVA: 0x000A20AC File Offset: 0x000A02AC
		internal void ClearElementValue(CustomControllerElementTargetSet targetSet)
		{
			if (targetSet == null)
			{
				return;
			}
			int targetCount = targetSet.targetCount;
			for (int i = 0; i < targetCount; i++)
			{
				this.ClearElementValue(targetSet[i]);
			}
		}

		// Token: 0x0600275A RID: 10074 RVA: 0x0002BAF1 File Offset: 0x00029CF1
		internal void ClearElementValue(CustomControllerElementTarget target)
		{
			if (target == null)
			{
				return;
			}
			this.ClearElementValue(target.element);
		}

		// Token: 0x0600275B RID: 10075 RVA: 0x000A20E0 File Offset: 0x000A02E0
		internal void ClearElementValue(CustomControllerElementSelector element)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (element == null)
			{
				return;
			}
			if (!this.GetUseCustomController())
			{
				return;
			}
			CustomController customController = this.BspgkFqmjvIzpbvUMHulmvwjGcucA(false);
			if (customController == null)
			{
				return;
			}
			int elementIndex = element.GetElementIndex(customController);
			if (elementIndex < 0)
			{
				return;
			}
			CustomControllerElementSelector.ElementType elementType = element.elementType;
			if (elementType != CustomControllerElementSelector.ElementType.Axis)
			{
				if (elementType != CustomControllerElementSelector.ElementType.Button)
				{
					throw new NotImplementedException();
				}
				customController.ClearButtonValue(elementIndex);
			}
			else
			{
				customController.ClearAxisValue(elementIndex);
			}
			int count = this.rFLOEPwuSYwIKtVxOisLIaPdnBkk.Count;
			for (int i = this.rFLOEPwuSYwIKtVxOisLIaPdnBkk.Count - 1; i >= 0; i--)
			{
				if (this.rFLOEPwuSYwIKtVxOisLIaPdnBkk[i].HixJyTqeggDBImILEmCaGRxEFLjz(element.elementType, elementIndex))
				{
					this.rFLOEPwuSYwIKtVxOisLIaPdnBkk.RemoveAt(i);
				}
			}
		}

		// Token: 0x0600275C RID: 10076 RVA: 0x000A2194 File Offset: 0x000A0394
		internal int ElementExists_Editor(CustomControllerElementSelector element)
		{
			if (element == null)
			{
				return -1;
			}
			if (!element.isAssigned)
			{
				return -1;
			}
			if (this._rewiredInputManager == null)
			{
				return -1;
			}
			if (!this._customControllerSelector.findUsingSourceId)
			{
				return -1;
			}
			CustomController_Editor customControllerById = this._rewiredInputManager.userData.GetCustomControllerById(this._customControllerSelector.sourceId);
			if (customControllerById == null)
			{
				return -1;
			}
			switch (element.selectorType)
			{
			case CustomControllerElementSelector.SelectorType.Name:
				if (!ArrayTools.Contains<string>(customControllerById.GetElementIdentifierNames(), element.elementName))
				{
					return 0;
				}
				return 1;
			case CustomControllerElementSelector.SelectorType.Index:
			{
				CustomControllerElementSelector.ElementType elementType = element.elementType;
				if (elementType != CustomControllerElementSelector.ElementType.Axis)
				{
					if (elementType != CustomControllerElementSelector.ElementType.Button)
					{
						throw new NotImplementedException();
					}
					if (element.elementIndex < 0 || element.elementIndex >= customControllerById.buttonCount)
					{
						return 0;
					}
					return 1;
				}
				else
				{
					if (element.elementIndex < 0 || element.elementIndex >= customControllerById.axisCount)
					{
						return 0;
					}
					return 1;
				}
				break;
			}
			case CustomControllerElementSelector.SelectorType.Id:
				if (!customControllerById.ContainsElementIdentifier(element.elementId))
				{
					return 0;
				}
				return 1;
			default:
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600275D RID: 10077 RVA: 0x000A2288 File Offset: 0x000A0488
		internal bool ElementExists(CustomControllerElementSelector element)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return false;
			}
			if (element == null)
			{
				return false;
			}
			CustomController customController = this.BspgkFqmjvIzpbvUMHulmvwjGcucA(false);
			return customController != null && element.GetElementIndex(customController) >= 0;
		}

		// Token: 0x0600275E RID: 10078 RVA: 0x000A22C0 File Offset: 0x000A04C0
		internal bool ValidateElements(CustomControllerElementTargetSet targetSet)
		{
			if (targetSet == null)
			{
				return false;
			}
			bool flag = true;
			int targetCount = targetSet.targetCount;
			for (int i = 0; i < targetCount; i++)
			{
				flag &= this.ValidateElement(targetSet[i]);
			}
			return flag;
		}

		// Token: 0x0600275F RID: 10079 RVA: 0x0002BB03 File Offset: 0x00029D03
		internal bool ValidateElement(CustomControllerElementTarget target)
		{
			return target != null && this.ValidateElement(target.element);
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x000A22F8 File Offset: 0x000A04F8
		internal bool ValidateElement(CustomControllerElementSelector element)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return false;
			}
			if (!this.GetUseCustomController())
			{
				return false;
			}
			if (element == null)
			{
				return false;
			}
			if (!element.isAssigned)
			{
				return false;
			}
			CustomController customController = this.BspgkFqmjvIzpbvUMHulmvwjGcucA(false);
			if (customController == null)
			{
				return false;
			}
			if (!this.ElementExists(element))
			{
				Logger.LogWarning(string.Concat(new string[]
				{
					"No element found for ",
					element.GetSelectorFormattedString(),
					" in Custom Controller \"",
					customController.name,
					"\""
				}));
				return false;
			}
			return true;
		}

		// Token: 0x06002761 RID: 10081 RVA: 0x0002BB16 File Offset: 0x00029D16
		private void YngCBAaNfZjTnyNlzZFwpadhnERSA()
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.rFLOEPwuSYwIKtVxOisLIaPdnBkk.Clear();
		}

		// Token: 0x06002762 RID: 10082 RVA: 0x0002BB2C File Offset: 0x00029D2C
		private bool xAFdvqSZtViXggfQqGyCYQuknntq()
		{
			if (ReInput.isReady)
			{
				return true;
			}
			Logger.LogError("Rewired is not initialized. You must have an enabled Rewired Input Manager in the scene if using a Custom Controller. Custom Controller support will be disabled on this Custom Controller.");
			this.SetUseCustomController(false);
			return false;
		}

		// Token: 0x06002763 RID: 10083 RVA: 0x000A237C File Offset: 0x000A057C
		private void lXYannZdREnbSWxPFJlegokCSWxf()
		{
			if (this.rFLOEPwuSYwIKtVxOisLIaPdnBkk.Count == 0)
			{
				return;
			}
			CustomController customController = this.BspgkFqmjvIzpbvUMHulmvwjGcucA(false);
			if (customController == null)
			{
				this.rFLOEPwuSYwIKtVxOisLIaPdnBkk.Clear();
				return;
			}
			for (int i = 0; i < this.rFLOEPwuSYwIKtVxOisLIaPdnBkk.Count; i++)
			{
				CustomController.pNZHKtCaUdHfCmZWrjAMBrvgJcmW pNZHKtCaUdHfCmZWrjAMBrvgJcmW = this.rFLOEPwuSYwIKtVxOisLIaPdnBkk[i];
				CustomControllerElementSelector.ElementType dpfnzeHgCAdhNLpdBOojEJNdIkGcA = pNZHKtCaUdHfCmZWrjAMBrvgJcmW.DPFNZeHgCAdhNLpdBOojEJNdIkGcA;
				if (dpfnzeHgCAdhNLpdBOojEJNdIkGcA != CustomControllerElementSelector.ElementType.Axis)
				{
					if (dpfnzeHgCAdhNLpdBOojEJNdIkGcA != CustomControllerElementSelector.ElementType.Button)
					{
						throw new NotImplementedException();
					}
					customController.SetButtonValue(pNZHKtCaUdHfCmZWrjAMBrvgJcmW.oCzIRGJipmgzHcbPIOqpbAOWGBQm, pNZHKtCaUdHfCmZWrjAMBrvgJcmW.tkanFLmeRPeexFzEtxjzudHDkIbNA != 0f);
				}
				else
				{
					customController.SetAxisValue(pNZHKtCaUdHfCmZWrjAMBrvgJcmW.oCzIRGJipmgzHcbPIOqpbAOWGBQm, pNZHKtCaUdHfCmZWrjAMBrvgJcmW.tkanFLmeRPeexFzEtxjzudHDkIbNA);
				}
			}
			this.rFLOEPwuSYwIKtVxOisLIaPdnBkk.Clear();
		}

		// Token: 0x06002764 RID: 10084 RVA: 0x000A2424 File Offset: 0x000A0624
		private CustomController BspgkFqmjvIzpbvUMHulmvwjGcucA(bool A_1)
		{
			if (!this.GetUseCustomController())
			{
				return null;
			}
			if (!ReInput.isReady)
			{
				return null;
			}
			CustomController customController;
			if (this.YInlCsYBpzmtTrPtYExHbINnqtkvA >= 0)
			{
				customController = ReInput.controllers.GetCustomController(this.YInlCsYBpzmtTrPtYExHbINnqtkvA);
				if (customController == null)
				{
					this.YInlCsYBpzmtTrPtYExHbINnqtkvA = -1;
				}
			}
			else
			{
				customController = null;
			}
			if (customController == null)
			{
				if (this._createCustomControllerSettings.createCustomController)
				{
					customController = ReInput.controllers.CreateCustomController(this._createCustomControllerSettings.customControllerSourceId);
					if (customController != null)
					{
						this.YInlCsYBpzmtTrPtYExHbINnqtkvA = customController.id;
						this.keAZeAibQcSPSjNPGPNGuNdQrAMt(customController);
					}
				}
				else
				{
					customController = this._customControllerSelector.GetCustomController();
				}
			}
			if (A_1 && customController == null && this.GetUseCustomController())
			{
				Logger.LogWarning("No Custom Controller was found matching the search parameters.");
			}
			return customController;
		}

		// Token: 0x06002765 RID: 10085 RVA: 0x000A24D0 File Offset: 0x000A06D0
		private void keAZeAibQcSPSjNPGPNGuNdQrAMt(CustomController A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			if (this._createCustomControllerSettings.assignToPlayerId == -1)
			{
				if (Application.isEditor)
				{
					Logger.LogWarning("The Custom Controller has not been assigned to any Player and will not be used for input until it is assigned. You should set the Player to assign it to in the inspector.");
				}
				return;
			}
			Player player = ReInput.players.GetPlayer(this._createCustomControllerSettings.assignToPlayerId);
			if (player == null)
			{
				Logger.LogError("Invalid Player Id " + this._createCustomControllerSettings.assignToPlayerId.ToString() + ". Cannot assign Custom Controller to Player.");
				return;
			}
			player.controllers.AddController(A_1, true);
		}

		// Token: 0x06002766 RID: 10086 RVA: 0x000A2550 File Offset: 0x000A0750
		private void vCFshgYsFRnDhdWUSaydIEGtCmmFA()
		{
			if (this.YInlCsYBpzmtTrPtYExHbINnqtkvA < 0)
			{
				return;
			}
			if (!this._createCustomControllerSettings.destroyCustomController)
			{
				return;
			}
			CustomController customController = this.BspgkFqmjvIzpbvUMHulmvwjGcucA(false);
			if (customController == null)
			{
				return;
			}
			if (!ReInput.isReady)
			{
				return;
			}
			ReInput.controllers.DestroyCustomController(customController);
			this.YInlCsYBpzmtTrPtYExHbINnqtkvA = -1;
		}

		// Token: 0x06002767 RID: 10087 RVA: 0x0002BB49 File Offset: 0x00029D49
		private void nLAJppPgEaXsOggoAtXGUPgyBBmK()
		{
			if (this.ArewLzUYZsQlUcQtBsdUODdSghQl != null)
			{
				this.ArewLzUYZsQlUcQtBsdUODdSghQl.Invoke();
			}
			this.lXYannZdREnbSWxPFJlegokCSWxf();
		}

		// Token: 0x040018A8 RID: 6312
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("(Optional) Link the Rewired Input Manager here for easier access to Custom Controller elements, etc.")]
		private InputManager_Base _rewiredInputManager;

		// Token: 0x040018A9 RID: 6313
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Contains search parameters to find a particular Custom Controller.")]
		private CustomControllerSelector _customControllerSelector = new CustomControllerSelector();

		// Token: 0x040018AA RID: 6314
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Settings for creating a Custom Controller on start.")]
		private CustomController.CreateCustomControllerSettings _createCustomControllerSettings = new CustomController.CreateCustomControllerSettings();

		// Token: 0x040018AB RID: 6315
		private List<CustomController.pNZHKtCaUdHfCmZWrjAMBrvgJcmW> rFLOEPwuSYwIKtVxOisLIaPdnBkk = new List<CustomController.pNZHKtCaUdHfCmZWrjAMBrvgJcmW>(10);

		// Token: 0x040018AC RID: 6316
		[NonSerialized]
		private int YInlCsYBpzmtTrPtYExHbINnqtkvA = -1;

		// Token: 0x040018AD RID: 6317
		private Action ArewLzUYZsQlUcQtBsdUODdSghQl;

		// Token: 0x020003E7 RID: 999
		[Serializable]
		public class CreateCustomControllerSettings
		{
			// Token: 0x170008CF RID: 2255
			// (get) Token: 0x06002768 RID: 10088 RVA: 0x0002BB64 File Offset: 0x00029D64
			// (set) Token: 0x06002769 RID: 10089 RVA: 0x0002BB6C File Offset: 0x00029D6C
			public bool createCustomController
			{
				get
				{
					return this._createCustomController;
				}
				set
				{
					if (this._createCustomController == value)
					{
						return;
					}
					this._createCustomController = value;
				}
			}

			// Token: 0x170008D0 RID: 2256
			// (get) Token: 0x0600276A RID: 10090 RVA: 0x0002BB7F File Offset: 0x00029D7F
			// (set) Token: 0x0600276B RID: 10091 RVA: 0x0002BB87 File Offset: 0x00029D87
			public int customControllerSourceId
			{
				get
				{
					return this._customControllerSourceId;
				}
				set
				{
					this._customControllerSourceId = value;
				}
			}

			// Token: 0x170008D1 RID: 2257
			// (get) Token: 0x0600276C RID: 10092 RVA: 0x0002BB90 File Offset: 0x00029D90
			// (set) Token: 0x0600276D RID: 10093 RVA: 0x0002BB98 File Offset: 0x00029D98
			public int assignToPlayerId
			{
				get
				{
					return this._assignToPlayerId;
				}
				set
				{
					this._assignToPlayerId = value;
				}
			}

			// Token: 0x170008D2 RID: 2258
			// (get) Token: 0x0600276E RID: 10094 RVA: 0x0002BBA1 File Offset: 0x00029DA1
			// (set) Token: 0x0600276F RID: 10095 RVA: 0x0002BBA9 File Offset: 0x00029DA9
			public bool destroyCustomController
			{
				get
				{
					return this._destroyCustomController;
				}
				set
				{
					this._destroyCustomController = value;
				}
			}

			// Token: 0x040018AE RID: 6318
			[CustomObfuscation(rename = false)]
			[SerializeField]
			[Tooltip("If true, a new Custom Controller will be created. Otherwise, an existing Custom Controller will be found using the selector properties.")]
			private bool _createCustomController = true;

			// Token: 0x040018AF RID: 6319
			[CustomObfuscation(rename = false)]
			[SerializeField]
			[Tooltip("The source id of the Custom Controller to create. Get this from the Rewired Input Manager.")]
			private int _customControllerSourceId = -1;

			// Token: 0x040018B0 RID: 6320
			[CustomObfuscation(rename = false)]
			[SerializeField]
			[Tooltip("The Player that will be assigned this Custom Controller when it is created.")]
			private int _assignToPlayerId;

			// Token: 0x040018B1 RID: 6321
			[CustomObfuscation(rename = false)]
			[SerializeField]
			[Tooltip("If true, the Custom Controller created by this component will be destroyed when this component is destroyed.")]
			private bool _destroyCustomController = true;
		}

		// Token: 0x020003E8 RID: 1000
		private struct pNZHKtCaUdHfCmZWrjAMBrvgJcmW
		{
			// Token: 0x06002771 RID: 10097 RVA: 0x0002BBCF File Offset: 0x00029DCF
			public pNZHKtCaUdHfCmZWrjAMBrvgJcmW(CustomControllerElementSelector.ElementType A_1, int A_2, float A_3)
			{
				this.DPFNZeHgCAdhNLpdBOojEJNdIkGcA = A_1;
				this.oCzIRGJipmgzHcbPIOqpbAOWGBQm = A_2;
				this.tkanFLmeRPeexFzEtxjzudHDkIbNA = A_3;
			}

			// Token: 0x06002772 RID: 10098 RVA: 0x0002BBE6 File Offset: 0x00029DE6
			public pNZHKtCaUdHfCmZWrjAMBrvgJcmW(CustomControllerElementSelector.ElementType A_1, int A_2, bool A_3)
			{
				this.DPFNZeHgCAdhNLpdBOojEJNdIkGcA = A_1;
				this.oCzIRGJipmgzHcbPIOqpbAOWGBQm = A_2;
				this.tkanFLmeRPeexFzEtxjzudHDkIbNA = (A_3 ? 1f : 0f);
			}

			// Token: 0x06002773 RID: 10099 RVA: 0x0002BC0B File Offset: 0x00029E0B
			public bool HixJyTqeggDBImILEmCaGRxEFLjz(CustomControllerElementSelector.ElementType A_1, int A_2)
			{
				return this.DPFNZeHgCAdhNLpdBOojEJNdIkGcA == A_1 && this.oCzIRGJipmgzHcbPIOqpbAOWGBQm == A_2;
			}

			// Token: 0x06002774 RID: 10100 RVA: 0x0002BC21 File Offset: 0x00029E21
			public void rsdRbpYGHZUpHkNeYSsrbqAyjplp(float A_1)
			{
				this.tkanFLmeRPeexFzEtxjzudHDkIbNA = MathTools.MaxMagnitude(this.tkanFLmeRPeexFzEtxjzudHDkIbNA, A_1);
			}

			// Token: 0x06002775 RID: 10101 RVA: 0x0002BC35 File Offset: 0x00029E35
			public void rsdRbpYGHZUpHkNeYSsrbqAyjplp(bool A_1)
			{
				if (A_1)
				{
					this.tkanFLmeRPeexFzEtxjzudHDkIbNA = 1f;
				}
			}

			// Token: 0x040018B2 RID: 6322
			public CustomControllerElementSelector.ElementType DPFNZeHgCAdhNLpdBOojEJNdIkGcA;

			// Token: 0x040018B3 RID: 6323
			public int oCzIRGJipmgzHcbPIOqpbAOWGBQm;

			// Token: 0x040018B4 RID: 6324
			public float tkanFLmeRPeexFzEtxjzudHDkIbNA;
		}
	}
}
