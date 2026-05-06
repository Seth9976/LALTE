using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Rewired.Config;
using Rewired.Data.Mapping;
using Rewired.Interfaces;
using Rewired.Utils;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000044 RID: 68
	public abstract class Controller
	{
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600028E RID: 654 RVA: 0x00013028 File Offset: 0x00011228
		internal bool oCnTRzBDTYzAzijNlgJHqBWqPJeU
		{
			get
			{
				return this.zSZpHJQejnKrHlYnhliJDHirxBSt == ReInput.previousFrame;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600028F RID: 655 RVA: 0x00013037 File Offset: 0x00011237
		// (set) Token: 0x06000290 RID: 656 RVA: 0x0001305A File Offset: 0x0001125A
		public bool enabled
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return false;
				}
				return this.rxtlvrHnUnMbylxERfREDYZtKkxg;
			}
			set
			{
				this.WdzUUqMDtTDjtjbGkpzaMNTdEpoFA(value);
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000291 RID: 657 RVA: 0x00013064 File Offset: 0x00011264
		// (set) Token: 0x06000292 RID: 658 RVA: 0x0001308B File Offset: 0x0001128B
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

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000293 RID: 659 RVA: 0x00013094 File Offset: 0x00011294
		// (set) Token: 0x06000294 RID: 660 RVA: 0x000130BB File Offset: 0x000112BB
		public string tag
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return string.Empty;
				}
				return this._tag;
			}
			set
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				this._tag = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000295 RID: 661 RVA: 0x000130DE File Offset: 0x000112DE
		public string hardwareName
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return string.Empty;
				}
				return this._hardwareName;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000296 RID: 662 RVA: 0x00013105 File Offset: 0x00011305
		public ControllerType type
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return ControllerType.Keyboard;
				}
				return this._type;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000297 RID: 663 RVA: 0x00013128 File Offset: 0x00011328
		public Guid hardwareTypeGuid
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return Guid.Empty;
				}
				return this.uWTHzqvHitNGSXrSNRJmKzfnpnfX;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000298 RID: 664
		public abstract Guid deviceInstanceGuid { get; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000299 RID: 665 RVA: 0x0001314F File Offset: 0x0001134F
		public ControllerIdentifier identifier
		{
			get
			{
				return this.KcDotOjOsWQbvJhMsHtMQTnRaHr;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600029A RID: 666 RVA: 0x00013157 File Offset: 0x00011357
		// (set) Token: 0x0600029B RID: 667 RVA: 0x0001317A File Offset: 0x0001137A
		public bool isConnected
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return false;
				}
				return this._isConnected;
			}
			internal set
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				if (!value)
				{
					this.Disconnected();
					return;
				}
				this.Connected();
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600029C RID: 668 RVA: 0x000131A6 File Offset: 0x000113A6
		public string hardwareIdentifier
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return string.Empty;
				}
				return this._hardwareIdentifier;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600029D RID: 669 RVA: 0x000131CD File Offset: 0x000113CD
		public string mapTypeString
		{
			get
			{
				return this._type.ToString() + "Map";
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600029E RID: 670 RVA: 0x000131EA File Offset: 0x000113EA
		public int elementCount
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return 0;
				}
				return this.acTYCHyynJioaZYURtFjlFvWaewDA.Count;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600029F RID: 671 RVA: 0x00013212 File Offset: 0x00011412
		public int buttonCount
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return 0;
				}
				return this._buttonCount;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x00013235 File Offset: 0x00011435
		public IList<Controller.Element> Elements
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return EmptyObjects<Controller.Element>.EmptyReadOnlyIListT;
				}
				return this.ApUVMyRbJsWEuhCESfCibxUIZNdc;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0001325C File Offset: 0x0001145C
		public IList<Controller.CompoundElement> CompoundElements
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return EmptyObjects<Controller.CompoundElement>.EmptyReadOnlyIListT;
				}
				return this.zNuYxhlwOnSCendOdMOwupAIlzPu;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x00013283 File Offset: 0x00011483
		public IList<Controller.Button> Buttons
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return EmptyObjects<Controller.Button>.EmptyReadOnlyIListT;
				}
				return this.buttons_readOnly;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x000132AA File Offset: 0x000114AA
		public Controller.Extension extension
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return this.pOzQHFNghsxaWYhslJtrJkCHccVH;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x000132CD File Offset: 0x000114CD
		public IList<ControllerElementIdentifier> ElementIdentifiers
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return EmptyObjects<ControllerElementIdentifier>.EmptyReadOnlyIListT;
				}
				return this.jFRrwseBEkEHprWciuqausBhNhMQ.elementIdentifiers_readOnly;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x000132F9 File Offset: 0x000114F9
		public IList<ControllerElementIdentifier> ButtonElementIdentifiers
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return EmptyObjects<ControllerElementIdentifier>.EmptyReadOnlyIListT;
				}
				return this.jFRrwseBEkEHprWciuqausBhNhMQ.buttonElementIdentifiers_readOnly;
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060002A6 RID: 678 RVA: 0x00013325 File Offset: 0x00011525
		// (remove) Token: 0x060002A7 RID: 679 RVA: 0x0001333E File Offset: 0x0001153E
		internal event Action<bool> QKBdAtQikbcPVrOpFRViliafFLbG
		{
			add
			{
				this.bcKxKrBdqGiVjxdVHFzXtgGNjKUv = (Action<bool>)Delegate.Combine(this.bcKxKrBdqGiVjxdVHFzXtgGNjKUv, value);
			}
			remove
			{
				this.bcKxKrBdqGiVjxdVHFzXtgGNjKUv = (Action<bool>)Delegate.Remove(this.bcKxKrBdqGiVjxdVHFzXtgGNjKUv, value);
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0003BD20 File Offset: 0x00039F20
		internal Controller(int A_1, InputSource A_2, string A_3, string A_4, string A_5, ControllerType A_6, Guid A_7, int A_8, bool[] A_9, HardwareButtonInfo[] A_10, HardwareControllerMap_Game A_11, Controller.Extension A_12, ControllerDataUpdater A_13)
		{
			this.id = A_1;
			this.inputSource = A_2;
			this._type = A_6;
			this.uWTHzqvHitNGSXrSNRJmKzfnpnfX = A_7;
			this._buttonCount = A_8;
			this._name = A_3;
			this._hardwareName = A_4;
			this._hardwareIdentifier = A_5;
			this.SXmuuKnphwDgBhAKwmqzFkxqMfpib = A_13;
			this.jFRrwseBEkEHprWciuqausBhNhMQ = A_11;
			this.rxtlvrHnUnMbylxERfREDYZtKkxg = true;
			this.TJBlqEMqdAobgIXGnGqmmgxkkdye = ReInput.id;
			this.KsAtRomuqQtRvOktEQhdRsVwpxMo(A_12);
			this.acTYCHyynJioaZYURtFjlFvWaewDA = new List<Controller.Element>(A_8);
			this.ApUVMyRbJsWEuhCESfCibxUIZNdc = new ReadOnlyCollection<Controller.Element>(this.acTYCHyynJioaZYURtFjlFvWaewDA);
			this.TzRlxgnHZGaDxPoAQoHrMFQDiUKm = new List<Controller.CompoundElement>();
			this.zNuYxhlwOnSCendOdMOwupAIlzPu = new ReadOnlyCollection<Controller.CompoundElement>(this.TzRlxgnHZGaDxPoAQoHrMFQDiUKm);
			this.buttons = new Controller.Button[A_8];
			if (A_9 == null || A_9.Length < A_8)
			{
				for (int i = 0; i < A_8; i++)
				{
					this.buttons[i] = new Controller.Button(this, A_11.buttonElementIdentifierIds[i], "Button " + i.ToString(), false, (A_10 != null) ? A_10[i] : new HardwareButtonInfo());
					this.ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(this.buttons[i]);
				}
			}
			else
			{
				for (int j = 0; j < A_8; j++)
				{
					this.buttons[j] = new Controller.Button(this, A_11.buttonElementIdentifierIds[j], "Button " + j.ToString(), A_9[j], (A_10 != null) ? A_10[j] : new HardwareButtonInfo());
					this.ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(this.buttons[j]);
				}
			}
			this.buttons_readOnly = new ReadOnlyCollection<Controller.Button>(this.buttons);
			this.KbreRXFRgAcfpUfOQQxAUDAyluFE = EmptyObjects<IControllerTemplate>.array;
			this.KwxJYMJzTekpdkSOHXhAIqqMgQky = new ReadOnlyCollection<IControllerTemplate>(this.KbreRXFRgAcfpUfOQQxAUDAyluFE);
			this.Connected();
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00013357 File Offset: 0x00011557
		internal virtual void QQrJzAxiOhqbwnvVpdTFoYZtFTOQ()
		{
			this.KcDotOjOsWQbvJhMsHtMQTnRaHr = new ControllerIdentifier(this);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0003BECC File Offset: 0x0003A0CC
		public virtual Controller.Element GetElementById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			if (this.jFRrwseBEkEHprWciuqausBhNhMQ == null)
			{
				return null;
			}
			int buttonIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementIdentifierId);
			if (buttonIndex < 0)
			{
				return null;
			}
			return this.buttons[buttonIndex];
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0003BF1C File Offset: 0x0003A11C
		public virtual Controller.CompoundElement GetCompundElementById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			int count = this.TzRlxgnHZGaDxPoAQoHrMFQDiUKm.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.TzRlxgnHZGaDxPoAQoHrMFQDiUKm[i] != null && this.TzRlxgnHZGaDxPoAQoHrMFQDiUKm[i].id == elementIdentifierId)
				{
					return this.TzRlxgnHZGaDxPoAQoHrMFQDiUKm[i];
				}
			}
			return null;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00013365 File Offset: 0x00011565
		public int GetButtonIndexById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return -1;
			}
			return this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementIdentifierId);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0001338E File Offset: 0x0001158E
		public ControllerElementIdentifier GetElementIdentifierById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			return this.jFRrwseBEkEHprWciuqausBhNhMQ.GetElementIdentifierById(elementIdentifierId);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x000133B7 File Offset: 0x000115B7
		public virtual bool GetButton(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return index >= 0 && index < this._buttonCount && this.buttons[index].value;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x000133F0 File Offset: 0x000115F0
		public virtual bool GetButtonDown(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return index >= 0 && index < this._buttonCount && this.buttons[index].justPressed;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00013429 File Offset: 0x00011629
		public virtual bool GetButtonUp(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return index >= 0 && index < this._buttonCount && this.buttons[index].justReleased;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0003BF8C File Offset: 0x0003A18C
		public virtual bool GetButtonChanged(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return index >= 0 && index < this._buttonCount && this.buttons[index].value != this.buttons[index].valuePrev;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00013462 File Offset: 0x00011662
		public virtual bool GetButtonPrev(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return index >= 0 && index < this._buttonCount && this.buttons[index].valuePrev;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0001349B File Offset: 0x0001169B
		public virtual bool GetButtonDoublePressHold(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return this.GetButtonDoublePressHold(index, 0f);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x000134C4 File Offset: 0x000116C4
		public virtual bool GetButtonDoublePressHold(int index, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return index >= 0 && index < this._buttonCount && this.buttons[index].DoublePressedAndHeld(speed);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x000134FE File Offset: 0x000116FE
		public virtual bool GetButtonDoublePressDown(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return this.GetButtonDoublePressDown(index, 0f);
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00013527 File Offset: 0x00011727
		public virtual bool GetButtonDoublePressDown(int index, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return index >= 0 && index < this._buttonCount && this.buttons[index].JustDoublePressed(speed);
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0003BFE4 File Offset: 0x0003A1E4
		public virtual double GetButtonTimePressed(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (index < 0 || index >= this._buttonCount)
			{
				return 0.0;
			}
			return this.buttons[index].timePressed;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0003C038 File Offset: 0x0003A238
		public virtual double GetButtonTimeUnpressed(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (index < 0 || index >= this._buttonCount)
			{
				return 0.0;
			}
			return this.buttons[index].timeUnpressed;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0003C08C File Offset: 0x0003A28C
		public virtual double GetButtonLastTimePressed(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (index < 0 || index >= this._buttonCount)
			{
				return 0.0;
			}
			return this.buttons[index].lastTimePressed;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0003C0E0 File Offset: 0x0003A2E0
		public virtual double GetButtonLastTimeUnpressed(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (index < 0 || index >= this._buttonCount)
			{
				return 0.0;
			}
			return this.buttons[index].lastTimeUnpressed;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0003C134 File Offset: 0x0003A334
		public virtual bool GetAnyButton()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			for (int i = 0; i < this._buttonCount; i++)
			{
				if (this.buttons[i].value)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0003C180 File Offset: 0x0003A380
		public virtual bool GetAnyButtonDown()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			for (int i = 0; i < this._buttonCount; i++)
			{
				if (this.buttons[i].justPressed)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0003C1CC File Offset: 0x0003A3CC
		public virtual bool GetAnyButtonUp()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			for (int i = 0; i < this._buttonCount; i++)
			{
				if (this.buttons[i].justReleased)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0003C218 File Offset: 0x0003A418
		public virtual bool GetAnyButtonPrev()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			for (int i = 0; i < this._buttonCount; i++)
			{
				if (this.buttons[i].valuePrev)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0003C264 File Offset: 0x0003A464
		public virtual bool GetAnyButtonChanged()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			for (int i = 0; i < this._buttonCount; i++)
			{
				if (this.buttons[i].justChangedState)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0003C2B0 File Offset: 0x0003A4B0
		public virtual bool GetButtonById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			int buttonIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementIdentifierId);
			return buttonIndex >= 0 && buttonIndex < this._buttonCount && this.buttons[buttonIndex].value;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0003C304 File Offset: 0x0003A504
		public virtual bool GetButtonDownById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			int buttonIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementIdentifierId);
			return buttonIndex >= 0 && buttonIndex < this._buttonCount && this.buttons[buttonIndex].justPressed;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0003C358 File Offset: 0x0003A558
		public virtual bool GetButtonUpById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			int buttonIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementIdentifierId);
			return buttonIndex >= 0 && buttonIndex < this._buttonCount && this.buttons[buttonIndex].justReleased;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0003C3AC File Offset: 0x0003A5AC
		public virtual bool GetButtonDoublePressHoldById(int elementIdentifierId, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			int buttonIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementIdentifierId);
			return buttonIndex >= 0 && buttonIndex < this._buttonCount && this.buttons[buttonIndex].DoublePressedAndHeld(speed);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0003C400 File Offset: 0x0003A600
		public virtual bool GetButtonDoublePressDownById(int elementIdentifierId, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			int buttonIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementIdentifierId);
			return buttonIndex >= 0 && buttonIndex < this._buttonCount && this.buttons[buttonIndex].JustDoublePressed(speed);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0003C454 File Offset: 0x0003A654
		public virtual bool GetButtonDoublePressHoldById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			int buttonIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementIdentifierId);
			return this.GetButtonDoublePressHold(buttonIndex, 0f);
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0003C498 File Offset: 0x0003A698
		public virtual bool GetButtonDoublePressDownById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			int buttonIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementIdentifierId);
			return this.GetButtonDoublePressDown(buttonIndex, 0f);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0003C4DC File Offset: 0x0003A6DC
		public virtual bool GetButtonPrevById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			int buttonIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementIdentifierId);
			return buttonIndex >= 0 && buttonIndex < this._buttonCount && this.buttons[buttonIndex].valuePrev;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0003C530 File Offset: 0x0003A730
		public virtual double GetButtonTimePressedById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			int buttonIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementIdentifierId);
			if (buttonIndex < 0 || buttonIndex >= this._buttonCount)
			{
				return 0.0;
			}
			return this.buttons[buttonIndex].timePressed;
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0003C594 File Offset: 0x0003A794
		public virtual double GetButtonTimeUnpressedById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			int buttonIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementIdentifierId);
			if (buttonIndex < 0 || buttonIndex >= this._buttonCount)
			{
				return 0.0;
			}
			return this.buttons[buttonIndex].timeUnpressed;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0003C5F8 File Offset: 0x0003A7F8
		public virtual double GetButtonLastTimePressedById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			int buttonIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementIdentifierId);
			if (buttonIndex < 0 || buttonIndex >= this._buttonCount)
			{
				return 0.0;
			}
			return this.buttons[buttonIndex].lastTimePressed;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0003C65C File Offset: 0x0003A85C
		public virtual double GetButtonLastTimeUnpressedById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			int buttonIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementIdentifierId);
			if (buttonIndex < 0 || buttonIndex >= this._buttonCount)
			{
				return 0.0;
			}
			return this.buttons[buttonIndex].lastTimeUnpressed;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00013561 File Offset: 0x00011761
		public virtual ControllerPollingInfo PollForFirstElement()
		{
			return this.PollForFirstButton();
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00013569 File Offset: 0x00011769
		public virtual ControllerPollingInfo PollForFirstElementDown()
		{
			return this.PollForFirstButtonDown();
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0003C6C0 File Offset: 0x0003A8C0
		public virtual ControllerPollingInfo PollForFirstButton()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
			}
			this.UpdatePollingFrameTracking();
			for (int i = 0; i < this._buttonCount; i++)
			{
				int num;
				if (this.fhFIqctKXbBHJOOSjoDSfZXYrIkS(i, out num))
				{
					return new ControllerPollingInfo(true, -1, this.id, this._name, this._type, ControllerElementType.Button, i, Pole.Positive, this.jFRrwseBEkEHprWciuqausBhNhMQ.GetElementIdentifierName(num), num, KeyCode.None);
				}
			}
			return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0003C740 File Offset: 0x0003A940
		public virtual ControllerPollingInfo PollForFirstButtonDown()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
			}
			this.UpdatePollingFrameTracking();
			for (int i = 0; i < this._buttonCount; i++)
			{
				int num;
				if (this.tNWRAUgwKchLSpVcHLHDgiiFwoIi(i, out num))
				{
					return new ControllerPollingInfo(true, -1, this.id, this._name, this._type, ControllerElementType.Button, i, Pole.Positive, this.jFRrwseBEkEHprWciuqausBhNhMQ.GetElementIdentifierName(num), num, KeyCode.None);
				}
			}
			return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00013571 File Offset: 0x00011771
		public virtual IEnumerable<ControllerPollingInfo> PollForAllElements()
		{
			return this.PollForAllButtons();
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00013579 File Offset: 0x00011779
		public virtual IEnumerable<ControllerPollingInfo> PollForAllElementsDown()
		{
			return this.PollForAllButtonsDown();
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00013581 File Offset: 0x00011781
		public virtual IEnumerable<ControllerPollingInfo> PollForAllButtons()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			this.UpdatePollingFrameTracking();
			int num2;
			for (int i = 0; i < this._buttonCount; i = num2 + 1)
			{
				int num;
				if (this.fhFIqctKXbBHJOOSjoDSfZXYrIkS(i, out num))
				{
					yield return new ControllerPollingInfo(true, -1, this.id, this._name, this._type, ControllerElementType.Button, i, Pole.Positive, this.jFRrwseBEkEHprWciuqausBhNhMQ.GetElementIdentifierName(num), num, KeyCode.None);
				}
				num2 = i;
			}
			yield break;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00013591 File Offset: 0x00011791
		public virtual IEnumerable<ControllerPollingInfo> PollForAllButtonsDown()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			this.UpdatePollingFrameTracking();
			int num2;
			for (int i = 0; i < this._buttonCount; i = num2 + 1)
			{
				int num;
				if (this.tNWRAUgwKchLSpVcHLHDgiiFwoIi(i, out num))
				{
					yield return new ControllerPollingInfo(true, -1, this.id, this._name, this._type, ControllerElementType.Button, i, Pole.Positive, this.jFRrwseBEkEHprWciuqausBhNhMQ.GetElementIdentifierName(num), num, KeyCode.None);
				}
				num2 = i;
			}
			yield break;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0003C7C0 File Offset: 0x0003A9C0
		private bool fhFIqctKXbBHJOOSjoDSfZXYrIkS(int A_1, out int A_2)
		{
			A_2 = -1;
			if (!this.buttons[A_1].value || this.buttons[A_1].rGWbLEMDRvSjsYVIbsDsbEoIrnsH._excludeFromPolling)
			{
				return false;
			}
			A_2 = this.jFRrwseBEkEHprWciuqausBhNhMQ.buttonElementIdentifierIds[A_1];
			return A_2 >= 0;
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0003C814 File Offset: 0x0003AA14
		private bool tNWRAUgwKchLSpVcHLHDgiiFwoIi(int A_1, out int A_2)
		{
			A_2 = -1;
			if (!this.buttons[A_1].justPressed || this.buttons[A_1].rGWbLEMDRvSjsYVIbsDsbEoIrnsH._excludeFromPolling)
			{
				return false;
			}
			A_2 = this.jFRrwseBEkEHprWciuqausBhNhMQ.buttonElementIdentifierIds[A_1];
			return A_2 >= 0;
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0003C868 File Offset: 0x0003AA68
		protected void UpdatePollingFrameTracking()
		{
			if (this.iFPPINgsHHVKkpwsIltnqBFypJIl == ReInput.currentFrame)
			{
				return;
			}
			this.zSZpHJQejnKrHlYnhliJDHirxBSt = this.iFPPINgsHHVKkpwsIltnqBFypJIl;
			this.iFPPINgsHHVKkpwsIltnqBFypJIl = ReInput.currentFrame;
			if (!this.oCnTRzBDTYzAzijNlgJHqBWqPJeU)
			{
				if (this.fmZyNaYGDuWPooeoKXRAcfmNnZCt == 4294967295U)
				{
					this.fmZyNaYGDuWPooeoKXRAcfmNnZCt = 0U;
					return;
				}
				this.fmZyNaYGDuWPooeoKXRAcfmNnZCt += 1U;
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000135A1 File Offset: 0x000117A1
		public virtual double GetLastTimeActive()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			return this.GetLastTimeActive(false);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x000135CD File Offset: 0x000117CD
		public virtual double GetLastTimeActive(bool useRawValues)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			return this.GetLastTimeAnyButtonPressed();
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x000135F8 File Offset: 0x000117F8
		public virtual double GetLastTimeAnyElementChanged()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			return this.GetLastTimeAnyElementChanged(false);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00013624 File Offset: 0x00011824
		public virtual double GetLastTimeAnyElementChanged(bool useRawValues)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			return this.GetLastTimeAnyButtonChanged();
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0003C8C4 File Offset: 0x0003AAC4
		public double GetLastTimeAnyButtonPressed()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (this.buttons == null)
			{
				return 0.0;
			}
			double num = 0.0;
			for (int i = 0; i < this.buttons.Length; i++)
			{
				double lastTimePressed = this.buttons[i].lastTimePressed;
				if (lastTimePressed > num)
				{
					num = lastTimePressed;
				}
			}
			return num;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0003C938 File Offset: 0x0003AB38
		public double GetLastTimeAnyButtonChanged()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (this.buttons == null)
			{
				return 0.0;
			}
			double num = 0.0;
			for (int i = 0; i < this.buttons.Length; i++)
			{
				double lastTimeStateChanged = this.buttons[i].lastTimeStateChanged;
				if (lastTimeStateChanged > num)
				{
					num = lastTimeStateChanged;
				}
			}
			return num;
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0003C9AC File Offset: 0x0003ABAC
		public T GetExtension<T>() where T : class
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return default(T);
			}
			return this.pOzQHFNghsxaWYhslJtrJkCHccVH as T;
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002DE RID: 734 RVA: 0x0001364F File Offset: 0x0001184F
		public IList<IControllerTemplate> Templates
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return EmptyObjects<IControllerTemplate>.EmptyReadOnlyIListT;
				}
				return this.KwxJYMJzTekpdkSOHXhAIqqMgQky;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002DF RID: 735 RVA: 0x00013676 File Offset: 0x00011876
		public int templateCount
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return 0;
				}
				return this.KbreRXFRgAcfpUfOQQxAUDAyluFE.Length;
			}
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0003C9EC File Offset: 0x0003ABEC
		public IControllerTemplate GetTemplate(Guid typeGuid)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			for (int i = 0; i < this.KbreRXFRgAcfpUfOQQxAUDAyluFE.Length; i++)
			{
				if (this.KbreRXFRgAcfpUfOQQxAUDAyluFE[i].typeGuid == typeGuid)
				{
					return this.KbreRXFRgAcfpUfOQQxAUDAyluFE[i];
				}
			}
			return null;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0003CA48 File Offset: 0x0003AC48
		public IControllerTemplate GetTemplate(Type type)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			for (int i = 0; i < this.KbreRXFRgAcfpUfOQQxAUDAyluFE.Length; i++)
			{
				if (ReflectionTools.DoesTypeImplement(this.KbreRXFRgAcfpUfOQQxAUDAyluFE[i].GetType(), type))
				{
					return this.KbreRXFRgAcfpUfOQQxAUDAyluFE[i];
				}
			}
			return null;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0003CAA4 File Offset: 0x0003ACA4
		public T GetTemplate<T>() where T : class
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return default(T);
			}
			for (int i = 0; i < this.KbreRXFRgAcfpUfOQQxAUDAyluFE.Length; i++)
			{
				if (this.KbreRXFRgAcfpUfOQQxAUDAyluFE[i] is T)
				{
					return this.KbreRXFRgAcfpUfOQQxAUDAyluFE[i] as T;
				}
			}
			return default(T);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0003CB1C File Offset: 0x0003AD1C
		public bool ImplementsTemplate(Guid typeGuid)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			for (int i = 0; i < this.KbreRXFRgAcfpUfOQQxAUDAyluFE.Length; i++)
			{
				if (this.KbreRXFRgAcfpUfOQQxAUDAyluFE[i].typeGuid == typeGuid)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0003CB70 File Offset: 0x0003AD70
		public bool ImplementsTemplate(Type type)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			for (int i = 0; i < this.KbreRXFRgAcfpUfOQQxAUDAyluFE.Length; i++)
			{
				if (ReflectionTools.DoesTypeImplement(this.KbreRXFRgAcfpUfOQQxAUDAyluFE[i].GetType(), type))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0001369B File Offset: 0x0001189B
		public bool ImplementsTemplate<T>() where T : class
		{
			return this.ImplementsTemplate(typeof(T));
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x000136AD File Offset: 0x000118AD
		internal void XoRDUvaDPERMkTAWMxCTGyYyBfhS(IControllerTemplate[] A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			this.KbreRXFRgAcfpUfOQQxAUDAyluFE = A_1;
			this.KwxJYMJzTekpdkSOHXhAIqqMgQky = new ReadOnlyCollection<IControllerTemplate>(this.KbreRXFRgAcfpUfOQQxAUDAyluFE);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0003CBD4 File Offset: 0x0003ADD4
		internal virtual void OicMCWIVGBeRHNWpUanMWQUIFeoy(UpdateLoopType A_1)
		{
			bool flag = ReInput.IsInputAllowed(this._type);
			int buttonCount = this._buttonCount;
			if (flag)
			{
				for (int i = 0; i < buttonCount; i++)
				{
					if (this.buttons[i].KZLaYbtGueFsRhVpmmAGpmxOKmCvA <= 0)
					{
						this.buttons[i].omLoNjSdvJomxtDINazTcOlWPflHA(A_1, i, this.SXmuuKnphwDgBhAKwmqzFkxqMfpib);
					}
				}
			}
			else
			{
				for (int j = 0; j < buttonCount; j++)
				{
					if (this.buttons[j].KZLaYbtGueFsRhVpmmAGpmxOKmCvA <= 0)
					{
						this.buttons[j].vUjbNHgTaqIYbZKIodCqbxUaiYrqA(A_1);
					}
				}
			}
			if (this.pOzQHFNghsxaWYhslJtrJkCHccVH != null)
			{
				this.pOzQHFNghsxaWYhslJtrJkCHccVH.UpdateData(A_1);
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x000136CB File Offset: 0x000118CB
		internal virtual ButtonStateFlags EhOIcvjPKJgeWFWNEAJRQEmrcEdgA(int A_1)
		{
			if (A_1 < 0 || A_1 >= this._buttonCount)
			{
				return ButtonStateFlags.Off;
			}
			return this.buttons[A_1].NVoGKiIYCkGeylTQpHurLOLZFlAOA;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x000136E9 File Offset: 0x000118E9
		internal void KsAtRomuqQtRvOktEQhdRsVwpxMo(Controller.Extension A_1)
		{
			if (A_1 == null)
			{
				this.pOzQHFNghsxaWYhslJtrJkCHccVH = null;
				return;
			}
			if (this.pOzQHFNghsxaWYhslJtrJkCHccVH != null)
			{
				this.GNRnLMutpiahZEJyvnIpcuixlMP(A_1);
				return;
			}
			A_1.SetController(this);
			this.pOzQHFNghsxaWYhslJtrJkCHccVH = A_1.Clone();
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00013719 File Offset: 0x00011919
		internal void GNRnLMutpiahZEJyvnIpcuixlMP(Controller.Extension A_1)
		{
			if (this.pOzQHFNghsxaWYhslJtrJkCHccVH != null)
			{
				this.pOzQHFNghsxaWYhslJtrJkCHccVH.SetSource(A_1);
				this.pOzQHFNghsxaWYhslJtrJkCHccVH.SetController(this);
				if (A_1 != null)
				{
					A_1.SetController(this);
					return;
				}
			}
			else
			{
				this.KsAtRomuqQtRvOktEQhdRsVwpxMo(A_1);
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0003CC68 File Offset: 0x0003AE68
		internal virtual void XAirnyQMgVEOfKycQSuOAyFtPbzG()
		{
			for (int i = 0; i < this._buttonCount; i++)
			{
				if (this.buttons[i] != null)
				{
					this.buttons[i].Reset();
				}
			}
			if (this.SXmuuKnphwDgBhAKwmqzFkxqMfpib != null)
			{
				this.SXmuuKnphwDgBhAKwmqzFkxqMfpib.ClearData();
			}
			if (this.pOzQHFNghsxaWYhslJtrJkCHccVH != null)
			{
				this.pOzQHFNghsxaWYhslJtrJkCHccVH.Clear();
			}
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0001374D File Offset: 0x0001194D
		internal virtual bool WdzUUqMDtTDjtjbGkpzaMNTdEpoFA(bool A_1)
		{
			if (this.rxtlvrHnUnMbylxERfREDYZtKkxg == A_1)
			{
				return false;
			}
			if (!A_1)
			{
				this.XAirnyQMgVEOfKycQSuOAyFtPbzG();
			}
			this.rxtlvrHnUnMbylxERfREDYZtKkxg = A_1;
			if (this.bcKxKrBdqGiVjxdVHFzXtgGNjKUv != null)
			{
				this.bcKxKrBdqGiVjxdVHFzXtgGNjKUv.Invoke(A_1);
			}
			return true;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0003CCC4 File Offset: 0x0003AEC4
		internal virtual void oFwEfFgnmlESdpkpOewmfVhuuCKJ(ControllerMap A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			A_1.controllerId = this.id;
			IList<ActionElementMap> buttonMaps = A_1.ButtonMaps;
			for (int i = 0; i < buttonMaps.Count; i++)
			{
				this.KCPUtbEmKNFoZAkoxilSEpINlBaCA(A_1, buttonMaps[i]);
			}
			for (int j = buttonMaps.Count - 1; j >= 0; j--)
			{
				if (buttonMaps[j].elementIndex < 0)
				{
					A_1.DeleteElementMap(buttonMaps[j].HmgGGbdglhzdnCdelKEWIQOfpoRbc);
				}
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0001377F File Offset: 0x0001197F
		internal virtual void KCPUtbEmKNFoZAkoxilSEpINlBaCA(ControllerMap A_1, ActionElementMap A_2)
		{
			if (A_2 == null)
			{
				return;
			}
			if (A_2._elementType != ControllerElementType.Button)
			{
				return;
			}
			A_2.ooaKGGgAtqXRxOiqOJCJQwAmxMUg(A_1);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0003CD3C File Offset: 0x0003AF3C
		internal bool RltKHyChtsftmkkpzbPNflXyNFnL(ActionElementMap A_1, int A_2, out float A_3, out bool A_4)
		{
			A_4 = false;
			A_3 = 0f;
			if (A_2 != A_1._actionId)
			{
				return false;
			}
			int kqwXGEWavZsSiXfNxwxbVwhwPtzs = A_1.KqwXGEWavZsSiXfNxwxbVwhwPtzs;
			if (kqwXGEWavZsSiXfNxwxbVwhwPtzs < 0 || kqwXGEWavZsSiXfNxwxbVwhwPtzs >= this._buttonCount)
			{
				return false;
			}
			A_4 = this.buttons[kqwXGEWavZsSiXfNxwxbVwhwPtzs].yKKkPBHlauiNrpfydflkcaVnZkHX;
			float num;
			if (A_4)
			{
				num = this.buttons[kqwXGEWavZsSiXfNxwxbVwhwPtzs].pressure;
			}
			else
			{
				num = (this.buttons[kqwXGEWavZsSiXfNxwxbVwhwPtzs].value ? 1f : 0f);
			}
			if (num > 0f)
			{
				if (A_1._elementType == ControllerElementType.Button)
				{
					if (A_1._axisContribution == Pole.Negative)
					{
						num *= -1f;
					}
				}
				else if (A_1._elementType == ControllerElementType.Axis)
				{
					if (A_1._axisRange == AxisRange.Full)
					{
						if (A_1._invert)
						{
							num *= -1f;
						}
					}
					else if (A_1._axisContribution == Pole.Negative)
					{
						num *= -1f;
					}
				}
			}
			A_3 = num;
			return true;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0003CE14 File Offset: 0x0003B014
		internal bool RltKHyChtsftmkkpzbPNflXyNFnL(ActionElementMap A_1, int A_2, bool A_3, out float A_4)
		{
			A_4 = 0f;
			if (A_2 != A_1._actionId)
			{
				return false;
			}
			float num = (A_3 ? 1f : 0f);
			if (num > 0f)
			{
				if (A_1._elementType == ControllerElementType.Button)
				{
					if (A_1._axisContribution == Pole.Negative)
					{
						num *= -1f;
					}
				}
				else if (A_1._elementType == ControllerElementType.Axis)
				{
					if (A_1._axisRange == AxisRange.Full)
					{
						if (A_1._invert)
						{
							num *= -1f;
						}
					}
					else if (A_1._axisContribution == Pole.Negative)
					{
						num *= -1f;
					}
				}
			}
			A_4 = num;
			return true;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00013796 File Offset: 0x00011996
		internal void ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(Controller.Element A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			ListTools.AddIfUnique<Controller.Element>(this.acTYCHyynJioaZYURtFjlFvWaewDA, A_1);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x000137A9 File Offset: 0x000119A9
		internal void lAnEKMKWhzCTolofBLMXEuxNuhwFb(Controller.CompoundElement A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			ListTools.AddIfUnique<Controller.CompoundElement>(this.TzRlxgnHZGaDxPoAQoHrMFQDiUKm, A_1);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x000137BC File Offset: 0x000119BC
		internal virtual Guid sdjPCvxWycFRDjzOSRjkZoBuZmuF()
		{
			return Guid.Empty;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x000137C3 File Offset: 0x000119C3
		internal virtual void yuxFwDYZDuwBWZsetVEiiRAABbtN(bool A_1)
		{
			if (!A_1 && !ReInput.IsInputAllowed(this._type) && this.pOzQHFNghsxaWYhslJtrJkCHccVH != null)
			{
				this.pOzQHFNghsxaWYhslJtrJkCHccVH.Clear();
			}
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x000137E8 File Offset: 0x000119E8
		protected virtual void Connected()
		{
			this._isConnected = true;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x000137F1 File Offset: 0x000119F1
		protected virtual void Disconnected()
		{
			this._isConnected = false;
			if (this.SXmuuKnphwDgBhAKwmqzFkxqMfpib != null)
			{
				this.SXmuuKnphwDgBhAKwmqzFkxqMfpib.ClearData();
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0001380D File Offset: 0x00011A0D
		internal static Func<Controller, Guid, bool> hndrZWxCrbzENUfKohzZwAAWrPzs
		{
			get
			{
				Func<Controller, Guid, bool> func;
				if ((func = Controller.rdKzlGFbOnARpaQHtqiUaftxtuPGA) == null)
				{
					func = (Controller.rdKzlGFbOnARpaQHtqiUaftxtuPGA = new Func<Controller, Guid, bool>(Controller.moRJlUiHYaXAwWNeXsunQgFhmCKg.<>9.fnevCkcUbdvXOwfOiwyXpzWrTUXX));
				}
				return func;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x0001383D File Offset: 0x00011A3D
		internal static Func<Controller, Type, bool> NGmnGdqNKzVwoKJwTYAQXCOvsIYb
		{
			get
			{
				Func<Controller, Type, bool> func;
				if ((func = Controller.qEmALlMeHIFgNaUZXPnAsgDvOGwI) == null)
				{
					func = (Controller.qEmALlMeHIFgNaUZXPnAsgDvOGwI = new Func<Controller, Type, bool>(Controller.moRJlUiHYaXAwWNeXsunQgFhmCKg.<>9.UUiODtglvtlycnrCZqNcKLgBiJnk));
				}
				return func;
			}
		}

		// Token: 0x04000277 RID: 631
		public readonly int id;

		// Token: 0x04000278 RID: 632
		protected string _tag;

		// Token: 0x04000279 RID: 633
		protected string _name;

		// Token: 0x0400027A RID: 634
		protected string _hardwareName;

		// Token: 0x0400027B RID: 635
		protected readonly ControllerType _type;

		// Token: 0x0400027C RID: 636
		internal readonly Guid uWTHzqvHitNGSXrSNRJmKzfnpnfX;

		// Token: 0x0400027D RID: 637
		protected string _hardwareIdentifier;

		// Token: 0x0400027E RID: 638
		protected bool _isConnected;

		// Token: 0x0400027F RID: 639
		private Controller.Extension pOzQHFNghsxaWYhslJtrJkCHccVH;

		// Token: 0x04000280 RID: 640
		private bool rxtlvrHnUnMbylxERfREDYZtKkxg;

		// Token: 0x04000281 RID: 641
		private ControllerIdentifier KcDotOjOsWQbvJhMsHtMQTnRaHr;

		// Token: 0x04000282 RID: 642
		internal int TJBlqEMqdAobgIXGnGqmmgxkkdye;

		// Token: 0x04000283 RID: 643
		protected readonly int _buttonCount;

		// Token: 0x04000284 RID: 644
		protected readonly Controller.Button[] buttons;

		// Token: 0x04000285 RID: 645
		protected readonly ReadOnlyCollection<Controller.Button> buttons_readOnly;

		// Token: 0x04000286 RID: 646
		private readonly IList<Controller.Element> acTYCHyynJioaZYURtFjlFvWaewDA;

		// Token: 0x04000287 RID: 647
		private readonly ReadOnlyCollection<Controller.Element> ApUVMyRbJsWEuhCESfCibxUIZNdc;

		// Token: 0x04000288 RID: 648
		private readonly IList<Controller.CompoundElement> TzRlxgnHZGaDxPoAQoHrMFQDiUKm;

		// Token: 0x04000289 RID: 649
		private readonly ReadOnlyCollection<Controller.CompoundElement> zNuYxhlwOnSCendOdMOwupAIlzPu;

		// Token: 0x0400028A RID: 650
		[CustomObfuscation(rename = false)]
		internal readonly InputSource inputSource;

		// Token: 0x0400028B RID: 651
		internal readonly ControllerDataUpdater SXmuuKnphwDgBhAKwmqzFkxqMfpib;

		// Token: 0x0400028C RID: 652
		internal readonly HardwareControllerMap_Game jFRrwseBEkEHprWciuqausBhNhMQ;

		// Token: 0x0400028D RID: 653
		internal uint fmZyNaYGDuWPooeoKXRAcfmNnZCt;

		// Token: 0x0400028E RID: 654
		private uint zSZpHJQejnKrHlYnhliJDHirxBSt;

		// Token: 0x0400028F RID: 655
		private uint iFPPINgsHHVKkpwsIltnqBFypJIl;

		// Token: 0x04000290 RID: 656
		private Action<bool> bcKxKrBdqGiVjxdVHFzXtgGNjKUv;

		// Token: 0x04000291 RID: 657
		private IControllerTemplate[] KbreRXFRgAcfpUfOQQxAUDAyluFE;

		// Token: 0x04000292 RID: 658
		private ReadOnlyCollection<IControllerTemplate> KwxJYMJzTekpdkSOHXhAIqqMgQky;

		// Token: 0x04000293 RID: 659
		private static Func<Controller, Guid, bool> rdKzlGFbOnARpaQHtqiUaftxtuPGA;

		// Token: 0x04000294 RID: 660
		private static Func<Controller, Type, bool> qEmALlMeHIFgNaUZXPnAsgDvOGwI;

		// Token: 0x02000045 RID: 69
		public abstract class Element
		{
			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x060002F9 RID: 761 RVA: 0x0003CEA0 File Offset: 0x0003B0A0
			public ControllerElementIdentifier elementIdentifier
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					ControllerElementIdentifier elementIdentifierById = this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb.GetElementIdentifierById(this.id);
					if (elementIdentifierById == null)
					{
						return ControllerElementIdentifier.BlankReadOnly;
					}
					return elementIdentifierById;
				}
			}

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x060002FA RID: 762 RVA: 0x0001386D File Offset: 0x00011A6D
			public bool isMemberElement
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return this.KZLaYbtGueFsRhVpmmAGpmxOKmCvA > 0;
				}
			}

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x060002FB RID: 763 RVA: 0x00013893 File Offset: 0x00011A93
			public Controller.CompoundElement compoundElement
			{
				get
				{
					return this.yNNrnGLTFofaLdDJfHJNAOEFQhBj;
				}
			}

			// Token: 0x060002FC RID: 764 RVA: 0x0001389B File Offset: 0x00011A9B
			internal Element(Controller A_1, int A_2, string A_3, ControllerElementType A_4)
			{
				this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb = A_1;
				this.id = A_2;
				this.name = A_3;
				this.type = A_4;
				this.TJBlqEMqdAobgIXGnGqmmgxkkdye = ReInput.id;
			}

			// Token: 0x060002FD RID: 765 RVA: 0x000138CB File Offset: 0x00011ACB
			public void Reset()
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				if (this.lwSshnGVxDLnPtpYLwbdzexETVLN != null)
				{
					this.lwSshnGVxDLnPtpYLwbdzexETVLN.uaQAiMSRTNHttQZtFveCeMbunbih();
				}
			}

			// Token: 0x060002FE RID: 766 RVA: 0x000138FA File Offset: 0x00011AFA
			internal void hDosGVdpoGejXhdcNlQgtcpasVSnA(Controller.CompoundElement A_1)
			{
				if (this.KZLaYbtGueFsRhVpmmAGpmxOKmCvA > 0)
				{
					Logger.LogWarning("This element is already a member of a compound element! This is not supported. Resulting values may be unpredictable.");
				}
				this.KZLaYbtGueFsRhVpmmAGpmxOKmCvA++;
				if (this.yNNrnGLTFofaLdDJfHJNAOEFQhBj != null)
				{
					this.yNNrnGLTFofaLdDJfHJNAOEFQhBj = A_1;
				}
			}

			// Token: 0x060002FF RID: 767 RVA: 0x0001392C File Offset: 0x00011B2C
			internal void KvOdpSlWVeDOKqCtYONrJriMlzLL(Controller.CompoundElement A_1)
			{
				if (this.KZLaYbtGueFsRhVpmmAGpmxOKmCvA == 0)
				{
					Logger.LogWarning("This element is not a member of a compound element!");
					this.KZLaYbtGueFsRhVpmmAGpmxOKmCvA = 0;
					return;
				}
				this.KZLaYbtGueFsRhVpmmAGpmxOKmCvA--;
				if (this.yNNrnGLTFofaLdDJfHJNAOEFQhBj == A_1)
				{
					this.yNNrnGLTFofaLdDJfHJNAOEFQhBj = null;
				}
			}

			// Token: 0x04000295 RID: 661
			public readonly int id;

			// Token: 0x04000296 RID: 662
			public readonly string name;

			// Token: 0x04000297 RID: 663
			public readonly ControllerElementType type;

			// Token: 0x04000298 RID: 664
			internal Controller.Element.ALgOhmFndYjukgyrtOKVnKFpOKBNA lwSshnGVxDLnPtpYLwbdzexETVLN;

			// Token: 0x04000299 RID: 665
			internal int KZLaYbtGueFsRhVpmmAGpmxOKmCvA;

			// Token: 0x0400029A RID: 666
			internal Controller jrvcFGeRdgfvwnPUNnLhWOITJfOgb;

			// Token: 0x0400029B RID: 667
			internal readonly int TJBlqEMqdAobgIXGnGqmmgxkkdye;

			// Token: 0x0400029C RID: 668
			private Controller.CompoundElement yNNrnGLTFofaLdDJfHJNAOEFQhBj;

			// Token: 0x02000046 RID: 70
			internal abstract class ALgOhmFndYjukgyrtOKVnKFpOKBNA
			{
				// Token: 0x170000BA RID: 186
				// (get) Token: 0x06000300 RID: 768 RVA: 0x00013966 File Offset: 0x00011B66
				public IList<Controller.Element.ALgOhmFndYjukgyrtOKVnKFpOKBNA.RvhyRCiOAhMBnBmsbXIBkzhHOOOm> EcpryeIfWozoKDJzyHlmybaboLny
				{
					get
					{
						return this.qnTvYQjhsbiisgcyPpPqWRGIDQcq;
					}
				}

				// Token: 0x170000BB RID: 187
				// (set) Token: 0x06000301 RID: 769 RVA: 0x0003CEE4 File Offset: 0x0003B0E4
				public UpdateLoopType KxicVKTPQnFXDetMJfdEBYeaywGdc
				{
					set
					{
						if (this.bJRbRiRNYoJKNadSAiNBEdpkBUFx == (int)value)
						{
							return;
						}
						this.bJRbRiRNYoJKNadSAiNBEdpkBUFx = (int)value;
						this.hkiZjHxwdfxkUuPzzdczkVNkQyIHA = this.ilqBRPptYqpLxmvRvJCYOftcdQneA[(int)value];
						this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = this.EvACroGDNDQSusebwItbQihMLBfJA[this.hkiZjHxwdfxkUuPzzdczkVNkQyIHA];
					}
				}

				// Token: 0x06000302 RID: 770 RVA: 0x0003CF28 File Offset: 0x0003B128
				public ALgOhmFndYjukgyrtOKVnKFpOKBNA(UpdateLoopSetting A_1)
				{
					this.ilqBRPptYqpLxmvRvJCYOftcdQneA = new int[3];
					this.ctYGayjfshQsOqgpcPMSUfXMfDTHb = 0;
					using (TempListPool.TList<UpdateLoopType> tlist = TempListPool.GetTList<UpdateLoopType>(3))
					{
						List<UpdateLoopType> list = tlist.list;
						EnumConverter.ToUpdateLoopTypes(A_1, list);
						for (int i = 0; i < list.Count; i++)
						{
							this.ilqBRPptYqpLxmvRvJCYOftcdQneA[(int)list[i]] = this.ctYGayjfshQsOqgpcPMSUfXMfDTHb;
							this.ctYGayjfshQsOqgpcPMSUfXMfDTHb++;
						}
					}
					this.EvACroGDNDQSusebwItbQihMLBfJA = new Controller.Element.ALgOhmFndYjukgyrtOKVnKFpOKBNA.RvhyRCiOAhMBnBmsbXIBkzhHOOOm[this.ctYGayjfshQsOqgpcPMSUfXMfDTHb];
					this.qnTvYQjhsbiisgcyPpPqWRGIDQcq = new ReadOnlyCollection<Controller.Element.ALgOhmFndYjukgyrtOKVnKFpOKBNA.RvhyRCiOAhMBnBmsbXIBkzhHOOOm>(this.EvACroGDNDQSusebwItbQihMLBfJA);
				}

				// Token: 0x06000303 RID: 771 RVA: 0x0003CFDC File Offset: 0x0003B1DC
				public void uaQAiMSRTNHttQZtFveCeMbunbih()
				{
					for (int i = 0; i < this.ctYGayjfshQsOqgpcPMSUfXMfDTHb; i++)
					{
						this.EvACroGDNDQSusebwItbQihMLBfJA[i].uaQAiMSRTNHttQZtFveCeMbunbih();
					}
				}

				// Token: 0x0400029D RID: 669
				protected readonly int ctYGayjfshQsOqgpcPMSUfXMfDTHb;

				// Token: 0x0400029E RID: 670
				protected readonly int[] ilqBRPptYqpLxmvRvJCYOftcdQneA;

				// Token: 0x0400029F RID: 671
				protected Controller.Element.ALgOhmFndYjukgyrtOKVnKFpOKBNA.RvhyRCiOAhMBnBmsbXIBkzhHOOOm[] EvACroGDNDQSusebwItbQihMLBfJA;

				// Token: 0x040002A0 RID: 672
				public Controller.Element.ALgOhmFndYjukgyrtOKVnKFpOKBNA.RvhyRCiOAhMBnBmsbXIBkzhHOOOm VRdhmsDTgHDxxhMhuNwmSoLJNySB;

				// Token: 0x040002A1 RID: 673
				private int hkiZjHxwdfxkUuPzzdczkVNkQyIHA;

				// Token: 0x040002A2 RID: 674
				public int bJRbRiRNYoJKNadSAiNBEdpkBUFx = -1;

				// Token: 0x040002A3 RID: 675
				protected ReadOnlyCollection<Controller.Element.ALgOhmFndYjukgyrtOKVnKFpOKBNA.RvhyRCiOAhMBnBmsbXIBkzhHOOOm> qnTvYQjhsbiisgcyPpPqWRGIDQcq;

				// Token: 0x02000047 RID: 71
				public abstract class RvhyRCiOAhMBnBmsbXIBkzhHOOOm
				{
					// Token: 0x06000304 RID: 772
					public abstract void uaQAiMSRTNHttQZtFveCeMbunbih();
				}
			}
		}

		// Token: 0x02000048 RID: 72
		public sealed class Axis : Controller.Element
		{
			// Token: 0x170000BC RID: 188
			// (get) Token: 0x06000306 RID: 774 RVA: 0x0003D008 File Offset: 0x0003B208
			public float value
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0f;
					}
					if (base.isMemberElement)
					{
						return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).UKdeJamRHZxeqzvTElcqiAYnwPuc;
					}
					return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).tkanFLmeRPeexFzEtxjzudHDkIbNA;
				}
			}

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x06000307 RID: 775 RVA: 0x0003D068 File Offset: 0x0003B268
			public float valuePrev
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0f;
					}
					if (base.isMemberElement)
					{
						return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).xDGxCtETFAvQvGOLSCjiENieAWGwA;
					}
					return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).xEoXXitFjpvOLODhKBZnrXHYQJWL;
				}
			}

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x06000308 RID: 776 RVA: 0x0001396E File Offset: 0x00011B6E
			// (set) Token: 0x06000309 RID: 777 RVA: 0x000139A4 File Offset: 0x00011BA4
			public float valueRaw
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0f;
					}
					return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).bwSAXHcMKePYUxnpaIidZeLukiAI;
				}
				internal set
				{
					((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).QAqknUlDVUEpPdCfBDUYsiYRlIKmA(value);
				}
			}

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x0600030A RID: 778 RVA: 0x000139BC File Offset: 0x00011BBC
			public float valueRawPrev
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0f;
					}
					return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).SYDJNEuPURWWOYqFPjKevNSNqLBB;
				}
			}

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x0600030B RID: 779 RVA: 0x000139F2 File Offset: 0x00011BF2
			public float valueDelta
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0f;
					}
					return this.value - this.valuePrev;
				}
			}

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x0600030C RID: 780 RVA: 0x0003D0C8 File Offset: 0x0003B2C8
			public float valueDeltaRaw
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0f;
					}
					return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).bwSAXHcMKePYUxnpaIidZeLukiAI - ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).SYDJNEuPURWWOYqFPjKevNSNqLBB;
				}
			}

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x0600030D RID: 781 RVA: 0x00013A20 File Offset: 0x00011C20
			public double lastTimeActive
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0.0;
					}
					return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).YSihHupPmzEYuAmiUzqFoJJwHHtm;
				}
			}

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x0600030E RID: 782 RVA: 0x00013A5A File Offset: 0x00011C5A
			public double lastTimeActiveRaw
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0.0;
					}
					return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).aLIfBkJPyqFGpvVtMIIrLXqZCWJtA;
				}
			}

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x0600030F RID: 783 RVA: 0x00013A94 File Offset: 0x00011C94
			public double lastTimeInactive
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0.0;
					}
					return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).jngLbljKKrcTMnsbYFqQzzSXJMqd;
				}
			}

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x06000310 RID: 784 RVA: 0x00013ACE File Offset: 0x00011CCE
			public double lastTimeInactiveRaw
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0.0;
					}
					return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).rvhyOlOWSRtNjtENhBuNBLyVYOyoA;
				}
			}

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x06000311 RID: 785 RVA: 0x00013B08 File Offset: 0x00011D08
			public double lastTimeValueChanged
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0.0;
					}
					return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).KrzhsKVmprzlIAtChBjwYteCJvgQ;
				}
			}

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x06000312 RID: 786 RVA: 0x00013B42 File Offset: 0x00011D42
			public double lastTimeValueChangedRaw
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0.0;
					}
					return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).WybDkUoVAgOxivmPJRNinqouWvCN;
				}
			}

			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x06000313 RID: 787 RVA: 0x00013B7C File Offset: 0x00011D7C
			public double timeActive
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0.0;
					}
					return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).ALoWSCpKQKJUXBONvjqQFZNsYOUq;
				}
			}

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x06000314 RID: 788 RVA: 0x00013B7C File Offset: 0x00011D7C
			public double timeActiveRaw
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0.0;
					}
					return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).ALoWSCpKQKJUXBONvjqQFZNsYOUq;
				}
			}

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x06000315 RID: 789 RVA: 0x00013BB6 File Offset: 0x00011DB6
			public double timeInactive
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0.0;
					}
					return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).QoWSGSQVTvAhDiEdoSCvoQlvxmdl;
				}
			}

			// Token: 0x170000CB RID: 203
			// (get) Token: 0x06000316 RID: 790 RVA: 0x00013BF0 File Offset: 0x00011DF0
			public double timeInactiveRaw
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0.0;
					}
					return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).qcxoghcXKjQPgKaYrIAuRcseRtAW;
				}
			}

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x06000317 RID: 791 RVA: 0x00013C2A File Offset: 0x00011E2A
			// (set) Token: 0x06000318 RID: 792 RVA: 0x00013C64 File Offset: 0x00011E64
			public float pollingDeadZone
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0f;
					}
					if (this.LvfJqOLIbTPMOoCLtuLbRVmWCilB == null)
					{
						return -1f;
					}
					return this.LvfJqOLIbTPMOoCLtuLbRVmWCilB._pollingDeadZone;
				}
				set
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					if (value < 0f)
					{
						value = -1f;
					}
					if (this.LvfJqOLIbTPMOoCLtuLbRVmWCilB != null)
					{
						this.LvfJqOLIbTPMOoCLtuLbRVmWCilB._pollingDeadZone = value;
					}
				}
			}

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x06000319 RID: 793 RVA: 0x00013CA3 File Offset: 0x00011EA3
			internal float zUOjvJQxylBrYdtyCKvIfUcjCUow
			{
				get
				{
					return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).tkanFLmeRPeexFzEtxjzudHDkIbNA;
				}
			}

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x0600031A RID: 794 RVA: 0x00013CBA File Offset: 0x00011EBA
			internal float JybuHrxarAWzvnRUDIwIQpCJMgVy
			{
				get
				{
					return ((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).xEoXXitFjpvOLODhKBZnrXHYQJWL;
				}
			}

			// Token: 0x0600031B RID: 795 RVA: 0x00013CD1 File Offset: 0x00011ED1
			internal void yvUpolOWqgLUjUDcUyojJXCSQxhJ(float A_1)
			{
				Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA exwErTCbgkiItKhQQcpRZfNrSzadA = (Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB;
				exwErTCbgkiItKhQQcpRZfNrSzadA.xDGxCtETFAvQvGOLSCjiENieAWGwA = exwErTCbgkiItKhQQcpRZfNrSzadA.UKdeJamRHZxeqzvTElcqiAYnwPuc;
				exwErTCbgkiItKhQQcpRZfNrSzadA.UKdeJamRHZxeqzvTElcqiAYnwPuc = A_1;
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x0600031C RID: 796 RVA: 0x0003D120 File Offset: 0x0003B320
			internal float kIQBGOImgFOTyZNLrMICEHtCVcTUb
			{
				get
				{
					if (this.LvfJqOLIbTPMOoCLtuLbRVmWCilB == null)
					{
						return ReInput.configuration.defaultAbsoluteAxisPollingDeadZone;
					}
					if (this.LvfJqOLIbTPMOoCLtuLbRVmWCilB._pollingDeadZone >= 0f)
					{
						return this.LvfJqOLIbTPMOoCLtuLbRVmWCilB._pollingDeadZone;
					}
					AxisCoordinateMode dataFormat = this.LvfJqOLIbTPMOoCLtuLbRVmWCilB._dataFormat;
					if (dataFormat == AxisCoordinateMode.Absolute)
					{
						return ReInput.configuration.defaultAbsoluteAxisPollingDeadZone;
					}
					if (dataFormat != AxisCoordinateMode.Relative)
					{
						throw new NotImplementedException();
					}
					return ReInput.configuration.defaultRelativeAxisPollingDeadZone;
				}
			}

			// Token: 0x0600031D RID: 797 RVA: 0x00013CF5 File Offset: 0x00011EF5
			internal Axis(Controller A_1, int A_2, string A_3, AxisRange A_4, HardwareAxisInfo A_5)
				: base(A_1, A_2, A_3, ControllerElementType.Axis)
			{
				this.lwSshnGVxDLnPtpYLwbdzexETVLN = new Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz(ReInput.configVars.updateLoop);
				this.eVhNtEYQFGtygPGRofcNbZvCcFgH = A_4;
				this.LvfJqOLIbTPMOoCLtuLbRVmWCilB = A_5;
			}

			// Token: 0x0600031E RID: 798 RVA: 0x00013D26 File Offset: 0x00011F26
			internal void PCVKsukydTZxJWbzDAipQFFMAUGp(UpdateLoopType A_1)
			{
				if (this.lwSshnGVxDLnPtpYLwbdzexETVLN != null && this.lwSshnGVxDLnPtpYLwbdzexETVLN.bJRbRiRNYoJKNadSAiNBEdpkBUFx != (int)A_1)
				{
					this.lwSshnGVxDLnPtpYLwbdzexETVLN.KxicVKTPQnFXDetMJfdEBYeaywGdc = A_1;
				}
			}

			// Token: 0x0600031F RID: 799 RVA: 0x0003D190 File Offset: 0x0003B390
			internal void cCcWDCsEtaErfcwwfFYTQdFLrKDG(AxisCalibration A_1)
			{
				Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA exwErTCbgkiItKhQQcpRZfNrSzadA = (Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB;
				exwErTCbgkiItKhQQcpRZfNrSzadA.xEoXXitFjpvOLODhKBZnrXHYQJWL = exwErTCbgkiItKhQQcpRZfNrSzadA.tkanFLmeRPeexFzEtxjzudHDkIbNA;
				float num = A_1.GetCalibratedValue(exwErTCbgkiItKhQQcpRZfNrSzadA.bwSAXHcMKePYUxnpaIidZeLukiAI, this.eVhNtEYQFGtygPGRofcNbZvCcFgH);
				if (A_1.applyRangeCalibration)
				{
					num = MathTools.Clamp(num, -1f, 1f);
				}
				exwErTCbgkiItKhQQcpRZfNrSzadA.tkanFLmeRPeexFzEtxjzudHDkIbNA = num;
			}

			// Token: 0x06000320 RID: 800 RVA: 0x00013D4A File Offset: 0x00011F4A
			internal void cCcWDCsEtaErfcwwfFYTQdFLrKDG()
			{
				Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA exwErTCbgkiItKhQQcpRZfNrSzadA = (Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB;
				exwErTCbgkiItKhQQcpRZfNrSzadA.xEoXXitFjpvOLODhKBZnrXHYQJWL = exwErTCbgkiItKhQQcpRZfNrSzadA.tkanFLmeRPeexFzEtxjzudHDkIbNA;
				exwErTCbgkiItKhQQcpRZfNrSzadA.tkanFLmeRPeexFzEtxjzudHDkIbNA = exwErTCbgkiItKhQQcpRZfNrSzadA.bwSAXHcMKePYUxnpaIidZeLukiAI;
			}

			// Token: 0x06000321 RID: 801 RVA: 0x00013D73 File Offset: 0x00011F73
			internal void VTvGxhduqswUzpcliqqJBJxhjLemA()
			{
				Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA exwErTCbgkiItKhQQcpRZfNrSzadA = (Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB;
				exwErTCbgkiItKhQQcpRZfNrSzadA.xEoXXitFjpvOLODhKBZnrXHYQJWL = exwErTCbgkiItKhQQcpRZfNrSzadA.tkanFLmeRPeexFzEtxjzudHDkIbNA;
				exwErTCbgkiItKhQQcpRZfNrSzadA.tkanFLmeRPeexFzEtxjzudHDkIbNA = 0f;
			}

			// Token: 0x06000322 RID: 802 RVA: 0x00013D9B File Offset: 0x00011F9B
			internal void PLFmCGApCAMrqOhbAJMJCKKLnbfb()
			{
				((Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).mCOoPmlqmXBcfzoXPbliQNisdEYfA(base.isMemberElement);
			}

			// Token: 0x06000323 RID: 803 RVA: 0x0003D1F0 File Offset: 0x0003B3F0
			internal void nBzaMNBBXVsxAFsqMbRULuGXdsdz(float A_1)
			{
				for (int i = 0; i < this.lwSshnGVxDLnPtpYLwbdzexETVLN.EcpryeIfWozoKDJzyHlmybaboLny.Count; i++)
				{
					Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA exwErTCbgkiItKhQQcpRZfNrSzadA = this.lwSshnGVxDLnPtpYLwbdzexETVLN.EcpryeIfWozoKDJzyHlmybaboLny[i] as Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA;
					if (exwErTCbgkiItKhQQcpRZfNrSzadA != null)
					{
						exwErTCbgkiItKhQQcpRZfNrSzadA.QAqknUlDVUEpPdCfBDUYsiYRlIKmA(A_1);
						exwErTCbgkiItKhQQcpRZfNrSzadA.xEoXXitFjpvOLODhKBZnrXHYQJWL = exwErTCbgkiItKhQQcpRZfNrSzadA.tkanFLmeRPeexFzEtxjzudHDkIbNA;
						exwErTCbgkiItKhQQcpRZfNrSzadA.tkanFLmeRPeexFzEtxjzudHDkIbNA = 0f;
						exwErTCbgkiItKhQQcpRZfNrSzadA.mCOoPmlqmXBcfzoXPbliQNisdEYfA(base.isMemberElement);
					}
				}
			}

			// Token: 0x06000324 RID: 804 RVA: 0x0003D25C File Offset: 0x0003B45C
			internal float oKVDtWppiygVcHrmAUaUIvgubKLdb(UpdateLoopType A_1, AxisCalibration A_2)
			{
				Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA exwErTCbgkiItKhQQcpRZfNrSzadA = (Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA)this.lwSshnGVxDLnPtpYLwbdzexETVLN.EcpryeIfWozoKDJzyHlmybaboLny[(int)A_1];
				float num = A_2.GetCalibratedValue(exwErTCbgkiItKhQQcpRZfNrSzadA.bwSAXHcMKePYUxnpaIidZeLukiAI, this.eVhNtEYQFGtygPGRofcNbZvCcFgH, A_2.deadZone, false, true);
				if (A_2.applyRangeCalibration)
				{
					num = MathTools.Clamp(num, -1f, 1f);
				}
				return num;
			}

			// Token: 0x040002A4 RID: 676
			internal readonly AxisRange eVhNtEYQFGtygPGRofcNbZvCcFgH;

			// Token: 0x040002A5 RID: 677
			internal readonly HardwareAxisInfo LvfJqOLIbTPMOoCLtuLbRVmWCilB;

			// Token: 0x02000049 RID: 73
			internal class ZFoQmlHPcObCagsYByyaTkfJfgyz : Controller.Element.ALgOhmFndYjukgyrtOKVnKFpOKBNA
			{
				// Token: 0x06000325 RID: 805 RVA: 0x0003D2B8 File Offset: 0x0003B4B8
				public ZFoQmlHPcObCagsYByyaTkfJfgyz(UpdateLoopSetting A_1)
					: base(A_1)
				{
					for (int i = 0; i < this.ctYGayjfshQsOqgpcPMSUfXMfDTHb; i++)
					{
						this.EvACroGDNDQSusebwItbQihMLBfJA[i] = new Controller.Axis.ZFoQmlHPcObCagsYByyaTkfJfgyz.EXwErTCbgkiItKhQQcpRZfNrSzadA();
					}
					this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = this.EvACroGDNDQSusebwItbQihMLBfJA[0];
				}

				// Token: 0x0200004A RID: 74
				public class EXwErTCbgkiItKhQQcpRZfNrSzadA : Controller.Element.ALgOhmFndYjukgyrtOKVnKFpOKBNA.RvhyRCiOAhMBnBmsbXIBkzhHOOOm
				{
					// Token: 0x170000D0 RID: 208
					// (get) Token: 0x06000326 RID: 806 RVA: 0x00013DB8 File Offset: 0x00011FB8
					public double ALoWSCpKQKJUXBONvjqQFZNsYOUq
					{
						get
						{
							if ((double)this.tkanFLmeRPeexFzEtxjzudHDkIbNA == 0.0)
							{
								return 0.0;
							}
							return ReInput.unscaledTime - this.jngLbljKKrcTMnsbYFqQzzSXJMqd;
						}
					}

					// Token: 0x170000D1 RID: 209
					// (get) Token: 0x06000327 RID: 807 RVA: 0x00013DE2 File Offset: 0x00011FE2
					public double VZkuQFilDjJHSExIbuIaoBWeYgHe
					{
						get
						{
							if ((double)this.bwSAXHcMKePYUxnpaIidZeLukiAI == 0.0)
							{
								return 0.0;
							}
							return ReInput.unscaledTime - this.rvhyOlOWSRtNjtENhBuNBLyVYOyoA;
						}
					}

					// Token: 0x170000D2 RID: 210
					// (get) Token: 0x06000328 RID: 808 RVA: 0x00013E0C File Offset: 0x0001200C
					public double QoWSGSQVTvAhDiEdoSCvoQlvxmdl
					{
						get
						{
							if (this.tkanFLmeRPeexFzEtxjzudHDkIbNA != 0f)
							{
								return 0.0;
							}
							return ReInput.unscaledTime - this.YSihHupPmzEYuAmiUzqFoJJwHHtm;
						}
					}

					// Token: 0x170000D3 RID: 211
					// (get) Token: 0x06000329 RID: 809 RVA: 0x00013E31 File Offset: 0x00012031
					public double qcxoghcXKjQPgKaYrIAuRcseRtAW
					{
						get
						{
							if ((double)this.bwSAXHcMKePYUxnpaIidZeLukiAI != 0.0)
							{
								return 0.0;
							}
							return ReInput.unscaledTime - this.aLIfBkJPyqFGpvVtMIIrLXqZCWJtA;
						}
					}

					// Token: 0x0600032A RID: 810 RVA: 0x0003D2F8 File Offset: 0x0003B4F8
					public void mCOoPmlqmXBcfzoXPbliQNisdEYfA(bool A_1)
					{
						double unscaledTime = ReInput.unscaledTime;
						if (A_1)
						{
							if (!MathTools.Approximately(this.UKdeJamRHZxeqzvTElcqiAYnwPuc, 0f))
							{
								this.YSihHupPmzEYuAmiUzqFoJJwHHtm = unscaledTime;
							}
							else
							{
								this.jngLbljKKrcTMnsbYFqQzzSXJMqd = unscaledTime;
							}
							if (!MathTools.IsNear(this.UKdeJamRHZxeqzvTElcqiAYnwPuc, this.xDGxCtETFAvQvGOLSCjiENieAWGwA, 0.001f))
							{
								this.KrzhsKVmprzlIAtChBjwYteCJvgQ = unscaledTime;
							}
						}
						else
						{
							if (!MathTools.Approximately(this.tkanFLmeRPeexFzEtxjzudHDkIbNA, 0f))
							{
								this.YSihHupPmzEYuAmiUzqFoJJwHHtm = unscaledTime;
							}
							else
							{
								this.jngLbljKKrcTMnsbYFqQzzSXJMqd = unscaledTime;
							}
							if (!MathTools.IsNear(this.tkanFLmeRPeexFzEtxjzudHDkIbNA, this.xEoXXitFjpvOLODhKBZnrXHYQJWL, 0.001f))
							{
								this.KrzhsKVmprzlIAtChBjwYteCJvgQ = unscaledTime;
							}
						}
						if (!MathTools.Approximately(this.bwSAXHcMKePYUxnpaIidZeLukiAI, 0f))
						{
							this.aLIfBkJPyqFGpvVtMIIrLXqZCWJtA = unscaledTime;
						}
						else
						{
							this.rvhyOlOWSRtNjtENhBuNBLyVYOyoA = unscaledTime;
						}
						if (!MathTools.IsNear(this.bwSAXHcMKePYUxnpaIidZeLukiAI, this.SYDJNEuPURWWOYqFPjKevNSNqLBB, 0.001f))
						{
							this.WybDkUoVAgOxivmPJRNinqouWvCN = unscaledTime;
						}
					}

					// Token: 0x0600032B RID: 811 RVA: 0x00013E5B File Offset: 0x0001205B
					public void QAqknUlDVUEpPdCfBDUYsiYRlIKmA(float A_1)
					{
						if (this.SYDJNEuPURWWOYqFPjKevNSNqLBB != this.bwSAXHcMKePYUxnpaIidZeLukiAI)
						{
							this.SYDJNEuPURWWOYqFPjKevNSNqLBB = this.bwSAXHcMKePYUxnpaIidZeLukiAI;
						}
						if (this.bwSAXHcMKePYUxnpaIidZeLukiAI != A_1)
						{
							this.bwSAXHcMKePYUxnpaIidZeLukiAI = A_1;
						}
					}

					// Token: 0x0600032C RID: 812 RVA: 0x0003D3D4 File Offset: 0x0003B5D4
					public override void uaQAiMSRTNHttQZtFveCeMbunbih()
					{
						this.tkanFLmeRPeexFzEtxjzudHDkIbNA = 0f;
						this.xEoXXitFjpvOLODhKBZnrXHYQJWL = 0f;
						this.bwSAXHcMKePYUxnpaIidZeLukiAI = 0f;
						this.SYDJNEuPURWWOYqFPjKevNSNqLBB = 0f;
						this.YSihHupPmzEYuAmiUzqFoJJwHHtm = 0.0;
						this.aLIfBkJPyqFGpvVtMIIrLXqZCWJtA = 0.0;
						this.jngLbljKKrcTMnsbYFqQzzSXJMqd = 0.0;
						this.rvhyOlOWSRtNjtENhBuNBLyVYOyoA = 0.0;
						this.KrzhsKVmprzlIAtChBjwYteCJvgQ = 0.0;
						this.WybDkUoVAgOxivmPJRNinqouWvCN = 0.0;
					}

					// Token: 0x040002A6 RID: 678
					private const float krKuxuzbsCiQZHxJZUdfdwBMwqkv = 0.001f;

					// Token: 0x040002A7 RID: 679
					public float tkanFLmeRPeexFzEtxjzudHDkIbNA;

					// Token: 0x040002A8 RID: 680
					public float xEoXXitFjpvOLODhKBZnrXHYQJWL;

					// Token: 0x040002A9 RID: 681
					public float bwSAXHcMKePYUxnpaIidZeLukiAI;

					// Token: 0x040002AA RID: 682
					public float SYDJNEuPURWWOYqFPjKevNSNqLBB;

					// Token: 0x040002AB RID: 683
					public float UKdeJamRHZxeqzvTElcqiAYnwPuc;

					// Token: 0x040002AC RID: 684
					public float xDGxCtETFAvQvGOLSCjiENieAWGwA;

					// Token: 0x040002AD RID: 685
					public double YSihHupPmzEYuAmiUzqFoJJwHHtm;

					// Token: 0x040002AE RID: 686
					public double aLIfBkJPyqFGpvVtMIIrLXqZCWJtA;

					// Token: 0x040002AF RID: 687
					public double jngLbljKKrcTMnsbYFqQzzSXJMqd;

					// Token: 0x040002B0 RID: 688
					public double rvhyOlOWSRtNjtENhBuNBLyVYOyoA;

					// Token: 0x040002B1 RID: 689
					public double KrzhsKVmprzlIAtChBjwYteCJvgQ;

					// Token: 0x040002B2 RID: 690
					public double WybDkUoVAgOxivmPJRNinqouWvCN;
				}
			}
		}

		// Token: 0x0200004B RID: 75
		public sealed class Button : Controller.Element
		{
			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x0600032E RID: 814 RVA: 0x00013E8F File Offset: 0x0001208F
			public bool valuePrev
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).xEoXXitFjpvOLODhKBZnrXHYQJWL;
				}
			}

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x0600032F RID: 815 RVA: 0x00013EC1 File Offset: 0x000120C1
			public bool value
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).tkanFLmeRPeexFzEtxjzudHDkIbNA;
				}
			}

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x06000330 RID: 816 RVA: 0x0003D468 File Offset: 0x0003B668
			public float pressure
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0f;
					}
					if (this.yKKkPBHlauiNrpfydflkcaVnZkHX)
					{
						return ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.tHAdlkWBfSyPwdRSvOvUqXdUMtZf)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).AzCeUaluonjvnvwXReOeDmjgHPYJ;
					}
					if (!((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).tkanFLmeRPeexFzEtxjzudHDkIbNA)
					{
						return 0f;
					}
					return 1f;
				}
			}

			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x06000331 RID: 817 RVA: 0x0003D4D4 File Offset: 0x0003B6D4
			public float pressurePrev
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0f;
					}
					if (this.yKKkPBHlauiNrpfydflkcaVnZkHX)
					{
						return ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.tHAdlkWBfSyPwdRSvOvUqXdUMtZf)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).nuFuiZMOgPoxTQGhMSLIEIfjCquaA;
					}
					if (!((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).xEoXXitFjpvOLODhKBZnrXHYQJWL)
					{
						return 0f;
					}
					return 1f;
				}
			}

			// Token: 0x170000D8 RID: 216
			// (get) Token: 0x06000332 RID: 818 RVA: 0x00013EF3 File Offset: 0x000120F3
			public bool isPressureSensitive
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return this.yKKkPBHlauiNrpfydflkcaVnZkHX;
				}
			}

			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x06000333 RID: 819 RVA: 0x0003D540 File Offset: 0x0003B740
			public bool justPressed
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return !((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).xEoXXitFjpvOLODhKBZnrXHYQJWL && ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).tkanFLmeRPeexFzEtxjzudHDkIbNA;
				}
			}

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x06000334 RID: 820 RVA: 0x0003D59C File Offset: 0x0003B79C
			public bool justReleased
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).xEoXXitFjpvOLODhKBZnrXHYQJWL && !((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).tkanFLmeRPeexFzEtxjzudHDkIbNA;
				}
			}

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x06000335 RID: 821 RVA: 0x0003D5F8 File Offset: 0x0003B7F8
			public bool justChangedState
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).xEoXXitFjpvOLODhKBZnrXHYQJWL != ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).tkanFLmeRPeexFzEtxjzudHDkIbNA;
				}
			}

			// Token: 0x170000DC RID: 220
			// (get) Token: 0x06000336 RID: 822 RVA: 0x00013F16 File Offset: 0x00012116
			public bool doublePressedAndHeld
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).gCgfOjictineRwlokcwIcgEnJhnG.iekxyjWTAjRHMowOEPHZBHIwHZmf;
				}
			}

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x06000337 RID: 823 RVA: 0x0003D650 File Offset: 0x0003B850
			public bool justDoublePressed
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return this.justPressed && ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).gCgfOjictineRwlokcwIcgEnJhnG.iekxyjWTAjRHMowOEPHZBHIwHZmf;
				}
			}

			// Token: 0x170000DE RID: 222
			// (get) Token: 0x06000338 RID: 824 RVA: 0x00013F4D File Offset: 0x0001214D
			public double timePressed
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0.0;
					}
					return ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).hZezStyCibVDwTUsGxGDEYXrIGxI.ztTMDlCdMYceCpwtAZCWVIjTvPth;
				}
			}

			// Token: 0x170000DF RID: 223
			// (get) Token: 0x06000339 RID: 825 RVA: 0x00013F8C File Offset: 0x0001218C
			public double timeUnpressed
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0.0;
					}
					return ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).hZezStyCibVDwTUsGxGDEYXrIGxI.wSnqDakDgvEezAyBGqBuULKFpgId;
				}
			}

			// Token: 0x170000E0 RID: 224
			// (get) Token: 0x0600033A RID: 826 RVA: 0x00013FCB File Offset: 0x000121CB
			public double lastTimePressed
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0.0;
					}
					return ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).hZezStyCibVDwTUsGxGDEYXrIGxI.MhZETcPKgxxjmtuAIZrLCXWMtUKJ;
				}
			}

			// Token: 0x170000E1 RID: 225
			// (get) Token: 0x0600033B RID: 827 RVA: 0x0001400A File Offset: 0x0001220A
			public double lastTimeUnpressed
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0.0;
					}
					return ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).hZezStyCibVDwTUsGxGDEYXrIGxI.HqdGWujRuqJHIJGFGXBcEiNXPFeR;
				}
			}

			// Token: 0x170000E2 RID: 226
			// (get) Token: 0x0600033C RID: 828 RVA: 0x00014049 File Offset: 0x00012249
			public double lastTimeStateChanged
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0.0;
					}
					return ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).hZezStyCibVDwTUsGxGDEYXrIGxI.avlNvDaTHcadiQsECoeJQylsEowE;
				}
			}

			// Token: 0x170000E3 RID: 227
			// (get) Token: 0x0600033D RID: 829 RVA: 0x0003D69C File Offset: 0x0003B89C
			internal ButtonStateFlags NVoGKiIYCkGeylTQpHurLOLZFlAOA
			{
				get
				{
					Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb uvOcCtiFGRmMCTFhMHTVStDwjWyEb = (Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB;
					ButtonStateFlags buttonStateFlags = ButtonStateFlags.Off;
					if (uvOcCtiFGRmMCTFhMHTVStDwjWyEb.tkanFLmeRPeexFzEtxjzudHDkIbNA)
					{
						buttonStateFlags |= ButtonStateFlags.On;
						if (!uvOcCtiFGRmMCTFhMHTVStDwjWyEb.xEoXXitFjpvOLODhKBZnrXHYQJWL)
						{
							buttonStateFlags |= ButtonStateFlags.Down;
						}
					}
					else if (uvOcCtiFGRmMCTFhMHTVStDwjWyEb.xEoXXitFjpvOLODhKBZnrXHYQJWL)
					{
						buttonStateFlags |= ButtonStateFlags.Up;
					}
					return buttonStateFlags;
				}
			}

			// Token: 0x0600033E RID: 830 RVA: 0x00014088 File Offset: 0x00012288
			internal Button(Controller A_1, int A_2, string A_3, HardwareButtonInfo A_4)
				: base(A_1, A_2, A_3, ControllerElementType.Button)
			{
				this.rGWbLEMDRvSjsYVIbsDsbEoIrnsH = A_4;
				this.lwSshnGVxDLnPtpYLwbdzexETVLN = new Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF(ReInput.configVars.updateLoop, false);
			}

			// Token: 0x0600033F RID: 831 RVA: 0x000140B2 File Offset: 0x000122B2
			internal Button(Controller A_1, int A_2, string A_3, bool A_4, HardwareButtonInfo A_5)
				: base(A_1, A_2, A_3, ControllerElementType.Button)
			{
				this.rGWbLEMDRvSjsYVIbsDsbEoIrnsH = A_5;
				this.yKKkPBHlauiNrpfydflkcaVnZkHX = A_4;
				this.lwSshnGVxDLnPtpYLwbdzexETVLN = new Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF(ReInput.configVars.updateLoop, A_4);
			}

			// Token: 0x06000340 RID: 832 RVA: 0x0003D6E4 File Offset: 0x0003B8E4
			public bool DoublePressedAndHeld(float speed)
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return false;
				}
				if (speed <= 0f)
				{
					return ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).gCgfOjictineRwlokcwIcgEnJhnG.iekxyjWTAjRHMowOEPHZBHIwHZmf;
				}
				return ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).hZezStyCibVDwTUsGxGDEYXrIGxI.kMPoWtKVukqciQkhwbnAdXHDmpqrA(speed);
			}

			// Token: 0x06000341 RID: 833 RVA: 0x0003D74C File Offset: 0x0003B94C
			public bool JustDoublePressed(float speed)
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return false;
				}
				if (!this.justPressed)
				{
					return false;
				}
				if (speed <= 0f)
				{
					return ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).gCgfOjictineRwlokcwIcgEnJhnG.iekxyjWTAjRHMowOEPHZBHIwHZmf;
				}
				return ((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).hZezStyCibVDwTUsGxGDEYXrIGxI.kMPoWtKVukqciQkhwbnAdXHDmpqrA(speed);
			}

			// Token: 0x06000342 RID: 834 RVA: 0x0003D7BC File Offset: 0x0003B9BC
			internal void omLoNjSdvJomxtDINazTcOlWPflHA(UpdateLoopType A_1, int A_2, ControllerDataUpdater A_3)
			{
				if (this.lwSshnGVxDLnPtpYLwbdzexETVLN != null && this.lwSshnGVxDLnPtpYLwbdzexETVLN.bJRbRiRNYoJKNadSAiNBEdpkBUFx != (int)A_1)
				{
					this.lwSshnGVxDLnPtpYLwbdzexETVLN.KxicVKTPQnFXDetMJfdEBYeaywGdc = A_1;
				}
				if (this.yKKkPBHlauiNrpfydflkcaVnZkHX)
				{
					((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.tHAdlkWBfSyPwdRSvOvUqXdUMtZf)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).omLoNjSdvJomxtDINazTcOlWPflHA(A_3.buttonPressureValues[A_2]);
					return;
				}
				((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).omLoNjSdvJomxtDINazTcOlWPflHA(A_3.buttonValues[A_2]);
			}

			// Token: 0x06000343 RID: 835 RVA: 0x0003D830 File Offset: 0x0003BA30
			internal void vUjbNHgTaqIYbZKIodCqbxUaiYrqA(UpdateLoopType A_1)
			{
				if (this.lwSshnGVxDLnPtpYLwbdzexETVLN != null && this.lwSshnGVxDLnPtpYLwbdzexETVLN.bJRbRiRNYoJKNadSAiNBEdpkBUFx != (int)A_1)
				{
					this.lwSshnGVxDLnPtpYLwbdzexETVLN.KxicVKTPQnFXDetMJfdEBYeaywGdc = A_1;
				}
				if (this.yKKkPBHlauiNrpfydflkcaVnZkHX)
				{
					((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.tHAdlkWBfSyPwdRSvOvUqXdUMtZf)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).omLoNjSdvJomxtDINazTcOlWPflHA(0f);
					return;
				}
				((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.lwSshnGVxDLnPtpYLwbdzexETVLN.VRdhmsDTgHDxxhMhuNwmSoLJNySB).omLoNjSdvJomxtDINazTcOlWPflHA(false);
			}

			// Token: 0x06000344 RID: 836 RVA: 0x0003D898 File Offset: 0x0003BA98
			internal void nBzaMNBBXVsxAFsqMbRULuGXdsdz()
			{
				for (int i = 0; i < this.lwSshnGVxDLnPtpYLwbdzexETVLN.EcpryeIfWozoKDJzyHlmybaboLny.Count; i++)
				{
					Controller.Element.ALgOhmFndYjukgyrtOKVnKFpOKBNA.RvhyRCiOAhMBnBmsbXIBkzhHOOOm rvhyRCiOAhMBnBmsbXIBkzhHOOOm = this.lwSshnGVxDLnPtpYLwbdzexETVLN.EcpryeIfWozoKDJzyHlmybaboLny[i];
					if (rvhyRCiOAhMBnBmsbXIBkzhHOOOm != null)
					{
						if (this.yKKkPBHlauiNrpfydflkcaVnZkHX)
						{
							((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.tHAdlkWBfSyPwdRSvOvUqXdUMtZf)rvhyRCiOAhMBnBmsbXIBkzhHOOOm).omLoNjSdvJomxtDINazTcOlWPflHA(0f);
						}
						else
						{
							((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)rvhyRCiOAhMBnBmsbXIBkzhHOOOm).omLoNjSdvJomxtDINazTcOlWPflHA(false);
						}
					}
				}
			}

			// Token: 0x040002B3 RID: 691
			internal readonly bool yKKkPBHlauiNrpfydflkcaVnZkHX;

			// Token: 0x040002B4 RID: 692
			internal readonly HardwareButtonInfo rGWbLEMDRvSjsYVIbsDsbEoIrnsH;

			// Token: 0x0200004C RID: 76
			internal class OapxjnnyuWMBVOWzxgGUHshGMAuF : Controller.Element.ALgOhmFndYjukgyrtOKVnKFpOKBNA
			{
				// Token: 0x06000345 RID: 837 RVA: 0x0003D8FC File Offset: 0x0003BAFC
				public OapxjnnyuWMBVOWzxgGUHshGMAuF(UpdateLoopSetting A_1, bool A_2)
					: base(A_1)
				{
					for (int i = 0; i < this.ctYGayjfshQsOqgpcPMSUfXMfDTHb; i++)
					{
						if (A_2)
						{
							this.EvACroGDNDQSusebwItbQihMLBfJA[i] = new Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.tHAdlkWBfSyPwdRSvOvUqXdUMtZf();
						}
						else
						{
							this.EvACroGDNDQSusebwItbQihMLBfJA[i] = new Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb();
						}
					}
					this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = this.EvACroGDNDQSusebwItbQihMLBfJA[0];
				}

				// Token: 0x06000346 RID: 838 RVA: 0x0003D950 File Offset: 0x0003BB50
				public void OiWLTlWJQEdqOwyzcGhatAUVARbV(float A_1)
				{
					for (int i = 0; i < this.EvACroGDNDQSusebwItbQihMLBfJA.Length; i++)
					{
						((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.EvACroGDNDQSusebwItbQihMLBfJA[i]).gCgfOjictineRwlokcwIcgEnJhnG.PHUpYiyyAfIBJmEhKkTzuZZpHONP(A_1);
					}
				}

				// Token: 0x06000347 RID: 839 RVA: 0x0003D988 File Offset: 0x0003BB88
				public void ikDWzNobcllMMrAJtBcmkqcXGksHA()
				{
					for (int i = 0; i < this.EvACroGDNDQSusebwItbQihMLBfJA.Length; i++)
					{
						((Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb)this.EvACroGDNDQSusebwItbQihMLBfJA[i]).gCgfOjictineRwlokcwIcgEnJhnG.PHUpYiyyAfIBJmEhKkTzuZZpHONP(0.3f);
					}
				}

				// Token: 0x0200004D RID: 77
				public class UvOcCtiFGRmMCTFhMHTVStDwjWyEb : Controller.Element.ALgOhmFndYjukgyrtOKVnKFpOKBNA.RvhyRCiOAhMBnBmsbXIBkzhHOOOm
				{
					// Token: 0x06000348 RID: 840 RVA: 0x000140E5 File Offset: 0x000122E5
					public UvOcCtiFGRmMCTFhMHTVStDwjWyEb()
					{
						this.hZezStyCibVDwTUsGxGDEYXrIGxI = new ButtonStateRecorder();
						this.gCgfOjictineRwlokcwIcgEnJhnG = new RMXUjiVCmjiKuroMjQFhwPeZwTYf(0.3f);
					}

					// Token: 0x06000349 RID: 841 RVA: 0x0003D9C4 File Offset: 0x0003BBC4
					public void omLoNjSdvJomxtDINazTcOlWPflHA(bool A_1)
					{
						if (this.xEoXXitFjpvOLODhKBZnrXHYQJWL != this.tkanFLmeRPeexFzEtxjzudHDkIbNA)
						{
							this.xEoXXitFjpvOLODhKBZnrXHYQJWL = this.tkanFLmeRPeexFzEtxjzudHDkIbNA;
						}
						if (this.tkanFLmeRPeexFzEtxjzudHDkIbNA != A_1)
						{
							this.tkanFLmeRPeexFzEtxjzudHDkIbNA = A_1;
						}
						this.hZezStyCibVDwTUsGxGDEYXrIGxI.mCOoPmlqmXBcfzoXPbliQNisdEYfA(A_1 && !this.xEoXXitFjpvOLODhKBZnrXHYQJWL, A_1, ReInput.unscaledTime);
						this.gCgfOjictineRwlokcwIcgEnJhnG.mCOoPmlqmXBcfzoXPbliQNisdEYfA(0.3f, A_1 && !this.xEoXXitFjpvOLODhKBZnrXHYQJWL, A_1);
					}

					// Token: 0x0600034A RID: 842 RVA: 0x00014108 File Offset: 0x00012308
					public override void uaQAiMSRTNHttQZtFveCeMbunbih()
					{
						this.tkanFLmeRPeexFzEtxjzudHDkIbNA = false;
						this.xEoXXitFjpvOLODhKBZnrXHYQJWL = false;
						this.hZezStyCibVDwTUsGxGDEYXrIGxI.uaQAiMSRTNHttQZtFveCeMbunbih();
						this.gCgfOjictineRwlokcwIcgEnJhnG.uaQAiMSRTNHttQZtFveCeMbunbih();
					}

					// Token: 0x040002B5 RID: 693
					public bool tkanFLmeRPeexFzEtxjzudHDkIbNA;

					// Token: 0x040002B6 RID: 694
					public bool xEoXXitFjpvOLODhKBZnrXHYQJWL;

					// Token: 0x040002B7 RID: 695
					public ButtonStateRecorder hZezStyCibVDwTUsGxGDEYXrIGxI;

					// Token: 0x040002B8 RID: 696
					public RMXUjiVCmjiKuroMjQFhwPeZwTYf gCgfOjictineRwlokcwIcgEnJhnG;
				}

				// Token: 0x0200004E RID: 78
				public class tHAdlkWBfSyPwdRSvOvUqXdUMtZf : Controller.Button.OapxjnnyuWMBVOWzxgGUHshGMAuF.UvOcCtiFGRmMCTFhMHTVStDwjWyEb
				{
					// Token: 0x0600034C RID: 844 RVA: 0x0003DA3C File Offset: 0x0003BC3C
					public void omLoNjSdvJomxtDINazTcOlWPflHA(float A_1)
					{
						if (this.nuFuiZMOgPoxTQGhMSLIEIfjCquaA != this.AzCeUaluonjvnvwXReOeDmjgHPYJ)
						{
							this.nuFuiZMOgPoxTQGhMSLIEIfjCquaA = this.AzCeUaluonjvnvwXReOeDmjgHPYJ;
						}
						if (this.AzCeUaluonjvnvwXReOeDmjgHPYJ != A_1)
						{
							this.AzCeUaluonjvnvwXReOeDmjgHPYJ = ((A_1 > 0.001f) ? A_1 : 0f);
						}
						base.omLoNjSdvJomxtDINazTcOlWPflHA(this.AzCeUaluonjvnvwXReOeDmjgHPYJ > 0f);
					}

					// Token: 0x0600034D RID: 845 RVA: 0x00014136 File Offset: 0x00012336
					public override void uaQAiMSRTNHttQZtFveCeMbunbih()
					{
						base.uaQAiMSRTNHttQZtFveCeMbunbih();
						this.AzCeUaluonjvnvwXReOeDmjgHPYJ = 0f;
						this.nuFuiZMOgPoxTQGhMSLIEIfjCquaA = 0f;
					}

					// Token: 0x040002B9 RID: 697
					public float AzCeUaluonjvnvwXReOeDmjgHPYJ;

					// Token: 0x040002BA RID: 698
					public float nuFuiZMOgPoxTQGhMSLIEIfjCquaA;
				}
			}
		}

		// Token: 0x0200004F RID: 79
		public abstract class CompoundElement
		{
			// Token: 0x170000E4 RID: 228
			// (get) Token: 0x0600034E RID: 846 RVA: 0x00014154 File Offset: 0x00012354
			public int id
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return -1;
					}
					return this.GMCfhPDQGHVYePTmYCeGLnrvPnD;
				}
			}

			// Token: 0x170000E5 RID: 229
			// (get) Token: 0x0600034F RID: 847 RVA: 0x00014177 File Offset: 0x00012377
			public string name
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return string.Empty;
					}
					return this.cThpMIMwABeOIHYQbsAbNnnwbFLm;
				}
			}

			// Token: 0x170000E6 RID: 230
			// (get) Token: 0x06000350 RID: 848 RVA: 0x0001419E File Offset: 0x0001239E
			public CompoundControllerElementType type
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return CompoundControllerElementType.Axis2D;
					}
					return this.KWJUmYdExsQTcpzvZnuPzJrmqOsO;
				}
			}

			// Token: 0x170000E7 RID: 231
			// (get) Token: 0x06000351 RID: 849 RVA: 0x000141C1 File Offset: 0x000123C1
			public bool hasElements
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 0;
				}
			}

			// Token: 0x170000E8 RID: 232
			// (get) Token: 0x06000352 RID: 850 RVA: 0x000141E7 File Offset: 0x000123E7
			public int elementCount
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					return this.wALHDTQQfTOQtmFJFBhRHAYcRSDR;
				}
			}

			// Token: 0x170000E9 RID: 233
			// (get) Token: 0x06000353 RID: 851
			public abstract int elementCapacity { get; }

			// Token: 0x170000EA RID: 234
			// (get) Token: 0x06000354 RID: 852 RVA: 0x0003DA9C File Offset: 0x0003BC9C
			public ControllerElementIdentifier elementIdentifier
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					ControllerElementIdentifier elementIdentifierById = this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb.GetElementIdentifierById(this.GMCfhPDQGHVYePTmYCeGLnrvPnD);
					if (elementIdentifierById == null)
					{
						return ControllerElementIdentifier.BlankReadOnly;
					}
					return elementIdentifierById;
				}
			}

			// Token: 0x06000355 RID: 853 RVA: 0x0003DAE0 File Offset: 0x0003BCE0
			internal CompoundElement(Controller A_1, int A_2, string A_3, CompoundControllerElementType A_4)
			{
				this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb = A_1;
				this.GMCfhPDQGHVYePTmYCeGLnrvPnD = A_2;
				this.cThpMIMwABeOIHYQbsAbNnnwbFLm = A_3;
				this.KWJUmYdExsQTcpzvZnuPzJrmqOsO = A_4;
				this.vYjHnCQVbkvuRaWxMeLGuWEpchOV = new Controller.CompoundElement.ZEODxubUzvKOlvONqZREjnpLeiD[this.elementCapacity];
				this.TJBlqEMqdAobgIXGnGqmmgxkkdye = ReInput.id;
			}

			// Token: 0x06000356 RID: 854 RVA: 0x0001420A File Offset: 0x0001240A
			internal Controller.Element enmNWzyNioDpVFmLDPlwnqEkqVIq(int A_1)
			{
				if (A_1 < 0 || A_1 >= this.vYjHnCQVbkvuRaWxMeLGuWEpchOV.Length)
				{
					return null;
				}
				if (this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[A_1] == null)
				{
					return null;
				}
				return this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[A_1].HOpHqYdNzEQJgGBVzNTZGgFbcnaP;
			}

			// Token: 0x06000357 RID: 855 RVA: 0x0003DB2C File Offset: 0x0003BD2C
			internal \u0001 enmNWzyNioDpVFmLDPlwnqEkqVIq<\u0001>(int A_1) where \u0001 : Controller.Element
			{
				if (A_1 < 0 || A_1 >= this.vYjHnCQVbkvuRaWxMeLGuWEpchOV.Length)
				{
					return default(\u0001);
				}
				if (this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[A_1] == null)
				{
					return default(\u0001);
				}
				return this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[A_1].HOpHqYdNzEQJgGBVzNTZGgFbcnaP as \u0001;
			}

			// Token: 0x06000358 RID: 856 RVA: 0x0003DB80 File Offset: 0x0003BD80
			internal \u0001 wSmvsEpPOaqqNIRXSbnZWsCzqEJv<\u0001>(int A_1, out int A_2) where \u0001 : Controller.Element
			{
				A_2 = -1;
				if (A_1 < 0 || A_1 >= this.vYjHnCQVbkvuRaWxMeLGuWEpchOV.Length)
				{
					return default(\u0001);
				}
				if (this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[A_1] == null)
				{
					return default(\u0001);
				}
				A_2 = this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[A_1].oCzIRGJipmgzHcbPIOqpbAOWGBQm;
				return this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[A_1].HOpHqYdNzEQJgGBVzNTZGgFbcnaP as \u0001;
			}

			// Token: 0x06000359 RID: 857 RVA: 0x0003DBE4 File Offset: 0x0003BDE4
			internal bool ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(Controller.Element A_1, int A_2)
			{
				if (A_1 == null)
				{
					return false;
				}
				if (this.wALHDTQQfTOQtmFJFBhRHAYcRSDR >= this.elementCapacity)
				{
					Logger.LogWarning("Cannot add element! This Compound Element already contains the maximum number of elements.");
					return false;
				}
				if (A_1.isMemberElement)
				{
					Logger.LogWarning("Cannot add element! The element you are trying to add is already a member of another compound element.");
					return false;
				}
				if (this.jmOaCBBDAMtoaxNvXQRyxRZCPKnG(A_1) >= 0)
				{
					Logger.LogWarning("Cannot add element! This Compound Element already contains the element you are trying to add.");
					return false;
				}
				int num = this.PsGkhLdDLjQflKGJdhamhxDLPEWk();
				if (num < 0)
				{
					Logger.LogWarning("Cannot add element! This Compound Element already contains the maximum number of elements.");
					return false;
				}
				return this.bItSMSqGgdMsIDFsZpxSxhBPmjDf(A_1, A_2, num);
			}

			// Token: 0x0600035A RID: 858 RVA: 0x0003DC5C File Offset: 0x0003BE5C
			internal bool anAnGwCHTgZwLQCkIYZBFysVoEbp(Controller.Element A_1)
			{
				if (A_1 == null)
				{
					return false;
				}
				if (this.wALHDTQQfTOQtmFJFBhRHAYcRSDR == 0)
				{
					Logger.LogWarning("Cannot remove element! This Compound Element has no elements.");
					return false;
				}
				int num = this.jmOaCBBDAMtoaxNvXQRyxRZCPKnG(A_1);
				if (num < 0)
				{
					Logger.LogWarning("Cannot remove element! This Compound Element does not contain the element you are trying to remove.");
					return false;
				}
				return this.IVVMZJXziZBCziWFvDEwrTXepvvX(num);
			}

			// Token: 0x0600035B RID: 859 RVA: 0x0003DCA4 File Offset: 0x0003BEA4
			internal void wbPiljkVpSCQoXuXYmDzrCUeLIZZA()
			{
				for (int i = 0; i < this.vYjHnCQVbkvuRaWxMeLGuWEpchOV.Length; i++)
				{
					this.IVVMZJXziZBCziWFvDEwrTXepvvX(i);
				}
				this.wALHDTQQfTOQtmFJFBhRHAYcRSDR = 0;
			}

			// Token: 0x0600035C RID: 860 RVA: 0x0003DCD4 File Offset: 0x0003BED4
			private int jmOaCBBDAMtoaxNvXQRyxRZCPKnG(Controller.Element A_1)
			{
				if (A_1 == null)
				{
					return -1;
				}
				for (int i = 0; i < this.vYjHnCQVbkvuRaWxMeLGuWEpchOV.Length; i++)
				{
					if (this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[i] != null && this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[i].HOpHqYdNzEQJgGBVzNTZGgFbcnaP == A_1)
					{
						return i;
					}
				}
				return -1;
			}

			// Token: 0x0600035D RID: 861 RVA: 0x0003DD18 File Offset: 0x0003BF18
			private bool bItSMSqGgdMsIDFsZpxSxhBPmjDf(Controller.Element A_1, int A_2, int A_3)
			{
				if (A_3 < 0 || A_3 >= this.vYjHnCQVbkvuRaWxMeLGuWEpchOV.Length)
				{
					return false;
				}
				if (this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[A_3] != null)
				{
					return false;
				}
				this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[A_3] = new Controller.CompoundElement.ZEODxubUzvKOlvONqZREjnpLeiD(A_1, A_2);
				A_1.hDosGVdpoGejXhdcNlQgtcpasVSnA(this);
				this.wALHDTQQfTOQtmFJFBhRHAYcRSDR++;
				return true;
			}

			// Token: 0x0600035E RID: 862 RVA: 0x0003DD68 File Offset: 0x0003BF68
			private bool IVVMZJXziZBCziWFvDEwrTXepvvX(int A_1)
			{
				if (A_1 < 0 || A_1 >= this.vYjHnCQVbkvuRaWxMeLGuWEpchOV.Length)
				{
					return false;
				}
				if (this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[A_1] == null)
				{
					return false;
				}
				if (this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[A_1].HOpHqYdNzEQJgGBVzNTZGgFbcnaP != null)
				{
					this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[A_1].HOpHqYdNzEQJgGBVzNTZGgFbcnaP.KvOdpSlWVeDOKqCtYONrJriMlzLL(this);
				}
				this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[A_1] = null;
				this.wALHDTQQfTOQtmFJFBhRHAYcRSDR--;
				return true;
			}

			// Token: 0x0600035F RID: 863 RVA: 0x0003DDCC File Offset: 0x0003BFCC
			private int PsGkhLdDLjQflKGJdhamhxDLPEWk()
			{
				for (int i = 0; i < this.vYjHnCQVbkvuRaWxMeLGuWEpchOV.Length; i++)
				{
					if (this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[i] == null)
					{
						return i;
					}
				}
				return -1;
			}

			// Token: 0x040002BB RID: 699
			private int GMCfhPDQGHVYePTmYCeGLnrvPnD;

			// Token: 0x040002BC RID: 700
			private string cThpMIMwABeOIHYQbsAbNnnwbFLm;

			// Token: 0x040002BD RID: 701
			private CompoundControllerElementType KWJUmYdExsQTcpzvZnuPzJrmqOsO;

			// Token: 0x040002BE RID: 702
			private int wALHDTQQfTOQtmFJFBhRHAYcRSDR;

			// Token: 0x040002BF RID: 703
			private Controller.CompoundElement.ZEODxubUzvKOlvONqZREjnpLeiD[] vYjHnCQVbkvuRaWxMeLGuWEpchOV;

			// Token: 0x040002C0 RID: 704
			private Controller jrvcFGeRdgfvwnPUNnLhWOITJfOgb;

			// Token: 0x040002C1 RID: 705
			internal readonly int TJBlqEMqdAobgIXGnGqmmgxkkdye;

			// Token: 0x02000050 RID: 80
			private class ZEODxubUzvKOlvONqZREjnpLeiD
			{
				// Token: 0x06000360 RID: 864 RVA: 0x00014236 File Offset: 0x00012436
				public ZEODxubUzvKOlvONqZREjnpLeiD(Controller.Element A_1, int A_2)
				{
					this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP = A_1;
					this.oCzIRGJipmgzHcbPIOqpbAOWGBQm = A_2;
				}

				// Token: 0x040002C2 RID: 706
				public readonly Controller.Element HOpHqYdNzEQJgGBVzNTZGgFbcnaP;

				// Token: 0x040002C3 RID: 707
				public readonly int oCzIRGJipmgzHcbPIOqpbAOWGBQm;
			}
		}

		// Token: 0x02000051 RID: 81
		public sealed class Axis2D : Controller.CompoundElement
		{
			// Token: 0x170000EB RID: 235
			// (get) Token: 0x06000361 RID: 865 RVA: 0x0001424C File Offset: 0x0001244C
			public override int elementCapacity
			{
				get
				{
					return 2;
				}
			}

			// Token: 0x170000EC RID: 236
			// (get) Token: 0x06000362 RID: 866 RVA: 0x0001424F File Offset: 0x0001244F
			public Controller.Axis xAxis
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return base.enmNWzyNioDpVFmLDPlwnqEkqVIq<Controller.Axis>(0);
				}
			}

			// Token: 0x170000ED RID: 237
			// (get) Token: 0x06000363 RID: 867 RVA: 0x00014273 File Offset: 0x00012473
			public Controller.Axis yAxis
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return base.enmNWzyNioDpVFmLDPlwnqEkqVIq<Controller.Axis>(1);
				}
			}

			// Token: 0x170000EE RID: 238
			// (get) Token: 0x06000364 RID: 868 RVA: 0x00014297 File Offset: 0x00012497
			public Vector2 value
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return Vector2.zero;
					}
					return this.EBxeDcXMhfglFHVltxvCZLeJKLPo();
				}
			}

			// Token: 0x170000EF RID: 239
			// (get) Token: 0x06000365 RID: 869 RVA: 0x000142BE File Offset: 0x000124BE
			public Vector2 valuePrev
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return Vector2.zero;
					}
					return this.YMAnRhDzJRlzAvfsmSmbmNxPwmWb();
				}
			}

			// Token: 0x170000F0 RID: 240
			// (get) Token: 0x06000366 RID: 870 RVA: 0x0003DDFC File Offset: 0x0003BFFC
			public Vector2 valueRaw
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return Vector2.zero;
					}
					return new Vector2((this.xAxis != null) ? this.xAxis.valueRaw : 0f, (this.yAxis != null) ? this.yAxis.valueRaw : 0f);
				}
			}

			// Token: 0x170000F1 RID: 241
			// (get) Token: 0x06000367 RID: 871 RVA: 0x0003DE64 File Offset: 0x0003C064
			public Vector2 valueRawPrev
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return Vector2.zero;
					}
					return new Vector2((this.xAxis != null) ? this.xAxis.valueRawPrev : 0f, (this.yAxis != null) ? this.yAxis.valueRawPrev : 0f);
				}
			}

			// Token: 0x06000368 RID: 872 RVA: 0x000142E5 File Offset: 0x000124E5
			internal Axis2D(Controller A_1, int A_2, string A_3, Controller.Axis A_4, Controller.Axis A_5, int A_6, int A_7, CalibrationMap A_8)
				: base(A_1, A_2, A_3, CompoundControllerElementType.Axis2D)
			{
				base.ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(A_4, A_6);
				base.ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(A_5, A_7);
				this.NhMLbYcKwwAhQIBhxcKXXERhHMJd = A_8;
			}

			// Token: 0x06000369 RID: 873 RVA: 0x0003DECC File Offset: 0x0003C0CC
			internal void BYndhcCjoGLFQtoyXbjVnEIBOAscb()
			{
				Vector2 value = this.value;
				if (this.xAxis != null)
				{
					this.xAxis.yvUpolOWqgLUjUDcUyojJXCSQxhJ(value.x);
				}
				if (this.yAxis != null)
				{
					this.yAxis.yvUpolOWqgLUjUDcUyojJXCSQxhJ(value.y);
				}
			}

			// Token: 0x0600036A RID: 874 RVA: 0x0003DF14 File Offset: 0x0003C114
			private Vector2 EBxeDcXMhfglFHVltxvCZLeJKLPo()
			{
				if (this.NhMLbYcKwwAhQIBhxcKXXERhHMJd == null)
				{
					return default(Vector2);
				}
				int num;
				Controller.Axis axis = base.wSmvsEpPOaqqNIRXSbnZWsCzqEJv<Controller.Axis>(0, out num);
				int num2;
				Controller.Axis axis2 = base.wSmvsEpPOaqqNIRXSbnZWsCzqEJv<Controller.Axis>(1, out num2);
				DeadZone2DType defaultJoystickAxis2DDeadZoneType = ReInput.configVars.defaultJoystickAxis2DDeadZoneType;
				AxisSensitivity2DType defaultJoystickAxis2DSensitivityType = ReInput.configVars.defaultJoystickAxis2DSensitivityType;
				float num3 = ((axis != null) ? axis.valueRaw : 0f);
				float num4 = ((axis2 != null) ? axis2.valueRaw : 0f);
				return this.NhMLbYcKwwAhQIBhxcKXXERhHMJd.GetCalibrated2DValue(num, num2, num3, num4, defaultJoystickAxis2DDeadZoneType, defaultJoystickAxis2DSensitivityType);
			}

			// Token: 0x0600036B RID: 875 RVA: 0x0003DF9C File Offset: 0x0003C19C
			private Vector2 YMAnRhDzJRlzAvfsmSmbmNxPwmWb()
			{
				if (this.NhMLbYcKwwAhQIBhxcKXXERhHMJd == null)
				{
					return default(Vector2);
				}
				int num;
				Controller.Axis axis = base.wSmvsEpPOaqqNIRXSbnZWsCzqEJv<Controller.Axis>(0, out num);
				int num2;
				Controller.Axis axis2 = base.wSmvsEpPOaqqNIRXSbnZWsCzqEJv<Controller.Axis>(1, out num2);
				DeadZone2DType defaultJoystickAxis2DDeadZoneType = ReInput.configVars.defaultJoystickAxis2DDeadZoneType;
				AxisSensitivity2DType defaultJoystickAxis2DSensitivityType = ReInput.configVars.defaultJoystickAxis2DSensitivityType;
				float num3 = ((axis != null) ? axis.valueRawPrev : 0f);
				float num4 = ((axis2 != null) ? axis2.valueRawPrev : 0f);
				return this.NhMLbYcKwwAhQIBhxcKXXERhHMJd.GetCalibrated2DValue(num, num2, num3, num4, defaultJoystickAxis2DDeadZoneType, defaultJoystickAxis2DSensitivityType);
			}

			// Token: 0x040002C4 RID: 708
			private const int ikqfLEKAjesSajDQouykbmhWwUoGA = 2;

			// Token: 0x040002C5 RID: 709
			private CalibrationMap NhMLbYcKwwAhQIBhxcKXXERhHMJd;
		}

		// Token: 0x02000052 RID: 82
		public sealed class Hat : Controller.CompoundElement
		{
			// Token: 0x170000F2 RID: 242
			// (get) Token: 0x0600036C RID: 876 RVA: 0x0001430F File Offset: 0x0001250F
			public override int elementCapacity
			{
				get
				{
					return 8;
				}
			}

			// Token: 0x170000F3 RID: 243
			// (get) Token: 0x0600036D RID: 877 RVA: 0x00014312 File Offset: 0x00012512
			// (set) Token: 0x0600036E RID: 878 RVA: 0x00014335 File Offset: 0x00012535
			public bool force4Way
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return this.FlgddNEDrHlaSiQcKjoQTQvoZEyt;
				}
				set
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.FlgddNEDrHlaSiQcKjoQTQvoZEyt = value;
				}
			}

			// Token: 0x170000F4 RID: 244
			// (get) Token: 0x0600036F RID: 879 RVA: 0x00014358 File Offset: 0x00012558
			public int directionCount
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					return this.BZVSKUJVRdfoDJCddaZACisreGWS;
				}
			}

			// Token: 0x170000F5 RID: 245
			// (get) Token: 0x06000370 RID: 880 RVA: 0x0001437B File Offset: 0x0001257B
			public IList<Controller.Button> Buttons
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<Controller.Button>.EmptyReadOnlyIListT;
					}
					return this.uTKxxmYQwOKwpcsJrBADdzmXSjnx;
				}
			}

			// Token: 0x170000F6 RID: 246
			// (get) Token: 0x06000371 RID: 881 RVA: 0x000143A2 File Offset: 0x000125A2
			public Controller.Button buttonUp
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return base.enmNWzyNioDpVFmLDPlwnqEkqVIq<Controller.Button>(0);
				}
			}

			// Token: 0x170000F7 RID: 247
			// (get) Token: 0x06000372 RID: 882 RVA: 0x000143C6 File Offset: 0x000125C6
			public Controller.Button buttonRight
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return base.enmNWzyNioDpVFmLDPlwnqEkqVIq<Controller.Button>(2);
				}
			}

			// Token: 0x170000F8 RID: 248
			// (get) Token: 0x06000373 RID: 883 RVA: 0x000143EA File Offset: 0x000125EA
			public Controller.Button buttonDown
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return base.enmNWzyNioDpVFmLDPlwnqEkqVIq<Controller.Button>(4);
				}
			}

			// Token: 0x170000F9 RID: 249
			// (get) Token: 0x06000374 RID: 884 RVA: 0x0001440E File Offset: 0x0001260E
			public Controller.Button buttonLeft
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return base.enmNWzyNioDpVFmLDPlwnqEkqVIq<Controller.Button>(6);
				}
			}

			// Token: 0x170000FA RID: 250
			// (get) Token: 0x06000375 RID: 885 RVA: 0x00014432 File Offset: 0x00012632
			public Controller.Button buttonUpRight
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return base.enmNWzyNioDpVFmLDPlwnqEkqVIq<Controller.Button>(1);
				}
			}

			// Token: 0x170000FB RID: 251
			// (get) Token: 0x06000376 RID: 886 RVA: 0x00014456 File Offset: 0x00012656
			public Controller.Button buttonDownRight
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return base.enmNWzyNioDpVFmLDPlwnqEkqVIq<Controller.Button>(3);
				}
			}

			// Token: 0x170000FC RID: 252
			// (get) Token: 0x06000377 RID: 887 RVA: 0x0001447A File Offset: 0x0001267A
			public Controller.Button buttonDownLeft
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return base.enmNWzyNioDpVFmLDPlwnqEkqVIq<Controller.Button>(5);
				}
			}

			// Token: 0x170000FD RID: 253
			// (get) Token: 0x06000378 RID: 888 RVA: 0x0001449E File Offset: 0x0001269E
			public Controller.Button buttonUpLeft
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return base.enmNWzyNioDpVFmLDPlwnqEkqVIq<Controller.Button>(7);
				}
			}

			// Token: 0x06000379 RID: 889 RVA: 0x0003E024 File Offset: 0x0003C224
			internal Hat(Controller A_1, int A_2, string A_3, Controller.Button[] A_4, int[] A_5)
				: base(A_1, A_2, A_3, CompoundControllerElementType.Hat)
			{
				int num = ((A_4 != null) ? A_4.Length : 0);
				int num2 = ((A_5 != null) ? A_5.Length : 0);
				if (num != num2)
				{
					throw new ArgumentException("button.Length must equal buttonIndices.Length!");
				}
				if (num != 0 && num != 4 && num != 8)
				{
					throw new ArgumentException("button.Length must be 0, 4, or 8! Length: " + num.ToString());
				}
				for (int i = 0; i < num; i++)
				{
					base.ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(A_4[i], A_5[i]);
				}
				this.DjYEgoNYKVFcoboLKtuOGTsAeCRX = A_4;
				this.jhdKjYFoeFhljsCdABRXtoftITJD = A_5;
				this.BZVSKUJVRdfoDJCddaZACisreGWS = num;
				this.uTKxxmYQwOKwpcsJrBADdzmXSjnx = new ReadOnlyCollection<Controller.Button>(A_4);
			}

			// Token: 0x0600037A RID: 890 RVA: 0x0003E0C4 File Offset: 0x0003C2C4
			internal void BYndhcCjoGLFQtoyXbjVnEIBOAscb(UpdateLoopType A_1, ControllerDataUpdater A_2)
			{
				if (this.BZVSKUJVRdfoDJCddaZACisreGWS == 0)
				{
					return;
				}
				if (this.BZVSKUJVRdfoDJCddaZACisreGWS == 8 && (this.FlgddNEDrHlaSiQcKjoQTQvoZEyt || ReInput.configVars.force4WayHats))
				{
					this.oTuKSHnoLLhUZYohROehmAKOyCEq(this.DjYEgoNYKVFcoboLKtuOGTsAeCRX[0], this.jhdKjYFoeFhljsCdABRXtoftITJD[0], this.jhdKjYFoeFhljsCdABRXtoftITJD[7], this.jhdKjYFoeFhljsCdABRXtoftITJD[1], A_1, A_2);
					this.oTuKSHnoLLhUZYohROehmAKOyCEq(this.DjYEgoNYKVFcoboLKtuOGTsAeCRX[2], this.jhdKjYFoeFhljsCdABRXtoftITJD[2], this.jhdKjYFoeFhljsCdABRXtoftITJD[1], this.jhdKjYFoeFhljsCdABRXtoftITJD[3], A_1, A_2);
					this.oTuKSHnoLLhUZYohROehmAKOyCEq(this.DjYEgoNYKVFcoboLKtuOGTsAeCRX[4], this.jhdKjYFoeFhljsCdABRXtoftITJD[4], this.jhdKjYFoeFhljsCdABRXtoftITJD[5], this.jhdKjYFoeFhljsCdABRXtoftITJD[3], A_1, A_2);
					this.oTuKSHnoLLhUZYohROehmAKOyCEq(this.DjYEgoNYKVFcoboLKtuOGTsAeCRX[6], this.jhdKjYFoeFhljsCdABRXtoftITJD[6], this.jhdKjYFoeFhljsCdABRXtoftITJD[5], this.jhdKjYFoeFhljsCdABRXtoftITJD[7], A_1, A_2);
					this.bgqwDFrmJwsVCwxJfwaRsvYcrgdr(this.DjYEgoNYKVFcoboLKtuOGTsAeCRX[1], this.jhdKjYFoeFhljsCdABRXtoftITJD[1], A_1, A_2);
					this.bgqwDFrmJwsVCwxJfwaRsvYcrgdr(this.DjYEgoNYKVFcoboLKtuOGTsAeCRX[3], this.jhdKjYFoeFhljsCdABRXtoftITJD[3], A_1, A_2);
					this.bgqwDFrmJwsVCwxJfwaRsvYcrgdr(this.DjYEgoNYKVFcoboLKtuOGTsAeCRX[5], this.jhdKjYFoeFhljsCdABRXtoftITJD[5], A_1, A_2);
					this.bgqwDFrmJwsVCwxJfwaRsvYcrgdr(this.DjYEgoNYKVFcoboLKtuOGTsAeCRX[7], this.jhdKjYFoeFhljsCdABRXtoftITJD[7], A_1, A_2);
					return;
				}
				for (int i = 0; i < this.DjYEgoNYKVFcoboLKtuOGTsAeCRX.Length; i++)
				{
					if (this.DjYEgoNYKVFcoboLKtuOGTsAeCRX[i] != null)
					{
						this.DjYEgoNYKVFcoboLKtuOGTsAeCRX[i].omLoNjSdvJomxtDINazTcOlWPflHA(A_1, this.jhdKjYFoeFhljsCdABRXtoftITJD[i], A_2);
					}
				}
			}

			// Token: 0x0600037B RID: 891 RVA: 0x0003E234 File Offset: 0x0003C434
			private void oTuKSHnoLLhUZYohROehmAKOyCEq(Controller.Button A_1, int A_2, int A_3, int A_4, UpdateLoopType A_5, ControllerDataUpdater A_6)
			{
				if (A_1 == null || A_2 < 0 || A_2 >= A_6.buttonCount)
				{
					return;
				}
				if (!A_1.isPressureSensitive)
				{
					if (A_3 >= 0 && A_3 < A_6.buttonCount)
					{
						A_6.buttonValues[A_2] |= A_6.buttonValues[A_3];
					}
					if (A_4 >= 0 && A_4 < A_6.buttonCount)
					{
						A_6.buttonValues[A_2] |= A_6.buttonValues[A_4];
					}
				}
				else
				{
					A_6.buttonPressureValues[A_2] = MathTools.MaxMagnitude(A_6.buttonPressureValues[A_2], MathTools.MaxMagnitude((A_3 >= 0 && A_3 < A_6.buttonCount) ? A_6.buttonPressureValues[A_3] : 0f, (A_4 >= 0 && A_4 < A_6.buttonCount) ? A_6.buttonPressureValues[A_4] : 0f));
				}
				A_1.omLoNjSdvJomxtDINazTcOlWPflHA(A_5, A_2, A_6);
			}

			// Token: 0x0600037C RID: 892 RVA: 0x000144C2 File Offset: 0x000126C2
			private void bgqwDFrmJwsVCwxJfwaRsvYcrgdr(Controller.Button A_1, int A_2, UpdateLoopType A_3, ControllerDataUpdater A_4)
			{
				if (A_1 == null || A_2 < 0 || A_2 >= A_4.buttonCount)
				{
					return;
				}
				if (!A_1.isPressureSensitive)
				{
					A_4.buttonValues[A_2] = false;
				}
				else
				{
					A_4.buttonPressureValues[A_2] = 0f;
				}
				A_1.omLoNjSdvJomxtDINazTcOlWPflHA(A_3, A_2, A_4);
			}

			// Token: 0x040002C6 RID: 710
			private const int ikqfLEKAjesSajDQouykbmhWwUoGA = 8;

			// Token: 0x040002C7 RID: 711
			private const int NYsFBpaXfdbDVtpopgZpMxdJyBPr = 0;

			// Token: 0x040002C8 RID: 712
			private const int sbisOIVMvZfUCneEVRYenKatqHqK = 1;

			// Token: 0x040002C9 RID: 713
			private const int BPvEIxjUWCCHJcPojkulZCekKveMA = 2;

			// Token: 0x040002CA RID: 714
			private const int ckhaEYrgLwNENYrDhNjHcceWGqMt = 3;

			// Token: 0x040002CB RID: 715
			private const int HBLjySXkeNtvkysvxmxZqBcRCCgHA = 4;

			// Token: 0x040002CC RID: 716
			private const int THNYRtnOhmrNQGHfEzgWAXMWALkk = 5;

			// Token: 0x040002CD RID: 717
			private const int VpxupUlodsfrwHeyJhMESJCoLpMeb = 6;

			// Token: 0x040002CE RID: 718
			private const int icJncooVDKgsnKezoQzGOXxbAayB = 7;

			// Token: 0x040002CF RID: 719
			private readonly int BZVSKUJVRdfoDJCddaZACisreGWS;

			// Token: 0x040002D0 RID: 720
			private readonly Controller.Button[] DjYEgoNYKVFcoboLKtuOGTsAeCRX;

			// Token: 0x040002D1 RID: 721
			private readonly ReadOnlyCollection<Controller.Button> uTKxxmYQwOKwpcsJrBADdzmXSjnx;

			// Token: 0x040002D2 RID: 722
			private readonly int[] jhdKjYFoeFhljsCdABRXtoftITJD;

			// Token: 0x040002D3 RID: 723
			private bool FlgddNEDrHlaSiQcKjoQTQvoZEyt;
		}

		// Token: 0x02000053 RID: 83
		[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
		public abstract class Extension
		{
			// Token: 0x170000FE RID: 254
			// (get) Token: 0x0600037D RID: 893 RVA: 0x00014502 File Offset: 0x00012702
			internal bool isJoystickConnected
			{
				get
				{
					return this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb != null && this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb._isConnected;
				}
			}

			// Token: 0x170000FF RID: 255
			// (get) Token: 0x0600037E RID: 894 RVA: 0x00014519 File Offset: 0x00012719
			internal bool enabled
			{
				get
				{
					return this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb != null && this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb.enabled;
				}
			}

			// Token: 0x17000100 RID: 256
			// (get) Token: 0x0600037F RID: 895 RVA: 0x00014530 File Offset: 0x00012730
			internal Controller controller
			{
				get
				{
					return this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb;
				}
			}

			// Token: 0x06000380 RID: 896 RVA: 0x00014538 File Offset: 0x00012738
			internal Extension(IControllerExtensionSource A_1)
			{
				this._reInputId = ReInput.id;
				this.ZTeSQwqlYiAJKIZqAUGCiibcWGOz(A_1);
			}

			// Token: 0x06000381 RID: 897 RVA: 0x00014552 File Offset: 0x00012752
			internal Extension(Controller.Extension A_1)
				: this(A_1.hMLncridNvodxaJbGlkcSYRGdtgb)
			{
				this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb = A_1.jrvcFGeRdgfvwnPUNnLhWOITJfOgb;
			}

			// Token: 0x06000382 RID: 898 RVA: 0x0003E31C File Offset: 0x0003C51C
			internal T GetController<T>() where T : Controller
			{
				if (this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb == null)
				{
					return default(T);
				}
				return this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb as T;
			}

			// Token: 0x06000383 RID: 899 RVA: 0x0001456C File Offset: 0x0001276C
			internal void SetController(Controller controller)
			{
				this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb = controller;
			}

			// Token: 0x06000384 RID: 900 RVA: 0x00014575 File Offset: 0x00012775
			[CustomObfuscation(rename = false)]
			internal IControllerExtensionSource GetSource()
			{
				return this.hMLncridNvodxaJbGlkcSYRGdtgb;
			}

			// Token: 0x06000385 RID: 901 RVA: 0x0001457D File Offset: 0x0001277D
			internal void SetSource(Controller.Extension extension)
			{
				if (extension == null)
				{
					this.ZTeSQwqlYiAJKIZqAUGCiibcWGOz(null);
					return;
				}
				this.ZTeSQwqlYiAJKIZqAUGCiibcWGOz(extension.hMLncridNvodxaJbGlkcSYRGdtgb);
			}

			// Token: 0x06000386 RID: 902 RVA: 0x00014596 File Offset: 0x00012796
			private void ZTeSQwqlYiAJKIZqAUGCiibcWGOz(IControllerExtensionSource A_1)
			{
				this.hMLncridNvodxaJbGlkcSYRGdtgb = A_1;
				this.SourceUpdated(this.hMLncridNvodxaJbGlkcSYRGdtgb);
			}

			// Token: 0x06000387 RID: 903 RVA: 0x00011D31 File Offset: 0x0000FF31
			internal virtual void Clear()
			{
			}

			// Token: 0x06000388 RID: 904
			internal abstract void SourceUpdated(IControllerExtensionSource source);

			// Token: 0x06000389 RID: 905
			internal abstract void UpdateData(UpdateLoopType updateLoop);

			// Token: 0x0600038A RID: 906
			internal abstract Controller.Extension Clone();

			// Token: 0x040002D4 RID: 724
			private Controller jrvcFGeRdgfvwnPUNnLhWOITJfOgb;

			// Token: 0x040002D5 RID: 725
			private IControllerExtensionSource hMLncridNvodxaJbGlkcSYRGdtgb;

			// Token: 0x040002D6 RID: 726
			internal readonly int _reInputId;
		}

		// Token: 0x02000054 RID: 84
		[CompilerGenerated]
		[Serializable]
		private sealed class moRJlUiHYaXAwWNeXsunQgFhmCKg
		{
			// Token: 0x0600038D RID: 909 RVA: 0x000145B7 File Offset: 0x000127B7
			internal bool fnevCkcUbdvXOwfOiwyXpzWrTUXX(Controller A_1, Guid A_2)
			{
				return A_1.ImplementsTemplate(A_2);
			}

			// Token: 0x0600038E RID: 910 RVA: 0x000145C0 File Offset: 0x000127C0
			internal bool UUiODtglvtlycnrCZqNcKLgBiJnk(Controller A_1, Type A_2)
			{
				return A_1.ImplementsTemplate(A_2);
			}

			// Token: 0x040002D7 RID: 727
			public static readonly Controller.moRJlUiHYaXAwWNeXsunQgFhmCKg <>9 = new Controller.moRJlUiHYaXAwWNeXsunQgFhmCKg();

			// Token: 0x040002D8 RID: 728
			public static Func<Controller, Guid, bool> <>9__158_0;

			// Token: 0x040002D9 RID: 729
			public static Func<Controller, Type, bool> <>9__161_0;
		}
	}
}
