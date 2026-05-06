using System;
using System.Collections.Generic;
using Rewired.Interfaces;
using Rewired.Utils;
using UnityEngine;

namespace Rewired
{
	// Token: 0x0200005E RID: 94
	public sealed class Keyboard : ControllerWithMap
	{
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00041080 File Offset: 0x0003F280
		private static KeyboardKeyCode[] dtPrpAsZDCLsLRlrltOzuwrwJRyW
		{
			get
			{
				if (Keyboard.sJUoeEFsmHNSRjeNIcgFYogxcIthA == null)
				{
					int[] keyboardKeyValues = Consts._keyboardKeyValues;
					int num = keyboardKeyValues.Length;
					Keyboard.sJUoeEFsmHNSRjeNIcgFYogxcIthA = new KeyboardKeyCode[num];
					for (int i = 0; i < num; i++)
					{
						Keyboard.sJUoeEFsmHNSRjeNIcgFYogxcIthA[i] = (KeyboardKeyCode)keyboardKeyValues[i];
					}
				}
				return Keyboard.sJUoeEFsmHNSRjeNIcgFYogxcIthA;
			}
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x000410C4 File Offset: 0x0003F2C4
		internal Keyboard(string A_1, IUnifiedKeyboardSource A_2)
			: this(0, A_2.inputSource, A_1, InputTools.FormatHardwareIdentifierString(A_1), A_2.hardwareMap, 132, (A_2 != null) ? A_2.controllerExtension : null, new ControllerDataUpdater(A_2.inputSource, 0, 132, null))
		{
			Keyboard.yGrKEtoxYPPWhhusGPuDIoWzteJI = MiscTools.CreateGuidHashSHA1("[Universal Keyboard]");
			int[] keyboardKeyValues = Consts._keyboardKeyValues;
			int num = keyboardKeyValues.Length;
			for (int i = 0; i < num; i++)
			{
				if (keyboardKeyValues[i] > this.hEliaVKgAePHRiOJUTLiBSlkdjEpb)
				{
					this.hEliaVKgAePHRiOJUTLiBSlkdjEpb = keyboardKeyValues[i];
				}
			}
			this.nRACIIEJDrSpzlPGplNQgzpkFWckA = new int[this.hEliaVKgAePHRiOJUTLiBSlkdjEpb + 1];
			ArrayTools.Fill<int>(this.nRACIIEJDrSpzlPGplNQgzpkFWckA, -1);
			for (int j = 0; j < num; j++)
			{
				this.nRACIIEJDrSpzlPGplNQgzpkFWckA[keyboardKeyValues[j]] = j;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb = A_2;
			this.QQrJzAxiOhqbwnvVpdTFoYZtFTOQ();
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0004118C File Offset: 0x0003F38C
		private Keyboard(int A_1, InputSource A_2, string A_3, string A_4, HardwareControllerMap_Game A_5, int A_6, Controller.Extension A_7, ControllerDataUpdater A_8)
			: base(A_1, A_2, A_3, A_3, A_4, ControllerType.Keyboard, Consts.hardwareTypeGuid_universalKeyboard, A_6, null, A_5, A_7, A_8)
		{
			Keyboard.YVFmaWLNEEdnnKjNkUbwpdDICIiEA = this;
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x00014C33 File Offset: 0x00012E33
		public override Guid deviceInstanceGuid
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return Guid.Empty;
				}
				return Keyboard.yGrKEtoxYPPWhhusGPuDIoWzteJI;
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x000411BC File Offset: 0x0003F3BC
		public bool GetKey(KeyCode keyCode)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (keyCode > (KeyCode)this.hEliaVKgAePHRiOJUTLiBSlkdjEpb)
			{
				return false;
			}
			int num = this.nRACIIEJDrSpzlPGplNQgzpkFWckA[(int)keyCode];
			return num >= 0 && this.buttons[num].value;
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0004120C File Offset: 0x0003F40C
		public bool GetKeyDown(KeyCode keyCode)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (keyCode > (KeyCode)this.hEliaVKgAePHRiOJUTLiBSlkdjEpb)
			{
				return false;
			}
			int num = this.nRACIIEJDrSpzlPGplNQgzpkFWckA[(int)keyCode];
			return num >= 0 && this.buttons[num].justPressed;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0004125C File Offset: 0x0003F45C
		public bool GetKeyUp(KeyCode keyCode)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (keyCode > (KeyCode)this.hEliaVKgAePHRiOJUTLiBSlkdjEpb)
			{
				return false;
			}
			int num = this.nRACIIEJDrSpzlPGplNQgzpkFWckA[(int)keyCode];
			return num >= 0 && this.buttons[num].justReleased;
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x000412AC File Offset: 0x0003F4AC
		public bool GetKeyDoublePressHold(KeyCode keyCode, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (keyCode > (KeyCode)this.hEliaVKgAePHRiOJUTLiBSlkdjEpb)
			{
				return false;
			}
			int num = this.nRACIIEJDrSpzlPGplNQgzpkFWckA[(int)keyCode];
			return num >= 0 && this.buttons[num].DoublePressedAndHeld(speed);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x000412FC File Offset: 0x0003F4FC
		public bool GetKeyDoublePressHold(KeyCode keyCode)
		{
			if (keyCode > (KeyCode)this.hEliaVKgAePHRiOJUTLiBSlkdjEpb)
			{
				return false;
			}
			int num = this.nRACIIEJDrSpzlPGplNQgzpkFWckA[(int)keyCode];
			return num >= 0 && this.buttons[num].DoublePressedAndHeld(0f);
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00041338 File Offset: 0x0003F538
		public bool GetKeyDoublePressDown(KeyCode keyCode, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (keyCode > (KeyCode)this.hEliaVKgAePHRiOJUTLiBSlkdjEpb)
			{
				return false;
			}
			int num = this.nRACIIEJDrSpzlPGplNQgzpkFWckA[(int)keyCode];
			return num >= 0 && this.buttons[num].JustDoublePressed(speed);
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00041388 File Offset: 0x0003F588
		public bool GetKeyDoublePressDown(KeyCode keyCode)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (keyCode > (KeyCode)this.hEliaVKgAePHRiOJUTLiBSlkdjEpb)
			{
				return false;
			}
			int num = this.nRACIIEJDrSpzlPGplNQgzpkFWckA[(int)keyCode];
			return num >= 0 && this.buttons[num].JustDoublePressed(0f);
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x000413DC File Offset: 0x0003F5DC
		public bool GetKeyPrev(KeyCode keyCode)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (keyCode > (KeyCode)this.hEliaVKgAePHRiOJUTLiBSlkdjEpb)
			{
				return false;
			}
			int num = this.nRACIIEJDrSpzlPGplNQgzpkFWckA[(int)keyCode];
			return num >= 0 && this.buttons[num].valuePrev;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0004142C File Offset: 0x0003F62C
		public double GetKeyTimePressed(KeyCode keyCode)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (keyCode > (KeyCode)this.hEliaVKgAePHRiOJUTLiBSlkdjEpb)
			{
				return 0.0;
			}
			int num = this.nRACIIEJDrSpzlPGplNQgzpkFWckA[(int)keyCode];
			if (num < 0)
			{
				return 0.0;
			}
			return this.buttons[num].timePressed;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00041494 File Offset: 0x0003F694
		public double GetKeyTimeUnpressed(KeyCode keyCode)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (keyCode > (KeyCode)this.hEliaVKgAePHRiOJUTLiBSlkdjEpb)
			{
				return 0.0;
			}
			int num = this.nRACIIEJDrSpzlPGplNQgzpkFWckA[(int)keyCode];
			if (num < 0)
			{
				return 0.0;
			}
			return this.buttons[num].timeUnpressed;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x000414FC File Offset: 0x0003F6FC
		public bool GetModifierKey(ModifierKey key)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			Controller.Button button;
			Controller.Button button2;
			return this.BWueTXajjInJUMkEdwxkoLNTFgbT(out button, out button2, key) && (button.value || button2.value);
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00041548 File Offset: 0x0003F748
		public bool GetModifierKeyDown(ModifierKey key)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			Controller.Button button;
			Controller.Button button2;
			return this.BWueTXajjInJUMkEdwxkoLNTFgbT(out button, out button2, key) && (button.value || button2.value) && !button.valuePrev && !button2.valuePrev;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x000415A4 File Offset: 0x0003F7A4
		public bool GetModifierKeyUp(ModifierKey key)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			Controller.Button button;
			Controller.Button button2;
			return this.BWueTXajjInJUMkEdwxkoLNTFgbT(out button, out button2, key) && !button.value && !button2.value && (button.valuePrev || button2.valuePrev);
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00041600 File Offset: 0x0003F800
		public bool GetModifierKeyPrev(ModifierKey key)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			Controller.Button button;
			Controller.Button button2;
			return this.BWueTXajjInJUMkEdwxkoLNTFgbT(out button, out button2, key) && (button.valuePrev || button2.valuePrev);
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0004164C File Offset: 0x0003F84C
		public double GetModifierKeyTimePressed(ModifierKey key)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			Controller.Button button;
			Controller.Button button2;
			if (!this.BWueTXajjInJUMkEdwxkoLNTFgbT(out button, out button2, key))
			{
				return 0.0;
			}
			return MathTools.Max(button.timePressed, button2.timePressed);
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x000416A4 File Offset: 0x0003F8A4
		public double GetModifierKeyTimeUnpressed(ModifierKey key)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			Controller.Button button;
			Controller.Button button2;
			if (!this.BWueTXajjInJUMkEdwxkoLNTFgbT(out button, out button2, key))
			{
				return 0.0;
			}
			return MathTools.Min(button.timeUnpressed, button2.timeUnpressed);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00014C59 File Offset: 0x00012E59
		public KeyCode GetKeyCodeByButtonIndex(int buttonIndex)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return KeyCode.None;
			}
			return Keyboard.EbHpvaoMNLaZxbdXwZpHnMdiEpYP(Keyboard.GetKeyboardKeyCodeByButtonIndex(buttonIndex));
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00014C81 File Offset: 0x00012E81
		public KeyCode GetKeyCodeById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return KeyCode.None;
			}
			return this.GetKeyCodeByButtonIndex(base.GetButtonIndexById(elementIdentifierId));
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00014CAB File Offset: 0x00012EAB
		public int GetButtonIndexByKeyCode(KeyCode keyCode)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return -1;
			}
			if (keyCode > (KeyCode)this.hEliaVKgAePHRiOJUTLiBSlkdjEpb)
			{
				return -1;
			}
			return this.nRACIIEJDrSpzlPGplNQgzpkFWckA[(int)keyCode];
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x000416FC File Offset: 0x0003F8FC
		public ControllerElementIdentifier GetElementIdentifierByKeyCode(KeyCode keyCode)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			if (keyCode > (KeyCode)this.hEliaVKgAePHRiOJUTLiBSlkdjEpb)
			{
				return null;
			}
			int num = this.nRACIIEJDrSpzlPGplNQgzpkFWckA[(int)keyCode];
			if (num < 0)
			{
				return null;
			}
			return this.jFRrwseBEkEHprWciuqausBhNhMQ.buttonElementIdentifiers_cache[num];
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0004174C File Offset: 0x0003F94C
		public ControllerPollingInfo PollForFirstKey()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
			}
			int count = Consts.keyboardKeyValues.Count;
			for (int i = 0; i < count; i++)
			{
				KeyCode keyCode = (KeyCode)Consts.keyboardKeyValues[i];
				if (this.GetKey(keyCode))
				{
					return new ControllerPollingInfo(true, -1, this.id, this._name, this._type, ControllerElementType.Button, i, Pole.Positive, Keyboard.GetKeyName(keyCode), this.jFRrwseBEkEHprWciuqausBhNhMQ.buttonElementIdentifierIds[i], keyCode);
				}
			}
			return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00014CDB File Offset: 0x00012EDB
		public IEnumerable<ControllerPollingInfo> PollForAllKeys()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			int count = Consts.keyboardKeyValues.Count;
			int num;
			for (int i = 0; i < count; i = num + 1)
			{
				KeyCode keyCode = (KeyCode)Consts.keyboardKeyValues[i];
				if (this.GetKey(keyCode))
				{
					yield return new ControllerPollingInfo(true, -1, this.id, this._name, this._type, ControllerElementType.Button, i, Pole.Positive, Keyboard.GetKeyName(keyCode), this.jFRrwseBEkEHprWciuqausBhNhMQ.buttonElementIdentifierIds[i], keyCode);
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00014CEB File Offset: 0x00012EEB
		public IEnumerable<ControllerPollingInfo> PollForAllKeysDown()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			int count = Consts.keyboardKeyValues.Count;
			int num;
			for (int i = 0; i < count; i = num + 1)
			{
				KeyCode keyCode = (KeyCode)Consts.keyboardKeyValues[i];
				if (this.GetKeyDown(keyCode))
				{
					yield return new ControllerPollingInfo(true, -1, this.id, this._name, this._type, ControllerElementType.Button, i, Pole.Positive, Keyboard.GetKeyName(keyCode), this.jFRrwseBEkEHprWciuqausBhNhMQ.buttonElementIdentifierIds[i], keyCode);
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x000417DC File Offset: 0x0003F9DC
		public ControllerPollingInfo PollForFirstKeyDown()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
			}
			int count = Consts.keyboardKeyValues.Count;
			for (int i = 0; i < count; i++)
			{
				KeyCode keyCode = (KeyCode)Consts.keyboardKeyValues[i];
				if (this.GetKeyDown(keyCode))
				{
					return new ControllerPollingInfo(true, -1, this.id, this._name, this._type, ControllerElementType.Button, i, Pole.Positive, Keyboard.GetKeyName(keyCode), this.jFRrwseBEkEHprWciuqausBhNhMQ.buttonElementIdentifierIds[i], keyCode);
				}
			}
			return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00014CFB File Offset: 0x00012EFB
		public override ControllerPollingInfo PollForFirstButton()
		{
			return this.PollForFirstKey();
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00014D03 File Offset: 0x00012F03
		public override ControllerPollingInfo PollForFirstButtonDown()
		{
			return this.PollForFirstKeyDown();
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00014D0B File Offset: 0x00012F0B
		public override IEnumerable<ControllerPollingInfo> PollForAllButtons()
		{
			return this.PollForAllKeys();
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00014D13 File Offset: 0x00012F13
		public override IEnumerable<ControllerPollingInfo> PollForAllButtonsDown()
		{
			return this.PollForAllKeysDown();
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00014D1B File Offset: 0x00012F1B
		public static bool IsModifierKey(KeyCode key)
		{
			return key != KeyCode.None && key - KeyCode.RightShift <= 7;
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00014D1B File Offset: 0x00012F1B
		internal static bool kdrEjNdHAagwLXOyLgONjvbJxirf(KeyboardKeyCode A_0)
		{
			return A_0 != KeyboardKeyCode.None && A_0 - KeyboardKeyCode.RightShift <= 7;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00014D31 File Offset: 0x00012F31
		public static ModifierKey KeyCodeToModifierKey(KeyCode key)
		{
			if (key == KeyCode.None)
			{
				return ModifierKey.None;
			}
			switch (key)
			{
			case KeyCode.RightShift:
			case KeyCode.LeftShift:
				return ModifierKey.Shift;
			case KeyCode.RightControl:
			case KeyCode.LeftControl:
				return ModifierKey.Control;
			case KeyCode.RightAlt:
			case KeyCode.LeftAlt:
				return ModifierKey.Alt;
			case KeyCode.RightMeta:
			case KeyCode.LeftMeta:
				return ModifierKey.Command;
			default:
				return ModifierKey.None;
			}
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0004186C File Offset: 0x0003FA6C
		public static ModifierKeyFlags KeyCodeToModifierKeyFlags(KeyCode key)
		{
			switch (key)
			{
			case KeyCode.RightShift:
				return ModifierKeyFlags.RightShift;
			case KeyCode.LeftShift:
				return ModifierKeyFlags.LeftShift;
			case KeyCode.RightControl:
				return ModifierKeyFlags.RightControl;
			case KeyCode.LeftControl:
				return ModifierKeyFlags.LeftControl;
			case KeyCode.RightAlt:
				return ModifierKeyFlags.RightAlt;
			case KeyCode.LeftAlt:
				return ModifierKeyFlags.LeftAlt;
			case KeyCode.RightMeta:
				return ModifierKeyFlags.RightCommand;
			case KeyCode.LeftMeta:
				return ModifierKeyFlags.LeftCommand;
			default:
				return ModifierKeyFlags.None;
			}
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x000418C0 File Offset: 0x0003FAC0
		public static bool ModifierKeyFlagsContain(ModifierKeyFlags flags, ModifierKey key)
		{
			switch (key)
			{
			case ModifierKey.None:
				return false;
			case ModifierKey.Control:
				return (flags & ModifierKeyFlags.LeftControl) == ModifierKeyFlags.LeftControl || (flags & ModifierKeyFlags.RightControl) == ModifierKeyFlags.RightControl;
			case ModifierKey.Alt:
				return (flags & ModifierKeyFlags.LeftAlt) == ModifierKeyFlags.LeftAlt || (flags & ModifierKeyFlags.RightAlt) == ModifierKeyFlags.RightAlt;
			case ModifierKey.Shift:
				return (flags & ModifierKeyFlags.LeftShift) == ModifierKeyFlags.LeftShift || (flags & ModifierKeyFlags.RightShift) == ModifierKeyFlags.RightShift;
			case ModifierKey.Command:
				return (flags & ModifierKeyFlags.LeftCommand) == ModifierKeyFlags.LeftCommand || (flags & ModifierKeyFlags.RightCommand) == ModifierKeyFlags.RightCommand;
			default:
				return false;
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00041944 File Offset: 0x0003FB44
		public static bool ModifierKeyFlagsContain(ModifierKeyFlags flags, KeyCode key)
		{
			if (key == KeyCode.None)
			{
				return false;
			}
			switch (key)
			{
			case KeyCode.RightShift:
				return (flags & ModifierKeyFlags.RightShift) == ModifierKeyFlags.RightShift;
			case KeyCode.LeftShift:
				return (flags & ModifierKeyFlags.LeftShift) == ModifierKeyFlags.LeftShift;
			case KeyCode.RightControl:
				return (flags & ModifierKeyFlags.RightControl) == ModifierKeyFlags.RightControl;
			case KeyCode.LeftControl:
				return (flags & ModifierKeyFlags.LeftControl) == ModifierKeyFlags.LeftControl;
			case KeyCode.RightAlt:
				return (flags & ModifierKeyFlags.RightAlt) == ModifierKeyFlags.RightAlt;
			case KeyCode.LeftAlt:
				return (flags & ModifierKeyFlags.LeftAlt) == ModifierKeyFlags.LeftAlt;
			case KeyCode.RightMeta:
				return (flags & ModifierKeyFlags.RightCommand) == ModifierKeyFlags.RightCommand;
			case KeyCode.LeftMeta:
				return (flags & ModifierKeyFlags.LeftCommand) == ModifierKeyFlags.LeftCommand;
			default:
				return false;
			}
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x000419E4 File Offset: 0x0003FBE4
		public static ModifierKey ModifierKeyFlagsToModifierKey(ModifierKeyFlags flags)
		{
			if ((flags & ModifierKeyFlags.LeftControl) == ModifierKeyFlags.LeftControl)
			{
				return ModifierKey.Control;
			}
			if ((flags & ModifierKeyFlags.RightControl) == ModifierKeyFlags.RightControl)
			{
				return ModifierKey.Control;
			}
			if ((flags & ModifierKeyFlags.LeftAlt) == ModifierKeyFlags.LeftAlt)
			{
				return ModifierKey.Alt;
			}
			if ((flags & ModifierKeyFlags.RightAlt) == ModifierKeyFlags.RightAlt)
			{
				return ModifierKey.Alt;
			}
			if ((flags & ModifierKeyFlags.LeftShift) == ModifierKeyFlags.LeftShift)
			{
				return ModifierKey.Shift;
			}
			if ((flags & ModifierKeyFlags.RightShift) == ModifierKeyFlags.RightShift)
			{
				return ModifierKey.Shift;
			}
			if ((flags & ModifierKeyFlags.LeftCommand) == ModifierKeyFlags.LeftCommand)
			{
				return ModifierKey.Command;
			}
			if ((flags & ModifierKeyFlags.RightCommand) == ModifierKeyFlags.RightCommand)
			{
				return ModifierKey.Command;
			}
			return ModifierKey.None;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00041A40 File Offset: 0x0003FC40
		public static KeyCode ModifierKeyFlagsToKeyCode(ModifierKeyFlags flags)
		{
			if ((flags & ModifierKeyFlags.LeftControl) == ModifierKeyFlags.LeftControl)
			{
				return KeyCode.LeftControl;
			}
			if ((flags & ModifierKeyFlags.RightControl) == ModifierKeyFlags.RightControl)
			{
				return KeyCode.RightControl;
			}
			if ((flags & ModifierKeyFlags.LeftAlt) == ModifierKeyFlags.LeftAlt)
			{
				return KeyCode.LeftAlt;
			}
			if ((flags & ModifierKeyFlags.RightAlt) == ModifierKeyFlags.RightAlt)
			{
				return KeyCode.RightAlt;
			}
			if ((flags & ModifierKeyFlags.LeftShift) == ModifierKeyFlags.LeftShift)
			{
				return KeyCode.LeftShift;
			}
			if ((flags & ModifierKeyFlags.RightShift) == ModifierKeyFlags.RightShift)
			{
				return KeyCode.RightShift;
			}
			if ((flags & ModifierKeyFlags.LeftCommand) == ModifierKeyFlags.LeftCommand)
			{
				return KeyCode.LeftMeta;
			}
			if ((flags & ModifierKeyFlags.RightCommand) == ModifierKeyFlags.RightCommand)
			{
				return KeyCode.RightMeta;
			}
			return KeyCode.None;
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00014D6F File Offset: 0x00012F6F
		public static ModifierKeyFlags ModifierKeyToModifierKeyFlags(ModifierKey key)
		{
			switch (key)
			{
			case ModifierKey.None:
				return ModifierKeyFlags.None;
			case ModifierKey.Control:
				return ModifierKeyFlags.LeftControl | ModifierKeyFlags.RightControl;
			case ModifierKey.Alt:
				return ModifierKeyFlags.LeftAlt | ModifierKeyFlags.RightAlt;
			case ModifierKey.Shift:
				return ModifierKeyFlags.LeftShift | ModifierKeyFlags.RightShift;
			case ModifierKey.Command:
				return ModifierKeyFlags.LeftCommand | ModifierKeyFlags.RightCommand;
			default:
				return ModifierKeyFlags.None;
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00041ABC File Offset: 0x0003FCBC
		public static string GetKeyName(KeyCode key)
		{
			if (Keyboard.YVFmaWLNEEdnnKjNkUbwpdDICIiEA == null)
			{
				return string.Empty;
			}
			int buttonIndex = Keyboard.YVFmaWLNEEdnnKjNkUbwpdDICIiEA.GetButtonIndex(Keyboard.yLePueYInNJLKeVfeqjUgcZQNYyE(key));
			if (buttonIndex < 0)
			{
				return string.Empty;
			}
			return Keyboard.YVFmaWLNEEdnnKjNkUbwpdDICIiEA.ButtonElementIdentifiers[buttonIndex].name;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00041B08 File Offset: 0x0003FD08
		public static string GetKeyName(KeyCode key, ModifierKeyFlags flags)
		{
			string text = Keyboard.GetKeyName(key);
			if (flags != ModifierKeyFlags.None)
			{
				text = text + " + " + Keyboard.ModifierKeyFlagsToString(flags);
			}
			return text;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00041B34 File Offset: 0x0003FD34
		public static string ModifierKeyFlagsToString(ModifierKeyFlags flags, bool abbreviate)
		{
			int num = 0;
			string text = string.Empty;
			if (Keyboard.ModifierKeyFlagsContain(flags, ModifierKey.Control))
			{
				if (!abbreviate)
				{
					text += "Control";
				}
				else
				{
					text += "Ctrl";
				}
				num++;
			}
			if (Keyboard.ModifierKeyFlagsContain(flags, ModifierKey.Command))
			{
				if (num > 0)
				{
					text += " + ";
				}
				if (!abbreviate)
				{
					text += "Command";
				}
				else
				{
					text += "Cmd";
				}
				num++;
			}
			if (Keyboard.ModifierKeyFlagsContain(flags, ModifierKey.Alt))
			{
				if (num > 0)
				{
					text += " + ";
				}
				text += "Alt";
				num++;
			}
			if (num >= 3)
			{
				return text;
			}
			if (Keyboard.ModifierKeyFlagsContain(flags, ModifierKey.Shift))
			{
				if (num > 0)
				{
					text += " + ";
				}
				text += "Shift";
				num++;
			}
			return text;
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00014D9E File Offset: 0x00012F9E
		public static string ModifierKeyFlagsToString(ModifierKeyFlags flags)
		{
			return Keyboard.ModifierKeyFlagsToString(flags, false);
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00014DA7 File Offset: 0x00012FA7
		internal static KeyboardKeyCode yLePueYInNJLKeVfeqjUgcZQNYyE(KeyCode A_0)
		{
			return (KeyboardKeyCode)A_0;
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00014DA7 File Offset: 0x00012FA7
		internal static KeyCode EbHpvaoMNLaZxbdXwZpHnMdiEpYP(KeyboardKeyCode A_0)
		{
			return (KeyCode)A_0;
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00041C08 File Offset: 0x0003FE08
		internal static ModifierKeyFlags rZfBkXLWLtFTOgTAIJVOixKoTMnhA(ModifierKeyFlags A_0)
		{
			if ((A_0 & ModifierKeyFlags.LeftControl) == ModifierKeyFlags.LeftControl)
			{
				A_0 |= ModifierKeyFlags.RightControl;
			}
			if ((A_0 & ModifierKeyFlags.RightControl) == ModifierKeyFlags.RightControl)
			{
				A_0 |= ModifierKeyFlags.LeftControl;
			}
			if ((A_0 & ModifierKeyFlags.LeftCommand) == ModifierKeyFlags.LeftCommand)
			{
				A_0 |= ModifierKeyFlags.RightCommand;
			}
			if ((A_0 & ModifierKeyFlags.RightCommand) == ModifierKeyFlags.RightCommand)
			{
				A_0 |= ModifierKeyFlags.LeftCommand;
			}
			if ((A_0 & ModifierKeyFlags.LeftAlt) == ModifierKeyFlags.LeftAlt)
			{
				A_0 |= ModifierKeyFlags.RightAlt;
			}
			if ((A_0 & ModifierKeyFlags.RightAlt) == ModifierKeyFlags.RightAlt)
			{
				A_0 |= ModifierKeyFlags.LeftAlt;
			}
			if ((A_0 & ModifierKeyFlags.LeftShift) == ModifierKeyFlags.LeftShift)
			{
				A_0 |= ModifierKeyFlags.RightShift;
			}
			if ((A_0 & ModifierKeyFlags.RightShift) == ModifierKeyFlags.RightShift)
			{
				A_0 |= ModifierKeyFlags.LeftShift;
			}
			return A_0;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00041C84 File Offset: 0x0003FE84
		internal static int OJxARjahDxeYuBofillbftosddPnA(ModifierKeyFlags A_0)
		{
			if (A_0 == ModifierKeyFlags.None)
			{
				return 0;
			}
			int num = 0;
			if ((A_0 & ModifierKeyFlags.LeftControl) == ModifierKeyFlags.LeftControl)
			{
				num++;
			}
			else if ((A_0 & ModifierKeyFlags.RightControl) == ModifierKeyFlags.RightControl)
			{
				num++;
			}
			if ((A_0 & ModifierKeyFlags.LeftCommand) == ModifierKeyFlags.LeftCommand)
			{
				num++;
			}
			else if ((A_0 & ModifierKeyFlags.RightCommand) == ModifierKeyFlags.RightCommand)
			{
				num++;
			}
			if ((A_0 & ModifierKeyFlags.LeftAlt) == ModifierKeyFlags.LeftAlt)
			{
				num++;
			}
			else if ((A_0 & ModifierKeyFlags.RightAlt) == ModifierKeyFlags.RightAlt)
			{
				num++;
			}
			if ((A_0 & ModifierKeyFlags.LeftShift) == ModifierKeyFlags.LeftShift)
			{
				num++;
			}
			else if ((A_0 & ModifierKeyFlags.RightShift) == ModifierKeyFlags.RightShift)
			{
				num++;
			}
			return num;
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00014DAA File Offset: 0x00012FAA
		[CustomObfuscation(rename = false)]
		internal static KeyboardKeyCode GetKeyboardKeyCodeByButtonIndex(int buttonIndex)
		{
			if (buttonIndex > 132)
			{
				return KeyboardKeyCode.None;
			}
			return Keyboard.dtPrpAsZDCLsLRlrltOzuwrwJRyW[buttonIndex];
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00041D00 File Offset: 0x0003FF00
		internal static int nYAUwyzKSOBogojfrfatIEaFoBriA(KeyboardKeyCode A_0)
		{
			int buttonIndex = Keyboard.YVFmaWLNEEdnnKjNkUbwpdDICIiEA.GetButtonIndex(A_0);
			if (buttonIndex < 0)
			{
				return -1;
			}
			return Keyboard.YVFmaWLNEEdnnKjNkUbwpdDICIiEA.ButtonElementIdentifiers[buttonIndex].id;
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00014DBD File Offset: 0x00012FBD
		internal static void FmseCcIPdizoxfwINfqWorYmITeG(ref int A_0, ref KeyCode A_1)
		{
			if (A_1 != KeyCode.None)
			{
				A_0 = Keyboard.nYAUwyzKSOBogojfrfatIEaFoBriA(Keyboard.yLePueYInNJLKeVfeqjUgcZQNYyE(A_1));
				return;
			}
			A_1 = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.JHZZMWLFCfcovoLyOlyeqMGjZxfE.GetKeyCodeById(A_0);
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00014DE5 File Offset: 0x00012FE5
		internal override void OicMCWIVGBeRHNWpUanMWQUIFeoy(UpdateLoopType A_1)
		{
			this.hMLncridNvodxaJbGlkcSYRGdtgb.UpdateInputData(this.SXmuuKnphwDgBhAKwmqzFkxqMfpib);
			base.OicMCWIVGBeRHNWpUanMWQUIFeoy(A_1);
			this.YIQDbmOtihennDoryKqmONsrqZOE();
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00041D34 File Offset: 0x0003FF34
		internal void EGStzejXDkbVTyWoCNasjJUYidVX(UpdateLoopType A_1)
		{
			this.buttons[ThreadSafeUnityInput.Keyboard.keyValueIndex_Escape].omLoNjSdvJomxtDINazTcOlWPflHA(A_1, ThreadSafeUnityInput.Keyboard.keyValueIndex_Escape, this.SXmuuKnphwDgBhAKwmqzFkxqMfpib);
			this.buttons[ThreadSafeUnityInput.Keyboard.keyValueIndex_Menu].omLoNjSdvJomxtDINazTcOlWPflHA(A_1, ThreadSafeUnityInput.Keyboard.keyValueIndex_Menu, this.SXmuuKnphwDgBhAKwmqzFkxqMfpib);
			this.buttons[ThreadSafeUnityInput.Keyboard.keyValueIndex_F2].omLoNjSdvJomxtDINazTcOlWPflHA(A_1, ThreadSafeUnityInput.Keyboard.keyValueIndex_F2, this.SXmuuKnphwDgBhAKwmqzFkxqMfpib);
			this.buttons[ThreadSafeUnityInput.Keyboard.keyValueIndex_UpArrow].omLoNjSdvJomxtDINazTcOlWPflHA(A_1, ThreadSafeUnityInput.Keyboard.keyValueIndex_UpArrow, this.SXmuuKnphwDgBhAKwmqzFkxqMfpib);
			this.buttons[ThreadSafeUnityInput.Keyboard.keyValueIndex_RightArrow].omLoNjSdvJomxtDINazTcOlWPflHA(A_1, ThreadSafeUnityInput.Keyboard.keyValueIndex_RightArrow, this.SXmuuKnphwDgBhAKwmqzFkxqMfpib);
			this.buttons[ThreadSafeUnityInput.Keyboard.keyValueIndex_DownArrow].omLoNjSdvJomxtDINazTcOlWPflHA(A_1, ThreadSafeUnityInput.Keyboard.keyValueIndex_DownArrow, this.SXmuuKnphwDgBhAKwmqzFkxqMfpib);
			this.buttons[ThreadSafeUnityInput.Keyboard.keyValueIndex_LeftArrow].omLoNjSdvJomxtDINazTcOlWPflHA(A_1, ThreadSafeUnityInput.Keyboard.keyValueIndex_LeftArrow, this.SXmuuKnphwDgBhAKwmqzFkxqMfpib);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00041E0C File Offset: 0x0004000C
		internal bool EeFvLuWgNoofNKcslzpicKYsYkcq(KeyboardKeyCode A_1)
		{
			if (A_1 > (KeyboardKeyCode)this.hEliaVKgAePHRiOJUTLiBSlkdjEpb)
			{
				return false;
			}
			int num = this.nRACIIEJDrSpzlPGplNQgzpkFWckA[(int)A_1];
			return num >= 0 && this.buttons[num].value;
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00041E40 File Offset: 0x00040040
		internal bool teQfRsGmpHjqRLTHOWlvoCVbKsWZ(KeyboardKeyCode A_1)
		{
			if (A_1 > (KeyboardKeyCode)this.hEliaVKgAePHRiOJUTLiBSlkdjEpb)
			{
				return false;
			}
			int num = this.nRACIIEJDrSpzlPGplNQgzpkFWckA[(int)A_1];
			return num >= 0 && this.buttons[num].valuePrev;
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00041E74 File Offset: 0x00040074
		internal bool kgfYlqQHkOqgWYnFFpXBQKTQqZNA(KeyboardKeyCode A_1, ModifierKeyFlags A_2)
		{
			if (!this.EeFvLuWgNoofNKcslzpicKYsYkcq(A_1))
			{
				return false;
			}
			if (A_2 == ModifierKeyFlags.None)
			{
				return true;
			}
			if ((A_2 & this.EeUCSwbNXFUbKOomeBWsdalTLHYZA) != A_2)
			{
				return false;
			}
			double keyTimePressed = this.GetKeyTimePressed((KeyCode)A_1);
			return ((A_2 & ModifierKeyFlags.LeftControl) != ModifierKeyFlags.LeftControl || keyTimePressed <= this.GetModifierKeyTimePressed(ModifierKey.Control)) && ((A_2 & ModifierKeyFlags.LeftCommand) != ModifierKeyFlags.LeftCommand || keyTimePressed <= this.GetModifierKeyTimePressed(ModifierKey.Command)) && ((A_2 & ModifierKeyFlags.LeftAlt) != ModifierKeyFlags.LeftAlt || keyTimePressed <= this.GetModifierKeyTimePressed(ModifierKey.Alt)) && ((A_2 & ModifierKeyFlags.LeftShift) != ModifierKeyFlags.LeftShift || keyTimePressed <= this.GetModifierKeyTimePressed(ModifierKey.Shift));
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00014E05 File Offset: 0x00013005
		internal bool yZZjFAtFTfjuaXAVaLzVhGepPwWq(KeyboardKeyCode A_1, ModifierKeyFlags A_2)
		{
			return this.EeFvLuWgNoofNKcslzpicKYsYkcq(A_1) || this.GetModifierKey(Keyboard.ModifierKeyFlagsToModifierKey(A_2));
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00014E23 File Offset: 0x00013023
		[CustomObfuscation(rename = false)]
		internal int GetButtonIndex(KeyboardKeyCode keyCode)
		{
			if (keyCode > (KeyboardKeyCode)this.hEliaVKgAePHRiOJUTLiBSlkdjEpb)
			{
				return -1;
			}
			return this.nRACIIEJDrSpzlPGplNQgzpkFWckA[(int)keyCode];
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00041EF4 File Offset: 0x000400F4
		[CustomObfuscation(rename = false)]
		internal override void BakeMap(ControllerMap controllerMap)
		{
			if (controllerMap == null)
			{
				return;
			}
			IList<ActionElementMap> list = controllerMap.lTilxJeikQpexWaOkiMyZsCwvQsv;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				this.KCPUtbEmKNFoZAkoxilSEpINlBaCA(controllerMap, list[i]);
			}
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00014E38 File Offset: 0x00013038
		[CustomObfuscation(rename = false)]
		internal override void BakeActionElementMap(ControllerMap controllerMap, ActionElementMap map)
		{
			if (map == null)
			{
				return;
			}
			map.ooaKGGgAtqXRxOiqOJCJQwAmxMUg(controllerMap);
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00014E45 File Offset: 0x00013045
		internal override void XAirnyQMgVEOfKycQSuOAyFtPbzG()
		{
			base.XAirnyQMgVEOfKycQSuOAyFtPbzG();
			this.ubtrIRMCHzZWKbDvkRxBvgrQcOhC = ModifierKeyFlags.None;
			this.EeUCSwbNXFUbKOomeBWsdalTLHYZA = ModifierKeyFlags.None;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00014E5B File Offset: 0x0001305B
		internal override bool WdzUUqMDtTDjtjbGkpzaMNTdEpoFA(bool A_1)
		{
			if (!base.WdzUUqMDtTDjtjbGkpzaMNTdEpoFA(A_1))
			{
				return false;
			}
			if (this.hMLncridNvodxaJbGlkcSYRGdtgb is IGetSetEnabled)
			{
				(this.hMLncridNvodxaJbGlkcSYRGdtgb as IGetSetEnabled).enabled = A_1;
			}
			return true;
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00041F30 File Offset: 0x00040130
		private bool BWueTXajjInJUMkEdwxkoLNTFgbT(out Controller.Button A_1, out Controller.Button A_2, ModifierKey A_3)
		{
			A_1 = null;
			A_2 = null;
			switch (A_3)
			{
			case ModifierKey.None:
				return false;
			case ModifierKey.Control:
				A_1 = this.buttons[this.nRACIIEJDrSpzlPGplNQgzpkFWckA[306]];
				A_2 = this.buttons[this.nRACIIEJDrSpzlPGplNQgzpkFWckA[305]];
				return true;
			case ModifierKey.Alt:
				A_1 = this.buttons[this.nRACIIEJDrSpzlPGplNQgzpkFWckA[308]];
				A_2 = this.buttons[this.nRACIIEJDrSpzlPGplNQgzpkFWckA[307]];
				return true;
			case ModifierKey.Shift:
				A_1 = this.buttons[this.nRACIIEJDrSpzlPGplNQgzpkFWckA[304]];
				A_2 = this.buttons[this.nRACIIEJDrSpzlPGplNQgzpkFWckA[303]];
				return true;
			case ModifierKey.Command:
				A_1 = this.buttons[this.nRACIIEJDrSpzlPGplNQgzpkFWckA[310]];
				A_2 = this.buttons[this.nRACIIEJDrSpzlPGplNQgzpkFWckA[309]];
				return true;
			default:
				return false;
			}
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00042018 File Offset: 0x00040218
		private void YIQDbmOtihennDoryKqmONsrqZOE()
		{
			ModifierKeyFlags modifierKeyFlags = ModifierKeyFlags.None;
			if (this.buttons[this.nRACIIEJDrSpzlPGplNQgzpkFWckA[306]].value)
			{
				modifierKeyFlags |= ModifierKeyFlags.LeftControl;
			}
			if (this.buttons[this.nRACIIEJDrSpzlPGplNQgzpkFWckA[305]].value)
			{
				modifierKeyFlags |= ModifierKeyFlags.RightControl;
			}
			if (this.buttons[this.nRACIIEJDrSpzlPGplNQgzpkFWckA[310]].value)
			{
				modifierKeyFlags |= ModifierKeyFlags.LeftCommand;
			}
			if (this.buttons[this.nRACIIEJDrSpzlPGplNQgzpkFWckA[309]].value)
			{
				modifierKeyFlags |= ModifierKeyFlags.RightCommand;
			}
			if (this.buttons[this.nRACIIEJDrSpzlPGplNQgzpkFWckA[308]].value)
			{
				modifierKeyFlags |= ModifierKeyFlags.LeftAlt;
			}
			if (this.buttons[this.nRACIIEJDrSpzlPGplNQgzpkFWckA[307]].value)
			{
				modifierKeyFlags |= ModifierKeyFlags.RightAlt;
			}
			if (this.buttons[this.nRACIIEJDrSpzlPGplNQgzpkFWckA[304]].value)
			{
				modifierKeyFlags |= ModifierKeyFlags.LeftShift;
			}
			if (this.buttons[this.nRACIIEJDrSpzlPGplNQgzpkFWckA[303]].value)
			{
				modifierKeyFlags |= ModifierKeyFlags.RightShift;
			}
			this.ubtrIRMCHzZWKbDvkRxBvgrQcOhC = modifierKeyFlags;
			this.EeUCSwbNXFUbKOomeBWsdalTLHYZA = Keyboard.rZfBkXLWLtFTOgTAIJVOixKoTMnhA(modifierKeyFlags);
		}

		// Token: 0x04000310 RID: 784
		private static Keyboard YVFmaWLNEEdnnKjNkUbwpdDICIiEA;

		// Token: 0x04000311 RID: 785
		private readonly IUnifiedKeyboardSource hMLncridNvodxaJbGlkcSYRGdtgb;

		// Token: 0x04000312 RID: 786
		private ModifierKeyFlags ubtrIRMCHzZWKbDvkRxBvgrQcOhC;

		// Token: 0x04000313 RID: 787
		private ModifierKeyFlags EeUCSwbNXFUbKOomeBWsdalTLHYZA;

		// Token: 0x04000314 RID: 788
		private Func<KeyboardKeyCode, int> hVXaRmKRYZIYUNGrmwfWwiLTaEoq;

		// Token: 0x04000315 RID: 789
		private readonly int[] nRACIIEJDrSpzlPGplNQgzpkFWckA;

		// Token: 0x04000316 RID: 790
		private static KeyboardKeyCode[] sJUoeEFsmHNSRjeNIcgFYogxcIthA;

		// Token: 0x04000317 RID: 791
		private readonly int hEliaVKgAePHRiOJUTLiBSlkdjEpb;

		// Token: 0x04000318 RID: 792
		private static Guid yGrKEtoxYPPWhhusGPuDIoWzteJI;
	}
}
