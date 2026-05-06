using System;
using Rewired.Utils;

namespace Rewired
{
	// Token: 0x0200005C RID: 92
	public sealed class CustomController : ControllerWithAxes
	{
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x0001497B File Offset: 0x00012B7B
		public int sourceControllerId
		{
			get
			{
				return this.zmHVFfYhKmdJSjABvKAdiENNcybR;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x00014983 File Offset: 0x00012B83
		public override Guid deviceInstanceGuid
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return Guid.Empty;
				}
				return this.bFslbVoNIhtQoHPpSYyHHyEiPjsy;
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0003FEC8 File Offset: 0x0003E0C8
		internal CustomController(EpgoJaWugqhNVEYCCEKrGmNfysEM A_1)
			: this(A_1.gxOjfQMnwQucXEtioEavKZpGQMfv, A_1.TXHmZHqOLmHTmunZLMoRWGjvTGkh, A_1.PNZeqVgjmpiUSerouHWtYXaFcOPG, A_1.uzgwjpLnNgibHHMgpFXRrWZLSxeDA, A_1.kqjEkJdaqxhmLXfgvhCDSpogjCLaA, A_1.SWjSFwEuRASmfzFqKlQzgqCrnQMV, A_1.ZCKjiHICccXBPTnedVMQmgXCRMfZ, A_1.zZjWwYZInyqUlrargVncKPWdDpefA, A_1.iDYAHgITsXYbPFbMGjEmOEpRCJqCb, A_1.nOBLLujywYFYyeGwTTpzygrUFZGf, null, new ControllerDataUpdater(A_1.uzgwjpLnNgibHHMgpFXRrWZLSxeDA, A_1.zZjWwYZInyqUlrargVncKPWdDpefA, A_1.iDYAHgITsXYbPFbMGjEmOEpRCJqCb, null))
		{
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0003FF30 File Offset: 0x0003E130
		private CustomController(int A_1, int A_2, Guid A_3, InputSource A_4, string A_5, string A_6, string A_7, int A_8, int A_9, HardwareControllerMap_Game A_10, Controller.Extension A_11, ControllerDataUpdater A_12)
			: base(A_1, A_4, A_5, A_6, A_7, ControllerType.Custom, A_3, A_8, A_9, null, A_10, A_11, A_12)
		{
			this.zmHVFfYhKmdJSjABvKAdiENNcybR = A_2;
			this.bFslbVoNIhtQoHPpSYyHHyEiPjsy = MiscTools.CreateGuidHashSHA1("CustomController device instance GUID: sourceId = " + this.zmHVFfYhKmdJSjABvKAdiENNcybR.ToString() + ", controllerId = " + A_1.ToString());
			this.QQrJzAxiOhqbwnvVpdTFoYZtFTOQ();
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0003FF94 File Offset: 0x0003E194
		internal void cEzCKRaUWCRFMQEVBqKbJmLAQyVUB()
		{
			if (!this.dOIcMgCeebSiRmmFIqFIrZWhxzit)
			{
				return;
			}
			if (this.ERhJRQdAuWBOVbSGkblFHOxvfWJ != null)
			{
				for (int i = 0; i < this._axisCount; i++)
				{
					this.SXmuuKnphwDgBhAKwmqzFkxqMfpib.axisValues[i] = this.ERhJRQdAuWBOVbSGkblFHOxvfWJ.Invoke(i);
				}
			}
			if (this.qdhaKQxNKlDLlBpkNMjJoLTcpYJV != null)
			{
				for (int j = 0; j < this._buttonCount; j++)
				{
					this.SXmuuKnphwDgBhAKwmqzFkxqMfpib.buttonValues[j] = this.qdhaKQxNKlDLlBpkNMjJoLTcpYJV.Invoke(j);
				}
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00040010 File Offset: 0x0003E210
		public void SetAxisValue(int index, float value)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (!base.enabled)
			{
				return;
			}
			if (index < 0 || index >= this._axisCount)
			{
				Logger.LogWarning(index.ToString() + " is not a valid Axis index.");
				return;
			}
			this.SXmuuKnphwDgBhAKwmqzFkxqMfpib.axisValues[index] = value;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00040074 File Offset: 0x0003E274
		public void SetAxisValue(string elementName, float value)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (!base.enabled)
			{
				return;
			}
			int axisIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementName);
			if (axisIndex < 0 || axisIndex >= this._axisCount)
			{
				Logger.LogWarning("\"" + axisIndex.ToString() + "\" is not a valid Axis name.");
				return;
			}
			this.SXmuuKnphwDgBhAKwmqzFkxqMfpib.axisValues[axisIndex] = value;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x000400E8 File Offset: 0x0003E2E8
		public void SetAxisValueById(int elementId, float value)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (!base.enabled)
			{
				return;
			}
			int axisIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementId);
			if (axisIndex < 0 || axisIndex >= this._axisCount)
			{
				Logger.LogWarning(elementId.ToString() + " is not a valid Axis id.");
				return;
			}
			this.SXmuuKnphwDgBhAKwmqzFkxqMfpib.axisValues[axisIndex] = value;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00040158 File Offset: 0x0003E358
		public void SetButtonValue(int index, bool value)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (!base.enabled)
			{
				return;
			}
			if (index < 0 || index >= this._buttonCount)
			{
				Logger.LogWarning(index.ToString() + " is not a valid Button index.");
				return;
			}
			this.SXmuuKnphwDgBhAKwmqzFkxqMfpib.buttonValues[index] = value;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x000401BC File Offset: 0x0003E3BC
		public void SetButtonValue(string elementName, bool value)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (!base.enabled)
			{
				return;
			}
			int buttonIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementName);
			if (buttonIndex < 0 || buttonIndex >= this._buttonCount)
			{
				Logger.LogWarning("\"" + buttonIndex.ToString() + "\" is not a valid Button name.");
				return;
			}
			this.SXmuuKnphwDgBhAKwmqzFkxqMfpib.buttonValues[buttonIndex] = value;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00040230 File Offset: 0x0003E430
		public void SetButtonValueById(int elementId, bool value)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (!base.enabled)
			{
				return;
			}
			int buttonIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementId);
			if (buttonIndex < 0 || buttonIndex >= this._buttonCount)
			{
				Logger.LogWarning(elementId.ToString() + " is not a valid Button id.");
				return;
			}
			this.SXmuuKnphwDgBhAKwmqzFkxqMfpib.buttonValues[buttonIndex] = value;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x000149AA File Offset: 0x00012BAA
		public void SetAxisUpdateCallback(Func<int, float> callback)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			this.ERhJRQdAuWBOVbSGkblFHOxvfWJ = callback;
			if (!this.dOIcMgCeebSiRmmFIqFIrZWhxzit)
			{
				this.dOIcMgCeebSiRmmFIqFIrZWhxzit = true;
			}
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x000149DC File Offset: 0x00012BDC
		public void SetButtonUpdateCallback(Func<int, bool> callback)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			this.qdhaKQxNKlDLlBpkNMjJoLTcpYJV = callback;
			if (!this.dOIcMgCeebSiRmmFIqFIrZWhxzit)
			{
				this.dOIcMgCeebSiRmmFIqFIrZWhxzit = true;
			}
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x000402A0 File Offset: 0x0003E4A0
		public void ClearAxisValue(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (!base.enabled)
			{
				return;
			}
			if (index < 0 || index >= this._axisCount)
			{
				Logger.LogWarning(index.ToString() + " is not a valid Axis index.");
				return;
			}
			float num = ((this._calibrationMap != null) ? this._calibrationMap.GetAxis(index).calibratedZero : 0f);
			this.SXmuuKnphwDgBhAKwmqzFkxqMfpib.axisValues[index] = num;
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00040324 File Offset: 0x0003E524
		public void ClearAxisValue(string elementName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (!base.enabled)
			{
				return;
			}
			int axisIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementName);
			if (axisIndex < 0 || axisIndex >= this._axisCount)
			{
				Logger.LogWarning("\"" + axisIndex.ToString() + "\" is not a valid Axis name.");
				return;
			}
			this.ClearAxisValue(axisIndex);
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00040394 File Offset: 0x0003E594
		public void ClearAxisValueById(int elementId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (!base.enabled)
			{
				return;
			}
			int axisIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementId);
			if (axisIndex < 0 || axisIndex >= this._axisCount)
			{
				Logger.LogWarning(elementId.ToString() + " is not a valid Axis id.");
				return;
			}
			this.ClearAxisValue(axisIndex);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x000403FC File Offset: 0x0003E5FC
		public void ClearButtonValue(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (!base.enabled)
			{
				return;
			}
			if (index < 0 || index >= this._buttonCount)
			{
				Logger.LogWarning(index.ToString() + " is not a valid Button index.");
				return;
			}
			this.SXmuuKnphwDgBhAKwmqzFkxqMfpib.buttonValues[index] = false;
			this.SXmuuKnphwDgBhAKwmqzFkxqMfpib.buttonPressureValues[index] = 0f;
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00040470 File Offset: 0x0003E670
		public void ClearButtonValue(string elementName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (!base.enabled)
			{
				return;
			}
			int buttonIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementName);
			if (buttonIndex < 0 || buttonIndex >= this._buttonCount)
			{
				Logger.LogWarning("\"" + buttonIndex.ToString() + "\" is not a valid Button name.");
				return;
			}
			this.ClearButtonValue(buttonIndex);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x000404E0 File Offset: 0x0003E6E0
		public void ClearButtonValueById(int elementId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (!base.enabled)
			{
				return;
			}
			int buttonIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetButtonIndex(elementId);
			if (buttonIndex < 0 || buttonIndex >= this._buttonCount)
			{
				Logger.LogWarning(elementId.ToString() + " is not a valid Button id.");
				return;
			}
			this.ClearButtonValue(buttonIndex);
		}

		// Token: 0x040002FD RID: 765
		private int zmHVFfYhKmdJSjABvKAdiENNcybR;

		// Token: 0x040002FE RID: 766
		private Func<int, float> ERhJRQdAuWBOVbSGkblFHOxvfWJ;

		// Token: 0x040002FF RID: 767
		private Func<int, bool> qdhaKQxNKlDLlBpkNMjJoLTcpYJV;

		// Token: 0x04000300 RID: 768
		private bool dOIcMgCeebSiRmmFIqFIrZWhxzit;

		// Token: 0x04000301 RID: 769
		private Guid bFslbVoNIhtQoHPpSYyHHyEiPjsy;
	}
}
