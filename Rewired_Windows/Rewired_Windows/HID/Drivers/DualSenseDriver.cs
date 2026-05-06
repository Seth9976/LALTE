using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Rewired.ControllerExtensions;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using UnityEngine;

namespace Rewired.HID.Drivers
{
	// Token: 0x020002B6 RID: 694
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class DualSenseDriver : HIDDeviceDriver, IDisposable, IHIDControllerExtension, IDriver_DualSense, IControllerDriver
	{
		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06001427 RID: 5159 RVA: 0x000399CC File Offset: 0x00037BCC
		private bool isVibrating
		{
			get
			{
				for (int i = 0; i < base.VibrationMotorCount; i++)
				{
					if (this.vibrationMotors[i].bixaqUKvUdJEoeZestXAdanMNdddb > 0)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06001428 RID: 5160 RVA: 0x00039A00 File Offset: 0x00037C00
		public float BatteryLevel
		{
			get
			{
				float num;
				if (this.JxoscOuSZBRZwaBrMCwPpZzAFRJQ)
				{
					num = (float)(this.bAAgAhGEHAKBqCurddUBtQXPbIVIB + 2) * 10f;
				}
				else
				{
					num = (float)(this.bAAgAhGEHAKBqCurddUBtQXPbIVIB - 1) * 10f;
				}
				return MathTools.Clamp(num, 0f, 100f);
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06001429 RID: 5161 RVA: 0x0000CF45 File Offset: 0x0000B145
		public bool BatteryCharging
		{
			get
			{
				return this.amREBvcUsPqEzgEkbMTBXApZpiSHA;
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x0600142A RID: 5162 RVA: 0x0000CF4D File Offset: 0x0000B14D
		// (set) Token: 0x0600142B RID: 5163 RVA: 0x0000CF5C File Offset: 0x0000B15C
		public float LeftMotor
		{
			get
			{
				return this.vibrationMotors[0].dpDctmUGVNXkFOaLSKQoOHLGroeG;
			}
			set
			{
				this.vibrationMotors[0].dpDctmUGVNXkFOaLSKQoOHLGroeG = value;
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x0600142C RID: 5164 RVA: 0x0000CF6C File Offset: 0x0000B16C
		// (set) Token: 0x0600142D RID: 5165 RVA: 0x0000CF7B File Offset: 0x0000B17B
		public float RightMotor
		{
			get
			{
				return this.vibrationMotors[1].dpDctmUGVNXkFOaLSKQoOHLGroeG;
			}
			set
			{
				this.vibrationMotors[1].dpDctmUGVNXkFOaLSKQoOHLGroeG = value;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x0600142E RID: 5166 RVA: 0x0000CF8B File Offset: 0x0000B18B
		// (set) Token: 0x0600142F RID: 5167 RVA: 0x0000CF9A File Offset: 0x0000B19A
		public float LightColorR
		{
			get
			{
				return this.lights[0].mcPGYHhkAaAUvVrGSrcLemqipXscA;
			}
			set
			{
				this.lights[0].mcPGYHhkAaAUvVrGSrcLemqipXscA = value;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06001430 RID: 5168 RVA: 0x0000CFAA File Offset: 0x0000B1AA
		// (set) Token: 0x06001431 RID: 5169 RVA: 0x0000CFB9 File Offset: 0x0000B1B9
		public float LightColorG
		{
			get
			{
				return this.lights[0].xWAJBfKqyedeiAJckLHUdbuAtOeN;
			}
			set
			{
				this.lights[0].xWAJBfKqyedeiAJckLHUdbuAtOeN = value;
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06001432 RID: 5170 RVA: 0x0000CFC9 File Offset: 0x0000B1C9
		// (set) Token: 0x06001433 RID: 5171 RVA: 0x0000CFD8 File Offset: 0x0000B1D8
		public float LightColorB
		{
			get
			{
				return this.lights[0].bnAHplecZaVhxoGYytUzicSQEaqgA;
			}
			set
			{
				this.lights[0].bnAHplecZaVhxoGYytUzicSQEaqgA = value;
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06001434 RID: 5172 RVA: 0x0000CFE8 File Offset: 0x0000B1E8
		// (set) Token: 0x06001435 RID: 5173 RVA: 0x00039A50 File Offset: 0x00037C50
		public float LightFlashOnDuration
		{
			get
			{
				return (float)this.RpIgIeWULCidRDVDuWVoqMyTallHb;
			}
			set
			{
				this.RpIgIeWULCidRDVDuWVoqMyTallHb = (byte)MathTools.Clamp(MathTools.Clamp(value, 0f, 2.5f) * 100f, 0f, 255f);
				this.iJzSMlioeaoyTIcjekNKkRelRYFi();
				if (this.RpIgIeWULCidRDVDuWVoqMyTallHb == 0 && this.mPvsTpeXbkToSFdGcuQvWERRlLfD == 0)
				{
					this.qdxYMdadwsFXbdLxCveBqeSqzOpSA = true;
				}
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06001436 RID: 5174 RVA: 0x0000CFF1 File Offset: 0x0000B1F1
		// (set) Token: 0x06001437 RID: 5175 RVA: 0x00039AA8 File Offset: 0x00037CA8
		public float LightFlashOffDuration
		{
			get
			{
				return (float)this.mPvsTpeXbkToSFdGcuQvWERRlLfD;
			}
			set
			{
				this.mPvsTpeXbkToSFdGcuQvWERRlLfD = (byte)MathTools.Clamp(MathTools.Clamp(value, 0f, 2.5f) * 100f, 0f, 255f);
				this.iJzSMlioeaoyTIcjekNKkRelRYFi();
				if (this.RpIgIeWULCidRDVDuWVoqMyTallHb == 0 && this.mPvsTpeXbkToSFdGcuQvWERRlLfD == 0)
				{
					this.qdxYMdadwsFXbdLxCveBqeSqzOpSA = true;
				}
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06001438 RID: 5176 RVA: 0x0000CFFA File Offset: 0x0000B1FA
		// (set) Token: 0x06001439 RID: 5177 RVA: 0x0000D002 File Offset: 0x0000B202
		public DualSenseMicrophoneLightMode microphoneLightMode
		{
			get
			{
				return this.uIGepYfsyPKoZBahPiUZCbvEuzNRB;
			}
			set
			{
				this.uIGepYfsyPKoZBahPiUZCbvEuzNRB = value;
				this.qdXSzsdfOcOpmffLvuoIwFYQoLkB = true;
				this.lkldZuGCsgXSvNARnnAFBaKesVqc = true;
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x0600143A RID: 5178 RVA: 0x0000D019 File Offset: 0x0000B219
		// (set) Token: 0x0600143B RID: 5179 RVA: 0x0000D026 File Offset: 0x0000B226
		public DualSenseOtherLightBrightness otherLightBrightness
		{
			get
			{
				return DualSenseDriver.SxmDWDwWWhldrIUeiooZMDTKauMCA(this.WlfPapApUGKJfuyJjLFaAsxxQFkr);
			}
			set
			{
				this.WlfPapApUGKJfuyJjLFaAsxxQFkr = DualSenseDriver.LzsyQUtYZkzYqPqiZCDIPAmJGlSt(value);
				this.qdXSzsdfOcOpmffLvuoIwFYQoLkB = true;
				this.uJiJSGVgDpejGiHCmQkjBuGAEfkKb = true;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600143C RID: 5180 RVA: 0x0000D042 File Offset: 0x0000B242
		// (set) Token: 0x0600143D RID: 5181 RVA: 0x0000D04A File Offset: 0x0000B24A
		public DualSensePlayerLightFlags playerLights
		{
			get
			{
				return this.XbgkcXBjefNEufEcBLmrYssfIVPG;
			}
			set
			{
				this.XbgkcXBjefNEufEcBLmrYssfIVPG = value;
				this.qdXSzsdfOcOpmffLvuoIwFYQoLkB = true;
				this.NGSYGOsYEraMRfKlkEJblDNIUdcU = true;
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x0600143E RID: 5182 RVA: 0x0000D061 File Offset: 0x0000B261
		public Vector3 AccelerometerValue
		{
			get
			{
				return this.dXUShajpCpEXuhrAHnaEzcMqMTUrA(this.accelerometers[0].fMhqucJRJNsUdAJvmXXypyMclolM);
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x0600143F RID: 5183 RVA: 0x0000D076 File Offset: 0x0000B276
		public Vector3 AccelerometerValueRaw
		{
			get
			{
				return new Vector3(this.accelerometers[0].fMhqucJRJNsUdAJvmXXypyMclolM[0], this.accelerometers[0].fMhqucJRJNsUdAJvmXXypyMclolM[1], this.accelerometers[0].fMhqucJRJNsUdAJvmXXypyMclolM[2]);
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06001440 RID: 5184 RVA: 0x0000D0AA File Offset: 0x0000B2AA
		public Vector3 GyroscopeValue
		{
			get
			{
				return this.ndQVLDoeMtKTqUvmwopRhDymsOCq(this.gyroscopes[0].ZCdIbtzJnETHcTQNFkISScjOvOYs);
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06001441 RID: 5185 RVA: 0x0000D0BF File Offset: 0x0000B2BF
		public Vector3 GyroscopeValueRaw
		{
			get
			{
				return new Vector3(this.gyroscopes[0].fMhqucJRJNsUdAJvmXXypyMclolM[0], this.gyroscopes[0].fMhqucJRJNsUdAJvmXXypyMclolM[1], this.gyroscopes[0].fMhqucJRJNsUdAJvmXXypyMclolM[2]);
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06001442 RID: 5186 RVA: 0x00039B00 File Offset: 0x00037D00
		public Vector3 LastGyroscopeValue
		{
			get
			{
				Vector3 vector = new Vector3(this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[0], this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[1], this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[2]);
				return this.ndQVLDoeMtKTqUvmwopRhDymsOCq(vector, this.UJEOhnXTHiONyIENJWWzuQQXDcxD);
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06001443 RID: 5187 RVA: 0x0000D0F3 File Offset: 0x0000B2F3
		public Vector3 LastGyroscopeValueRaw
		{
			get
			{
				return new Vector3(this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[0], this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[1], this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[2]);
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06001444 RID: 5188 RVA: 0x0000D127 File Offset: 0x0000B327
		public Quaternion Orientation
		{
			get
			{
				return this.IApCnCUFLmEfeuXsqYZpgiplBhVx;
			}
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x0000D12F File Offset: 0x0000B32F
		public void ResetOrientation()
		{
			this.IApCnCUFLmEfeuXsqYZpgiplBhVx = Quaternion.identity;
			this.PQLoPKnjblWDNeiyuCMeDgBRAPCfA = false;
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06001446 RID: 5190 RVA: 0x00003511 File Offset: 0x00001711
		public int MaxTouches
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x00039B50 File Offset: 0x00037D50
		public int GetTouchCount()
		{
			int num = 0;
			for (int i = 0; i < 2; i++)
			{
				if (this.touchpads[0].YvDDONNkSwUpVINRGYwGOQghIGOb[i].isTouching)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x0000D143 File Offset: 0x0000B343
		public bool IsTouchingAtIndex(int index)
		{
			return index >= 0 && index < 2 && this.touchpads[0].YvDDONNkSwUpVINRGYwGOQghIGOb[index].isTouching;
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x0000D167 File Offset: 0x0000B367
		public bool IsTouchingAtTouchId(int touchId)
		{
			return this.touchpads[0].IUIHgTMjTCuvXqNhHFPvKAcxCcEaA(touchId);
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x0000D177 File Offset: 0x0000B377
		public int GetTouchIdAtIndex(int index)
		{
			if (index < 0 || index >= 2)
			{
				return -1;
			}
			return this.touchpads[0].YvDDONNkSwUpVINRGYwGOQghIGOb[index].touchId;
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x00039B8C File Offset: 0x00037D8C
		public bool GetTouchPositionByIndex(int index, out Vector2 position)
		{
			position = default(Vector2);
			if (index < 0 || index >= 2)
			{
				return false;
			}
			liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData[] yvDDONNkSwUpVINRGYwGOQghIGOb = this.touchpads[0].YvDDONNkSwUpVINRGYwGOQghIGOb;
			if (!yvDDONNkSwUpVINRGYwGOQghIGOb[index].isTouching)
			{
				return false;
			}
			position.x = yvDDONNkSwUpVINRGYwGOQghIGOb[index].positionX;
			position.y = yvDDONNkSwUpVINRGYwGOQghIGOb[index].positionY;
			return true;
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x00039BF0 File Offset: 0x00037DF0
		public bool GetTouchPositionByTouchId(int touchId, out Vector2 position)
		{
			position = default(Vector2);
			if (!this.touchpads[0].IUIHgTMjTCuvXqNhHFPvKAcxCcEaA(touchId))
			{
				return false;
			}
			liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData[] yvDDONNkSwUpVINRGYwGOQghIGOb = this.touchpads[0].YvDDONNkSwUpVINRGYwGOQghIGOb;
			for (int i = 0; i < yvDDONNkSwUpVINRGYwGOQghIGOb.Length; i++)
			{
				if (yvDDONNkSwUpVINRGYwGOQghIGOb[i].isTouching)
				{
					position.x = yvDDONNkSwUpVINRGYwGOQghIGOb[i].positionX;
					position.y = yvDDONNkSwUpVINRGYwGOQghIGOb[i].positionY;
				}
			}
			return true;
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x00039C68 File Offset: 0x00037E68
		public bool GetTouchPositionAbsoluteByIndex(int index, out int positionX, out int positionY)
		{
			positionX = 0;
			positionY = 0;
			if (index < 0 || index >= 2)
			{
				return false;
			}
			liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData[] yvDDONNkSwUpVINRGYwGOQghIGOb = this.touchpads[0].YvDDONNkSwUpVINRGYwGOQghIGOb;
			if (!yvDDONNkSwUpVINRGYwGOQghIGOb[index].isTouching)
			{
				return false;
			}
			positionX = yvDDONNkSwUpVINRGYwGOQghIGOb[index].positionAbsX;
			positionY = yvDDONNkSwUpVINRGYwGOQghIGOb[index].positionAbsY;
			return true;
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x00039CC0 File Offset: 0x00037EC0
		public bool GetTouchPositionAbsoluteByTouchId(int touchId, out int positionX, out int positionY)
		{
			positionX = 0;
			positionY = 0;
			if (!this.touchpads[0].IUIHgTMjTCuvXqNhHFPvKAcxCcEaA(touchId))
			{
				return false;
			}
			liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData[] yvDDONNkSwUpVINRGYwGOQghIGOb = this.touchpads[0].YvDDONNkSwUpVINRGYwGOQghIGOb;
			for (int i = 0; i < yvDDONNkSwUpVINRGYwGOQghIGOb.Length; i++)
			{
				if (yvDDONNkSwUpVINRGYwGOQghIGOb[i].isTouching)
				{
					positionX = yvDDONNkSwUpVINRGYwGOQghIGOb[i].positionAbsX;
					positionY = yvDDONNkSwUpVINRGYwGOQghIGOb[i].positionAbsY;
				}
			}
			return true;
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x0000D19B File Offset: 0x0000B39B
		public void StopLightFlash()
		{
			this.RpIgIeWULCidRDVDuWVoqMyTallHb = 0;
			this.mPvsTpeXbkToSFdGcuQvWERRlLfD = 0;
			this.qdXSzsdfOcOpmffLvuoIwFYQoLkB = true;
			this.qdxYMdadwsFXbdLxCveBqeSqzOpSA = true;
			this.neZoaEKgKtEJUxZIKEsBHIoDMHEn = true;
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x00039D2C File Offset: 0x00037F2C
		public void StopVibration()
		{
			int vibrationMotorCount = base.VibrationMotorCount;
			for (int i = 0; i < vibrationMotorCount; i++)
			{
				this.vibrationMotors[i].bixaqUKvUdJEoeZestXAdanMNdddb = 0;
			}
		}

		// Token: 0x06001451 RID: 5201 RVA: 0x0000D1C0 File Offset: 0x0000B3C0
		public bool SetTriggerEffect(DualSenseTriggerType trigger, IDualSenseTriggerEffect effect)
		{
			if (trigger == DualSenseTriggerType.Left)
			{
				this.OsxAFUdADtFetueiuMEIfzqtfJpI[0] = effect;
				this.qdXSzsdfOcOpmffLvuoIwFYQoLkB = true;
				this.mZVDthRddnTMAgNjreKAYgBRpPuT = true;
				return true;
			}
			if (trigger != DualSenseTriggerType.Right)
			{
				return false;
			}
			this.OsxAFUdADtFetueiuMEIfzqtfJpI[1] = effect;
			this.qdXSzsdfOcOpmffLvuoIwFYQoLkB = true;
			this.BJsysIbELYhpIjYBwIpEooGONhYP = true;
			return true;
		}

		// Token: 0x06001452 RID: 5202 RVA: 0x00039D5C File Offset: 0x00037F5C
		public DualSenseTriggerEffectStates GetTriggerEffectStates()
		{
			return new DualSenseTriggerEffectStates
			{
				leftTrigger = this.yjjfaYdTMwrkWbjzyKCuiOpFlWzV[0],
				rightTrigger = this.yjjfaYdTMwrkWbjzyKCuiOpFlWzV[1]
			};
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06001453 RID: 5203 RVA: 0x0000D1FE File Offset: 0x0000B3FE
		ushort IHIDControllerExtension.vendorId
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.vendorId;
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06001454 RID: 5204 RVA: 0x0000D20B File Offset: 0x0000B40B
		ushort IHIDControllerExtension.productId
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.productId;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06001455 RID: 5205 RVA: 0x0000D218 File Offset: 0x0000B418
		string IHIDControllerExtension.productName
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.productName;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06001456 RID: 5206 RVA: 0x0000D225 File Offset: 0x0000B425
		string IHIDControllerExtension.manufacturer
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.manufacturer;
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06001457 RID: 5207 RVA: 0x0000D232 File Offset: 0x0000B432
		ushort IHIDControllerExtension.usagePage
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.usagePage;
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06001458 RID: 5208 RVA: 0x0000D23F File Offset: 0x0000B43F
		ushort IHIDControllerExtension.usage
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.usage;
			}
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x00039D90 File Offset: 0x00037F90
		public DualSenseDriver(HIDDeviceDriver.InitArgs A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("initArgs");
			}
			this.iuzhZXVciVCdTYFgjQLFpFFhNilq = A_1.hidDevice;
			this.XUhdQQyVbUkxgURHXODvbNskDGgK = this.iuzhZXVciVCdTYFgjQLFpFFhNilq.properties;
			this.CcHNCeQsYBRtPsjdylVqFiNQgfnd = A_1.hatZeroValue;
			this.EwpcKfIIEMEotAcIgrNMABwLewlZ = A_1.hatSpan;
			this.JxoscOuSZBRZwaBrMCwPpZzAFRJQ = A_1.connectionType == iregGygLtpZBitDqAAhPTKPmXKsu.Bluetooth;
			if (this.JxoscOuSZBRZwaBrMCwPpZzAFRJQ)
			{
				this.zdjOaacfnjEdRjrfrbTNAgFatfceb = 78;
			}
			else
			{
				this.zdjOaacfnjEdRjrfrbTNAgFatfceb = 48;
			}
			this.zUAjwYyBztAZZkoXXqqoxqMuaUUp = new NativeBuffer(64);
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb = new NativeBuffer(this.zdjOaacfnjEdRjrfrbTNAgFatfceb);
			this.nyanlHpXCMYyVICbSYEGOwBJyjOA = new YiAVkYfVaWwdVWmgPHVsvhMHnzrB(this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Pointer, this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Length, this.zdjOaacfnjEdRjrfrbTNAgFatfceb);
			this.lights = new JQchiSsEhdSQoTlTTOdbSMSObyhL[]
			{
				new JQchiSsEhdSQoTlTTOdbSMSObyhL(11, 24, 28)
			};
			this.lights[0].UtKpjVHxCjmuqBcXEsXDJGhRYrer += new Action(this.aINHWosBZKpKvpoKYgaKVKIFOXW);
			this.vibrationMotors = new OnisXuOTGALBUYOBwJPGlZiUYLki[]
			{
				new OnisXuOTGALBUYOBwJPGlZiUYLki(0, 255),
				new OnisXuOTGALBUYOBwJPGlZiUYLki(0, 255)
			};
			this.vibrationMotors[0].UtKpjVHxCjmuqBcXEsXDJGhRYrer += new Action(this.AeiCOMCujCEJfaDEBKRpTzfjNEJaA);
			this.vibrationMotors[1].UtKpjVHxCjmuqBcXEsXDJGhRYrer += new Action(this.AeiCOMCujCEJfaDEBKRpTzfjNEJaA);
			this.cIciJhJTuFDBgdhOdFcaAopePsYR = true;
			this.vdcNMFbTomdhISIByJBwJaFYInPEA = true;
			this.mZVDthRddnTMAgNjreKAYgBRpPuT = true;
			this.BJsysIbELYhpIjYBwIpEooGONhYP = true;
			this.lkldZuGCsgXSvNARnnAFBaKesVqc = true;
			this.NGSYGOsYEraMRfKlkEJblDNIUdcU = true;
			this.uJiJSGVgDpejGiHCmQkjBuGAEfkKb = true;
			this.neZoaEKgKtEJUxZIKEsBHIoDMHEn = true;
			this.uuGwMrXlDFtsgUppEeStDUaPCfveb = true;
			this.lnHWCavJGtxbKkHGXSBNuDUPqyTf = true;
			this.zoQeIsGmckOJMPETsOXWEhRmAInj = 2;
			if (this.JxoscOuSZBRZwaBrMCwPpZzAFRJQ)
			{
				byte[] hidFeatureData = this.iuzhZXVciVCdTYFgjQLFpFFhNilq.GetHidFeatureData(5, 41, 1000, 3);
				this.OLrYabICqzUHhNHiMImPlyaKbTOC = hidFeatureData != null && hidFeatureData.Length != 0;
				if (this.OLrYabICqzUHhNHiMImPlyaKbTOC)
				{
					this.lewaXWakCLTlwBkIuTUVOadewGjQA(bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Synchronous);
				}
			}
			else
			{
				this.OLrYabICqzUHhNHiMImPlyaKbTOC = true;
				this.OLrYabICqzUHhNHiMImPlyaKbTOC = this.lewaXWakCLTlwBkIuTUVOadewGjQA(bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Synchronous);
			}
			if (!this.OLrYabICqzUHhNHiMImPlyaKbTOC)
			{
				throw new Exception("Special features not supported so just treat this as a standard HID device.");
			}
			this.ViznfBNpFSednhPHlqeleuZFCfYMc = 1;
			this.NaKHKMaMMDgOmznapIgtzKDRuRxB = 0;
			if (this.JxoscOuSZBRZwaBrMCwPpZzAFRJQ && this.OLrYabICqzUHhNHiMImPlyaKbTOC)
			{
				this.ViznfBNpFSednhPHlqeleuZFCfYMc = 49;
				this.NaKHKMaMMDgOmznapIgtzKDRuRxB = 1;
			}
			this.BHHJTAhkZEHUGogFgmNcEiLzgJteA = 8 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB;
			this.SeporfvdATyofYbbVGToQSpLbHSgA = 9 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB;
			this.sJwPEawrYRgvqPwXBfGXRJFupewk = 10 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB;
			this.buttons = new nLOPZBhaSIJrpeFrhJLpgMohlJfT[15];
			for (int i = 0; i < 15; i++)
			{
				this.buttons[i] = new nLOPZBhaSIJrpeFrhJLpgMohlJfT(this.ViznfBNpFSednhPHlqeleuZFCfYMc, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 9,
					usage = (ushort)i
				});
			}
			this.axes = new GSGocHntCvWIJrRQErqtaZTnJWMU[]
			{
				new GSGocHntCvWIJrRQErqtaZTnJWMU(this.ViznfBNpFSednhPHlqeleuZFCfYMc, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					usage = 48,
					dataIndex = 1 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB,
					bitSize = 8,
					logicalMin = 0,
					logicalMax = 255,
					physicalMin = 0,
					physicalMax = 0,
					units = 0U,
					unitsExp = 0U
				}, false, 127),
				new GSGocHntCvWIJrRQErqtaZTnJWMU(this.ViznfBNpFSednhPHlqeleuZFCfYMc, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					usage = 49,
					dataIndex = 2 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB,
					bitSize = 8,
					logicalMin = 0,
					logicalMax = 255,
					physicalMin = 0,
					physicalMax = 0,
					units = 0U,
					unitsExp = 0U
				}, false, 127),
				new GSGocHntCvWIJrRQErqtaZTnJWMU(this.ViznfBNpFSednhPHlqeleuZFCfYMc, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					usage = 50,
					dataIndex = 3 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB,
					bitSize = 8,
					logicalMin = 0,
					logicalMax = 255,
					physicalMin = 0,
					physicalMax = 0,
					units = 0U,
					unitsExp = 0U
				}, false, 127),
				new GSGocHntCvWIJrRQErqtaZTnJWMU(this.ViznfBNpFSednhPHlqeleuZFCfYMc, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					usage = 53,
					dataIndex = 4 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB,
					bitSize = 8,
					logicalMin = 0,
					logicalMax = 255,
					physicalMin = 0,
					physicalMax = 0,
					units = 0U,
					unitsExp = 0U
				}, false, 127),
				new GSGocHntCvWIJrRQErqtaZTnJWMU(this.ViznfBNpFSednhPHlqeleuZFCfYMc, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					usage = 51,
					dataIndex = 5 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB,
					bitSize = 8,
					logicalMin = 0,
					logicalMax = 255,
					physicalMin = 0,
					physicalMax = 315,
					units = 0U,
					unitsExp = 0U
				}, false, 0),
				new GSGocHntCvWIJrRQErqtaZTnJWMU(this.ViznfBNpFSednhPHlqeleuZFCfYMc, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					usage = 52,
					dataIndex = 6 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB,
					bitSize = 8,
					logicalMin = 0,
					logicalMax = 255,
					physicalMin = 0,
					physicalMax = 315,
					units = 0U,
					unitsExp = 0U
				}, false, 0)
			};
			this.hats = new uYXDnmNSNLBSiGNDzXYWOdrfiRUlA[]
			{
				new uYXDnmNSNLBSiGNDzXYWOdrfiRUlA(this.ViznfBNpFSednhPHlqeleuZFCfYMc, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					usage = 57,
					dataIndex = 8 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB,
					bitSize = 4,
					logicalMin = 0,
					logicalMax = 7,
					physicalMin = 0,
					physicalMax = 315,
					units = 20U,
					unitsExp = 0U
				}, new Func<int, int>(this.XiBvLbfVXLjaXunQuipLfTwpDKMq))
			};
			this.accelerometers = new XcjBQwIlyPTuQIOPZtvlAYXewrobA[]
			{
				new XcjBQwIlyPTuQIOPZtvlAYXewrobA(this.ViznfBNpFSednhPHlqeleuZFCfYMc, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					dataIndex = 22 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB,
					bitSize = 48
				}, 3, new Action<byte[], float[]>(this.DWpHfWGocTwXzKaRaLxqQLWkGrME))
			};
			this.gyroscopes = new PrqLKSduhKYilvtruHzpeKfPsVCE[]
			{
				new PrqLKSduhKYilvtruHzpeKfPsVCE(A_1.updateLoopSetting, this.ViznfBNpFSednhPHlqeleuZFCfYMc, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					dataIndex = 16 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB,
					bitSize = 48
				}, 3, 60, new Action<byte[], float[]>(this.EYmHZghBHlFaZGeQUAfjPTPMFrnd), new Func<float>(this.BtAshdQBwMbALKbjFqKGfKSrHmI))
			};
			this.touchpads = new liTsYutoFOvrpNKmHVndAdhSDnQZ[]
			{
				new liTsYutoFOvrpNKmHVndAdhSDnQZ(this.ViznfBNpFSednhPHlqeleuZFCfYMc, new liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchpadInfo(2, 0, 1912, 0, 941, false, true), new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					dataIndex = 33 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB,
					bitSize = 48
				}, 60, new Action<NativeBuffer, liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData[]>(this.KjlMHffdhjgslUhEhITmNnCREBvM))
			};
			this.CeKmgzDfouyNGYwbwffOyQDrRqvc = ReInput.realTime;
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x0000D24C File Offset: 0x0000B44C
		public override void Update(UpdateLoopType updateLoop)
		{
			this.kdZWxlvOrMcEKfwgVcgypsacgDfL();
			this.xxYQFOgakZmCMiKoDlRJprICWdtF(bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Asynchronous);
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x0003A4B0 File Offset: 0x000386B0
		public override bool ParseInputReport(IntPtr inputReportPtr, int inputReportLength, double timestamp)
		{
			if (inputReportPtr == IntPtr.Zero)
			{
				return false;
			}
			if (inputReportLength < this.zUAjwYyBztAZZkoXXqqoxqMuaUUp.Length)
			{
				return false;
			}
			this.hHiasbluqrfQVGAzfAVrxhxbvAix = (float)(timestamp - this.CeKmgzDfouyNGYwbwffOyQDrRqvc);
			this.CeKmgzDfouyNGYwbwffOyQDrRqvc = timestamp;
			this.zUAjwYyBztAZZkoXXqqoxqMuaUUp.Write(inputReportPtr, inputReportLength, this.zUAjwYyBztAZZkoXXqqoxqMuaUUp.Length, 0, 0);
			this.vyOursnYqmPcAQehIYJcKkuGqlGH(this.zUAjwYyBztAZZkoXXqqoxqMuaUUp);
			this.kPgCAIisZCleKjytYcMeUvQgXrdL(this.zUAjwYyBztAZZkoXXqqoxqMuaUUp, timestamp);
			naSilbgWWWNxaYcuzKEMBztgnQAf[] array = this.axes;
			this.OFmCPdfzcEKkOwSVPjpxAGJFxZYpB(array, this.zUAjwYyBztAZZkoXXqqoxqMuaUUp, timestamp);
			array = this.hats;
			this.OFmCPdfzcEKkOwSVPjpxAGJFxZYpB(array, this.zUAjwYyBztAZZkoXXqqoxqMuaUUp, timestamp);
			array = this.accelerometers;
			this.OFmCPdfzcEKkOwSVPjpxAGJFxZYpB(array, this.zUAjwYyBztAZZkoXXqqoxqMuaUUp, timestamp);
			array = this.gyroscopes;
			this.OFmCPdfzcEKkOwSVPjpxAGJFxZYpB(array, this.zUAjwYyBztAZZkoXXqqoxqMuaUUp, timestamp);
			array = this.touchpads;
			this.OFmCPdfzcEKkOwSVPjpxAGJFxZYpB(array, this.zUAjwYyBztAZZkoXXqqoxqMuaUUp, timestamp);
			this.amREBvcUsPqEzgEkbMTBXApZpiSHA = (this.zUAjwYyBztAZZkoXXqqoxqMuaUUp[54 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB] & 8) > 0;
			this.nsyZAvfJwczSZbShEUHbmzXCqFui = (this.zUAjwYyBztAZZkoXXqqoxqMuaUUp[55 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB] & 32) > 0;
			this.bAAgAhGEHAKBqCurddUBtQXPbIVIB = this.zUAjwYyBztAZZkoXXqqoxqMuaUUp[55 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB] & 15;
			this.gjAuYuGcluiqXEmBnGRgoZUQfOiY = (this.zUAjwYyBztAZZkoXXqqoxqMuaUUp[54 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB] & 1) > 0;
			this.yjjfaYdTMwrkWbjzyKCuiOpFlWzV[0] = DualSenseDriver.iejpKDMuzYrMSSkKjoaulouRdoScA(DualSenseTriggerType.Left, this.zUAjwYyBztAZZkoXXqqoxqMuaUUp[43 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB], this.zUAjwYyBztAZZkoXXqqoxqMuaUUp[48 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB]);
			this.yjjfaYdTMwrkWbjzyKCuiOpFlWzV[1] = DualSenseDriver.iejpKDMuzYrMSSkKjoaulouRdoScA(DualSenseTriggerType.Right, this.zUAjwYyBztAZZkoXXqqoxqMuaUUp[42 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB], this.zUAjwYyBztAZZkoXXqqoxqMuaUUp[48 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB]);
			this.lrFJxpPhfRfIFAsTjTJfPfidNDpj();
			return true;
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x0000D25B File Offset: 0x0000B45B
		public override Controller.Extension CreateControllerExtension()
		{
			return new DualSenseExtension(this);
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x0000D263 File Offset: 0x0000B463
		private void xxYQFOgakZmCMiKoDlRJprICWdtF(bqbqgMtLvTiZIvoyOANqWGQrBfqHA A_1)
		{
			if (!this.qdXSzsdfOcOpmffLvuoIwFYQoLkB)
			{
				return;
			}
			this.lewaXWakCLTlwBkIuTUVOadewGjQA(A_1);
			this.qdXSzsdfOcOpmffLvuoIwFYQoLkB = false;
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x0003A680 File Offset: 0x00038880
		private bool lewaXWakCLTlwBkIuTUVOadewGjQA(bqbqgMtLvTiZIvoyOANqWGQrBfqHA A_1)
		{
			this.cpoYPrvylHWXEyiBkiJyuIeuuzjE();
			bool flag = this.XRUpiIwOYIDNLHGUvKnYinLCIbfBA(A_1);
			if (this.qdxYMdadwsFXbdLxCveBqeSqzOpSA)
			{
				flag = this.XRUpiIwOYIDNLHGUvKnYinLCIbfBA(A_1);
				this.qdxYMdadwsFXbdLxCveBqeSqzOpSA = false;
			}
			return flag;
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x0003A6B4 File Offset: 0x000388B4
		private void cpoYPrvylHWXEyiBkiJyuIeuuzjE()
		{
			if (this.JxoscOuSZBRZwaBrMCwPpZzAFRJQ && this.OLrYabICqzUHhNHiMImPlyaKbTOC)
			{
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[0] = 49;
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[1] = 2;
				this.cpoYPrvylHWXEyiBkiJyuIeuuzjE(this.eZzbmajcLAtAnwXkPOduLbglPAHFb, 2);
				uint num = DualSenseDriver.wUcZcsqzgKoWNfbLrjrMsUAIAUegA(this.eZzbmajcLAtAnwXkPOduLbglPAHFb, 74);
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[74] = (byte)(num & 255U);
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[75] = (byte)((num & 65280U) >> 8);
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[76] = (byte)((num & 16711680U) >> 16);
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[77] = (byte)((num & 4278190080U) >> 24);
				return;
			}
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[0] = 2;
			this.cpoYPrvylHWXEyiBkiJyuIeuuzjE(this.eZzbmajcLAtAnwXkPOduLbglPAHFb, 1);
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x0003A784 File Offset: 0x00038984
		private void cpoYPrvylHWXEyiBkiJyuIeuuzjE(NativeBuffer A_1, int A_2)
		{
			DualSenseDriver.qSkITJfqyLzAhJczIbwgGzLFhmVQ qSkITJfqyLzAhJczIbwgGzLFhmVQ = DualSenseDriver.qSkITJfqyLzAhJczIbwgGzLFhmVQ.None;
			DualSenseDriver.RVOUWfZFTnPCxtznQhWqNomvEqKw rvouwfZFTnPCxtznQhWqNomvEqKw = DualSenseDriver.RVOUWfZFTnPCxtznQhWqNomvEqKw.None;
			qSkITJfqyLzAhJczIbwgGzLFhmVQ |= DualSenseDriver.qSkITJfqyLzAhJczIbwgGzLFhmVQ.HapticsSelect;
			if (!this.cIciJhJTuFDBgdhOdFcaAopePsYR)
			{
				qSkITJfqyLzAhJczIbwgGzLFhmVQ |= DualSenseDriver.qSkITJfqyLzAhJczIbwgGzLFhmVQ.CompatibleVibrationMode1;
			}
			this.vdcNMFbTomdhISIByJBwJaFYInPEA = false;
			qSkITJfqyLzAhJczIbwgGzLFhmVQ |= DualSenseDriver.qSkITJfqyLzAhJczIbwgGzLFhmVQ.LeftTriggerEffect;
			this.mZVDthRddnTMAgNjreKAYgBRpPuT = false;
			qSkITJfqyLzAhJczIbwgGzLFhmVQ |= DualSenseDriver.qSkITJfqyLzAhJczIbwgGzLFhmVQ.RightTriggerEffect;
			this.BJsysIbELYhpIjYBwIpEooGONhYP = false;
			rvouwfZFTnPCxtznQhWqNomvEqKw |= DualSenseDriver.RVOUWfZFTnPCxtznQhWqNomvEqKw.MicrophoneLEDControl;
			this.lkldZuGCsgXSvNARnnAFBaKesVqc = false;
			rvouwfZFTnPCxtznQhWqNomvEqKw |= DualSenseDriver.RVOUWfZFTnPCxtznQhWqNomvEqKw.PlayerIndicatorLEDControl;
			this.NGSYGOsYEraMRfKlkEJblDNIUdcU = false;
			rvouwfZFTnPCxtznQhWqNomvEqKw |= DualSenseDriver.RVOUWfZFTnPCxtznQhWqNomvEqKw.LightbarControl;
			this.neZoaEKgKtEJUxZIKEsBHIoDMHEn = false;
			rvouwfZFTnPCxtznQhWqNomvEqKw |= DualSenseDriver.RVOUWfZFTnPCxtznQhWqNomvEqKw.ChangeOverallMotorEffectPower;
			this.lnHWCavJGtxbKkHGXSBNuDUPqyTf = false;
			A_1[A_2] = (byte)qSkITJfqyLzAhJczIbwgGzLFhmVQ;
			A_1[1 + A_2] = (byte)rvouwfZFTnPCxtznQhWqNomvEqKw;
			A_1[2 + A_2] = (byte)this.vibrationMotors[1].bixaqUKvUdJEoeZestXAdanMNdddb;
			A_1[3 + A_2] = (byte)this.vibrationMotors[0].bixaqUKvUdJEoeZestXAdanMNdddb;
			A_1[8 + A_2] = (byte)this.uIGepYfsyPKoZBahPiUZCbvEuzNRB;
			DualSenseDriver.mbKDOTUdwvHzaGHzGshCnkXEmkmw mbKDOTUdwvHzaGHzGshCnkXEmkmw = DualSenseDriver.mbKDOTUdwvHzaGHzGshCnkXEmkmw.None;
			mbKDOTUdwvHzaGHzGshCnkXEmkmw |= DualSenseDriver.mbKDOTUdwvHzaGHzGshCnkXEmkmw.OtherLightBrightnessControl;
			this.uJiJSGVgDpejGiHCmQkjBuGAEfkKb = false;
			if (this.cIciJhJTuFDBgdhOdFcaAopePsYR)
			{
				mbKDOTUdwvHzaGHzGshCnkXEmkmw |= DualSenseDriver.mbKDOTUdwvHzaGHzGshCnkXEmkmw.CompatibleVibrationMode2;
			}
			mbKDOTUdwvHzaGHzGshCnkXEmkmw |= DualSenseDriver.mbKDOTUdwvHzaGHzGshCnkXEmkmw.LightbarSetupControl;
			this.uuGwMrXlDFtsgUppEeStDUaPCfveb = false;
			A_1[38 + A_2] = (byte)mbKDOTUdwvHzaGHzGshCnkXEmkmw;
			A_1[41 + A_2] = this.zoQeIsGmckOJMPETsOXWEhRmAInj;
			A_1[42 + A_2] = (byte)this.WlfPapApUGKJfuyJjLFaAsxxQFkr;
			A_1[43 + A_2] = (byte)this.XbgkcXBjefNEufEcBLmrYssfIVPG;
			if (this.vNFzZlueqaolFWRqHEzYCyBGIckD)
			{
				A_1[43 + A_2] = (byte)((int)A_1[43 + A_2] & -33);
			}
			else
			{
				int num = 43 + A_2;
				A_1[num] |= 32;
			}
			A_1[44 + A_2] = this.lights[0].BcLjsMbYLXnuansWshXGctIyfBfY;
			A_1[45 + A_2] = this.lights[0].GXjREgTziWmbCSYSdEvjCDOMIswI;
			A_1[46 + A_2] = this.lights[0].WncrDYmxIonNmoPoERNIjezrJEdT;
			this.kYRkwgxLiifrxuzLqbTHHwPHtevC(ref this.OsxAFUdADtFetueiuMEIfzqtfJpI[1], A_1, 10 + A_2);
			this.kYRkwgxLiifrxuzLqbTHHwPHtevC(ref this.OsxAFUdADtFetueiuMEIfzqtfJpI[0], A_1, 21 + A_2);
			A_1[36 + A_2] = 0;
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x0003A95C File Offset: 0x00038B5C
		private void kYRkwgxLiifrxuzLqbTHHwPHtevC(ref IDualSenseTriggerEffect A_1, NativeBuffer A_2, int A_3)
		{
			if (A_1 == null)
			{
				A_2[A_3] = 0;
				return;
			}
			switch (A_1.triggerEffectType)
			{
			case DualSenseTriggerEffectType.Off:
				DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.uCAFjbdumKMLngNFeKgSzJhzLYpy(this.ISIumVFRxibCGgoADDFGdOQCVImbA, 0);
				break;
			case DualSenseTriggerEffectType.Feedback:
			{
				DualSenseTriggerEffectFeedback dualSenseTriggerEffectFeedback = (DualSenseTriggerEffectFeedback)A_1;
				DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.GdgAiODShLNQuErGDMhITRHTBUqeA(this.ISIumVFRxibCGgoADDFGdOQCVImbA, 0, dualSenseTriggerEffectFeedback.position, dualSenseTriggerEffectFeedback.strength);
				break;
			}
			case DualSenseTriggerEffectType.Weapon:
			{
				DualSenseTriggerEffectWeapon dualSenseTriggerEffectWeapon = (DualSenseTriggerEffectWeapon)A_1;
				DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.ZYgftxehHUwdGCaudBbBeHmiRNWKc(this.ISIumVFRxibCGgoADDFGdOQCVImbA, 0, dualSenseTriggerEffectWeapon.startPosition, dualSenseTriggerEffectWeapon.endPosition, dualSenseTriggerEffectWeapon.strength);
				break;
			}
			case DualSenseTriggerEffectType.Vibration:
			{
				DualSenseTriggerEffectVibration dualSenseTriggerEffectVibration = (DualSenseTriggerEffectVibration)A_1;
				DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.QkzYxcURQkmLrMnsreqiRwafOlQd(this.ISIumVFRxibCGgoADDFGdOQCVImbA, 0, dualSenseTriggerEffectVibration.position, dualSenseTriggerEffectVibration.amplitude, dualSenseTriggerEffectVibration.frequency);
				break;
			}
			case DualSenseTriggerEffectType.MultiplePositionFeedback:
				((DualSenseTriggerEffectMultiplePositionFeedback)A_1).strength.CopyTo(this.FmFIKvCvpLKbbuGFDdozswOIjxfs);
				DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.FMivARqVmgnqLcvQQhqeGlXmQoQf(this.ISIumVFRxibCGgoADDFGdOQCVImbA, 0, this.FmFIKvCvpLKbbuGFDdozswOIjxfs);
				break;
			case DualSenseTriggerEffectType.SlopeFeedback:
			{
				DualSenseTriggerEffectSlopeFeedback dualSenseTriggerEffectSlopeFeedback = (DualSenseTriggerEffectSlopeFeedback)A_1;
				DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.nAHuydXLdHjjmEnLOXNrtXKJuoJW(this.ISIumVFRxibCGgoADDFGdOQCVImbA, 0, dualSenseTriggerEffectSlopeFeedback.startPosition, dualSenseTriggerEffectSlopeFeedback.endPosition, dualSenseTriggerEffectSlopeFeedback.startStrength, dualSenseTriggerEffectSlopeFeedback.endStrength);
				break;
			}
			case DualSenseTriggerEffectType.MultiplePositionVibration:
			{
				DualSenseTriggerEffectMultiplePositionVibration dualSenseTriggerEffectMultiplePositionVibration = (DualSenseTriggerEffectMultiplePositionVibration)A_1;
				dualSenseTriggerEffectMultiplePositionVibration.amplitude.CopyTo(this.FmFIKvCvpLKbbuGFDdozswOIjxfs);
				DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.FmBWnBjktTLKyLfvipjgLDUVFhXo(this.ISIumVFRxibCGgoADDFGdOQCVImbA, 0, dualSenseTriggerEffectMultiplePositionVibration.frequency, this.FmFIKvCvpLKbbuGFDdozswOIjxfs);
				break;
			}
			default:
				Logger.LogWarning("Unknown trigger effect type: 0x" + ((byte)A_1.triggerEffectType).ToString("x2"));
				return;
			}
			A_2.Write(this.ISIumVFRxibCGgoADDFGdOQCVImbA, this.ISIumVFRxibCGgoADDFGdOQCVImbA.Length, A_3, 0);
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x0003AB20 File Offset: 0x00038D20
		private bool XRUpiIwOYIDNLHGUvKnYinLCIbfBA(bqbqgMtLvTiZIvoyOANqWGQrBfqHA A_1)
		{
			this.BcxGeJbxSNXhAkALZcjbJtqKFDMgB = ReInput.realTime + 4.0;
			if (A_1 == bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Synchronous)
			{
				return this.iuzhZXVciVCdTYFgjQLFpFFhNilq.WriteSync(this.nyanlHpXCMYyVICbSYEGOwBJyjOA, 0);
			}
			if (A_1 == bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Asynchronous)
			{
				this.iuzhZXVciVCdTYFgjQLFpFFhNilq.WriteAsync(this.nyanlHpXCMYyVICbSYEGOwBJyjOA, 1000);
				return true;
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x0003AB7C File Offset: 0x00038D7C
		private void kPgCAIisZCleKjytYcMeUvQgXrdL(NativeBuffer A_1, double A_2)
		{
			byte b = A_1[this.BHHJTAhkZEHUGogFgmNcEiLzgJteA];
			this.buttons[0].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 16) > 0, A_2);
			this.buttons[1].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 32) > 0, A_2);
			this.buttons[2].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 64) > 0, A_2);
			this.buttons[3].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 128) > 0, A_2);
			b = A_1[this.SeporfvdATyofYbbVGToQSpLbHSgA];
			this.buttons[4].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 1) > 0, A_2);
			this.buttons[5].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 2) > 0, A_2);
			this.buttons[6].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 4) > 0, A_2);
			this.buttons[7].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 8) > 0, A_2);
			this.buttons[8].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 16) > 0, A_2);
			this.buttons[9].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 32) > 0, A_2);
			this.buttons[10].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 64) > 0, A_2);
			this.buttons[11].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 128) > 0, A_2);
			b = A_1[this.sJwPEawrYRgvqPwXBfGXRJFupewk];
			this.buttons[12].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 1) > 0, A_2);
			this.buttons[13].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 2) > 0, A_2);
			if (this.OLrYabICqzUHhNHiMImPlyaKbTOC)
			{
				this.buttons[14].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 4) > 0, A_2);
			}
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x0003ACF8 File Offset: 0x00038EF8
		private void OFmCPdfzcEKkOwSVPjpxAGJFxZYpB(naSilbgWWWNxaYcuzKEMBztgnQAf[] A_1, NativeBuffer A_2, double A_3)
		{
			for (int i = 0; i < A_1.Length; i++)
			{
				A_1[i].CwNzGKiwukgOrPrCcBDTwrHkfBDu(A_2, A_3);
			}
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x0000D27D File Offset: 0x0000B47D
		private void kdZWxlvOrMcEKfwgVcgypsacgDfL()
		{
			if (this.isVibrating && ReInput.realTime >= this.BcxGeJbxSNXhAkALZcjbJtqKFDMgB)
			{
				this.qdXSzsdfOcOpmffLvuoIwFYQoLkB = true;
				this.vdcNMFbTomdhISIByJBwJaFYInPEA = true;
			}
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x0003AD20 File Offset: 0x00038F20
		private void vyOursnYqmPcAQehIYJcKkuGqlGH(NativeBuffer A_1)
		{
			if (!this.OLrYabICqzUHhNHiMImPlyaKbTOC)
			{
				return;
			}
			uint num = this.zUAjwYyBztAZZkoXXqqoxqMuaUUp.ReadUInt(28 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB);
			float num3;
			if (num != this.tNviAnpMxnAUtcuFqDWBivgtOUcI)
			{
				uint num2;
				if (num < this.tNviAnpMxnAUtcuFqDWBivgtOUcI)
				{
					num2 = (uint)((ulong)num + (ulong)(-1) - (ulong)this.tNviAnpMxnAUtcuFqDWBivgtOUcI);
				}
				else
				{
					num2 = num - this.tNviAnpMxnAUtcuFqDWBivgtOUcI;
				}
				num3 = num2 / 3000000f;
			}
			else
			{
				num3 = 0f;
			}
			this.tNviAnpMxnAUtcuFqDWBivgtOUcI = num;
			this.UJEOhnXTHiONyIENJWWzuQQXDcxD = num3;
		}

		// Token: 0x06001467 RID: 5223 RVA: 0x0003AD9C File Offset: 0x00038F9C
		private void lrFJxpPhfRfIFAsTjTJfPfidNDpj()
		{
			if (!this.OLrYabICqzUHhNHiMImPlyaKbTOC)
			{
				return;
			}
			if (this.UJEOhnXTHiONyIENJWWzuQQXDcxD <= 0f)
			{
				return;
			}
			Vector3 vector = this.ndQVLDoeMtKTqUvmwopRhDymsOCq(new Vector3(this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[0], this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[1], this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[2]), this.UJEOhnXTHiONyIENJWWzuQQXDcxD);
			DualSenseDriver.EsYBMTdrwoaSVzJNZHVldAVqMEWnA(ref vector);
			Vector3 vector2 = new Vector3(this.accelerometers[0].fMhqucJRJNsUdAJvmXXypyMclolM[0] * -1f, this.accelerometers[0].fMhqucJRJNsUdAJvmXXypyMclolM[1] * -1f, this.accelerometers[0].fMhqucJRJNsUdAJvmXXypyMclolM[2] * -1f);
			this.wYrHNQQZCtGETBuyCQjmZnoluOsH(vector2, vector);
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x0000D2A2 File Offset: 0x0000B4A2
		private static bool EsYBMTdrwoaSVzJNZHVldAVqMEWnA(ref Vector3 A_0)
		{
			if (A_0.magnitude < 0.004f)
			{
				A_0.x = 0f;
				A_0.y = 0f;
				A_0.z = 0f;
				return false;
			}
			return true;
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x0003AE58 File Offset: 0x00039058
		private void wYrHNQQZCtGETBuyCQjmZnoluOsH(Vector3 A_1, Vector3 A_2)
		{
			Quaternion quaternion = Quaternion.Euler(A_2);
			float sqrMagnitude = A_1.sqrMagnitude;
			DualSenseDriver.THkjUUSYqVMOvRhtYmGppzDDHIbG thkjUUSYqVMOvRhtYmGppzDDHIbG;
			if (sqrMagnitude > 16777216f && sqrMagnitude < 268435460f && this.LjYtNcGwmloOXtuzwIhebhfloNHl(A_1, out thkjUUSYqVMOvRhtYmGppzDDHIbG))
			{
				Quaternion quaternion2 = this.IApCnCUFLmEfeuXsqYZpgiplBhVx * quaternion;
				if (!this.PQLoPKnjblWDNeiyuCMeDgBRAPCfA)
				{
					this.PQLoPKnjblWDNeiyuCMeDgBRAPCfA = true;
					this.MLuZxZZjEhTJRhnUfAsBeYYQylQC = Quaternion.identity * Quaternion.Euler(new Vector3(90f, 0f, 0f));
					this.PKCVqYYnQOCUIeSEVuIssRoCPZJq = this.IApCnCUFLmEfeuXsqYZpgiplBhVx;
				}
				this.MLuZxZZjEhTJRhnUfAsBeYYQylQC *= quaternion;
				this.PKCVqYYnQOCUIeSEVuIssRoCPZJq *= quaternion;
				Quaternion quaternion3;
				if ((thkjUUSYqVMOvRhtYmGppzDDHIbG & DualSenseDriver.THkjUUSYqVMOvRhtYmGppzDDHIbG.XZ) != DualSenseDriver.THkjUUSYqVMOvRhtYmGppzDDHIbG.None)
				{
					quaternion3 = this.ybcblQWRHwyNoOnPTYmzdNeMCXxP(A_1, quaternion2.eulerAngles.y);
				}
				else if ((thkjUUSYqVMOvRhtYmGppzDDHIbG & DualSenseDriver.THkjUUSYqVMOvRhtYmGppzDDHIbG.Y) != DualSenseDriver.THkjUUSYqVMOvRhtYmGppzDDHIbG.None)
				{
					quaternion3 = this.nyXGEeIUfNTvLzfrBjxqdbjUPciO(A_1, 0f);
					Vector3 vector = this.PKCVqYYnQOCUIeSEVuIssRoCPZJq * Vector3.right;
					float num = -MathTools.SignedAngle(new Vector3(vector.x, 0f, vector.z), Vector3.right, Vector3.up);
					quaternion3 = Quaternion.Euler(0f, num, 0f) * quaternion3;
				}
				else
				{
					quaternion3 = Quaternion.identity;
				}
				this.IApCnCUFLmEfeuXsqYZpgiplBhVx = Quaternion.Lerp(quaternion2, quaternion3, 0.01999998f);
				return;
			}
			this.IApCnCUFLmEfeuXsqYZpgiplBhVx *= quaternion;
			if (this.PQLoPKnjblWDNeiyuCMeDgBRAPCfA)
			{
				this.PQLoPKnjblWDNeiyuCMeDgBRAPCfA = false;
			}
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x0003AFD0 File Offset: 0x000391D0
		private static Quaternion LUYZLzkePwXaxulusDQwXpGDGeTk(Quaternion A_0, Vector3 A_1)
		{
			Vector3 vector = DualSenseDriver.tiQBBXEoZfmUhNzrmuqBFuwkliDHA(new Vector3(A_0.x, A_0.y, A_0.z), A_1);
			return new Quaternion(vector.x, vector.y, vector.z, A_0.w);
		}

		// Token: 0x0600146B RID: 5227 RVA: 0x0003B018 File Offset: 0x00039218
		private static Vector3 tiQBBXEoZfmUhNzrmuqBFuwkliDHA(Vector3 A_0, Vector3 A_1)
		{
			float num = Vector3.Dot(A_1, A_1);
			if (num < 1E-45f)
			{
				return Vector3.zero;
			}
			return A_1 * Vector3.Dot(A_0, A_1) / num;
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x0003B050 File Offset: 0x00039250
		private Quaternion TLyZAdmzkqBnqgBJZLIGPkxGazAm(Quaternion A_1, DualSenseDriver.TiDfeZzDWSMTIXJascplxNosbFUV A_2)
		{
			Vector4 vector = default(Vector4);
			if (MathTools.Approximately(A_1.w, 0f) && MathTools.Approximately(A_1[(int)A_2], 0f))
			{
				A_1 = Quaternion.identity;
			}
			else
			{
				float num = A_1[(int)A_2];
				float num2 = MathTools.Sqrt(A_1.w * A_1.w + num * num);
				vector[3] = A_1.w / num2;
				vector[(int)A_2] = num / num2;
				A_1 = new Quaternion(vector[0], vector[1], vector[2], vector[3]);
			}
			return A_1;
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x0003B0FC File Offset: 0x000392FC
		public static Quaternion Inverse(Quaternion quaternion)
		{
			float num = quaternion.x * quaternion.x + quaternion.y * quaternion.y + quaternion.z * quaternion.z + quaternion.w * quaternion.w;
			float num2 = 1f / num;
			Quaternion quaternion2;
			quaternion2.x = -quaternion.x * num2;
			quaternion2.y = -quaternion.y * num2;
			quaternion2.z = -quaternion.z * num2;
			quaternion2.w = quaternion.w * num2;
			return quaternion2;
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x0003B18C File Offset: 0x0003938C
		private float rRjnsDnaxhATkgibcnXSlQqzmlpd(float A_1, float A_2)
		{
			A_1 = MathTools.ClampAngle360(A_1);
			A_2 = MathTools.ClampAngle360(A_2);
			if (A_1 == A_2)
			{
				return 0f;
			}
			if (A_1 >= 180f)
			{
				A_1 -= 360f;
			}
			if (A_2 >= 180f)
			{
				A_2 -= 360f;
			}
			return A_1 - A_2;
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x0003B1D8 File Offset: 0x000393D8
		private Vector3 dVlHzmvhQqodQUPEfQKeIxcfeZDb(Vector3 A_1, float A_2 = 0f)
		{
			float num = MathTools.Atan2(A_1.z, A_1.y);
			float num2 = MathTools.Sqrt(MathTools.Pow(A_1.y, 2f) + MathTools.Pow(A_1.z, 2f));
			float num3 = MathTools.Atan2(A_1.x, num2);
			float num4 = num * 57.29578f + 180f;
			float num5 = -num3 * 57.29578f;
			return new Vector3(num4, A_2, num5);
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x0003B248 File Offset: 0x00039448
		private Quaternion ybcblQWRHwyNoOnPTYmzdNeMCXxP(Vector3 A_1, float A_2 = 0f)
		{
			float num = MathTools.Atan2(A_1.z, A_1.y);
			float num2 = MathTools.Sqrt(MathTools.Pow(A_1.y, 2f) + MathTools.Pow(A_1.z, 2f));
			float num3 = MathTools.Atan2(A_1.x, num2);
			float num4 = num * 57.29578f + 180f;
			float num5 = -num3 * 57.29578f;
			return Quaternion.Euler(num4, A_2, num5);
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x0003B2B8 File Offset: 0x000394B8
		private Quaternion nyXGEeIUfNTvLzfrBjxqdbjUPciO(Vector3 A_1, float A_2 = 0f)
		{
			float num = MathTools.Atan2(A_1.z, A_1.y);
			float num2 = MathTools.Sqrt(MathTools.Pow(A_1.y, 2f) + MathTools.Pow(A_1.z, 2f));
			float num3 = MathTools.Atan2(A_1.x, num2);
			float num4 = num * 57.29578f + 180f;
			float num5 = -num3 * 57.29578f;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, num5) * Quaternion.Euler(num4, 0f, 0f);
			if (A_2 != 0f)
			{
				return quaternion * Quaternion.Euler(0f, A_2, 0f);
			}
			return quaternion;
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x0000D2D5 File Offset: 0x0000B4D5
		private float RwDcFQKdmeRqrgrdEzqGoQomzUcHA(Vector3 A_1)
		{
			return MathTools.Atan2(A_1.x, A_1.z) * 57.29578f;
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x0000D2EE File Offset: 0x0000B4EE
		private bool CgaMMBTkVTdIXHdEZzYEDZGaCprJA(float A_1)
		{
			return A_1 >= 45f && A_1 <= 70f;
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x0003B36C File Offset: 0x0003956C
		private bool LjYtNcGwmloOXtuzwIhebhfloNHl(Vector3 A_1, out DualSenseDriver.THkjUUSYqVMOvRhtYmGppzDDHIbG A_2)
		{
			A_1.Normalize();
			A_2 = DualSenseDriver.THkjUUSYqVMOvRhtYmGppzDDHIbG.None;
			bool flag = false;
			if (this.pdDEgRJiVROVWiogRHUDlrrqYhHEA(A_1))
			{
				flag = true;
				A_2 |= DualSenseDriver.THkjUUSYqVMOvRhtYmGppzDDHIbG.XZ;
			}
			if (this.YEnaHCAkfaKLLSawMZNnoPHJTdXt(A_1))
			{
				flag = true;
				A_2 |= DualSenseDriver.THkjUUSYqVMOvRhtYmGppzDDHIbG.Y;
			}
			return flag;
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x0000D305 File Offset: 0x0000B505
		private bool pdDEgRJiVROVWiogRHUDlrrqYhHEA(Vector3 A_1)
		{
			return A_1.y <= 0f && Vector3.Angle(Vector3.down, A_1) <= 45f;
		}

		// Token: 0x06001476 RID: 5238 RVA: 0x0000D32B File Offset: 0x0000B52B
		private bool YEnaHCAkfaKLLSawMZNnoPHJTdXt(Vector3 A_1)
		{
			return A_1.z >= 0f && Vector3.Angle(new Vector3(0f, 0f, 1f), A_1) <= 20f;
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x0000D360 File Offset: 0x0000B560
		private Vector3 dXUShajpCpEXuhrAHnaEzcMqMTUrA(float[] A_1)
		{
			return new Vector3(A_1[0] * 0.00012207031f * -1f, A_1[1] * 0.00012207031f * -1f, A_1[2] * 0.00012207031f);
		}

		// Token: 0x06001478 RID: 5240 RVA: 0x0003B3A8 File Offset: 0x000395A8
		private Vector3 ndQVLDoeMtKTqUvmwopRhDymsOCq(RingBuffer<PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA> A_1)
		{
			Vector3 vector = default(Vector3);
			int count = A_1.Count;
			for (int i = 0; i < count; i++)
			{
				PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA veIDguvhVZawOKGvsEQTjylTXHjfA = A_1[i];
				vector += this.ndQVLDoeMtKTqUvmwopRhDymsOCq(veIDguvhVZawOKGvsEQTjylTXHjfA.fMhqucJRJNsUdAJvmXXypyMclolM, veIDguvhVZawOKGvsEQTjylTXHjfA.QXetGkJcnkyIMhFJMPOguDoEhIEKA);
			}
			return vector;
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x0000D38E File Offset: 0x0000B58E
		private Vector3 ndQVLDoeMtKTqUvmwopRhDymsOCq(Vector3 A_1, float A_2)
		{
			A_1.x *= -1f;
			A_1.y *= -1f;
			return A_1 * 0.06103702f * A_2;
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x0000D3C1 File Offset: 0x0000B5C1
		private int XiBvLbfVXLjaXunQuipLfTwpDKMq(int A_1)
		{
			A_1 &= 15;
			return A_1;
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x0000D3CA File Offset: 0x0000B5CA
		private void DWpHfWGocTwXzKaRaLxqQLWkGrME(byte[] A_1, float[] A_2)
		{
			A_2[0] = (float)BitConverter.ToInt16(A_1, 0);
			A_2[1] = (float)BitConverter.ToInt16(A_1, 2);
			A_2[2] = (float)BitConverter.ToInt16(A_1, 4);
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x0000D3CA File Offset: 0x0000B5CA
		private void EYmHZghBHlFaZGeQUAfjPTPMFrnd(byte[] A_1, float[] A_2)
		{
			A_2[0] = (float)BitConverter.ToInt16(A_1, 0);
			A_2[1] = (float)BitConverter.ToInt16(A_1, 2);
			A_2[2] = (float)BitConverter.ToInt16(A_1, 4);
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x0000D3ED File Offset: 0x0000B5ED
		private float BtAshdQBwMbALKbjFqKGfKSrHmI()
		{
			return this.UJEOhnXTHiONyIENJWWzuQQXDcxD;
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x0003B3F4 File Offset: 0x000395F4
		private void KjlMHffdhjgslUhEhITmNnCREBvM(NativeBuffer A_1, liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData[] A_2)
		{
			int num = 33 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB;
			int num2 = (int)(A_1[1 + num] + (A_1[2 + num] & 15) * byte.MaxValue);
			int num3 = ((A_1[2 + num] & 240) >> 4) + (int)(A_1[3 + num] * 16);
			int num4 = (int)(A_1[5 + num] + (A_1[6 + num] & 15) * byte.MaxValue);
			int num5 = ((A_1[6 + num] & 240) >> 4) + (int)(A_1[7 + num] * 16);
			byte b = A_1[num];
			bool flag = b < 128;
			byte b2 = A_1[num + 4];
			bool flag2 = b2 < 128;
			int num6 = (int)(b & 127);
			int num7 = (int)(b2 & 127);
			A_2[0].isTouching = flag;
			A_2[0].touchId = this.IgIbbPnvXcnWJIsiACxBgCtIJLVI(0, flag, num6);
			A_2[0].positionRawX = num2;
			A_2[0].positionRawY = num3;
			A_2[1].isTouching = flag2;
			A_2[1].touchId = this.IgIbbPnvXcnWJIsiACxBgCtIJLVI(1, flag2, num7);
			A_2[1].positionRawX = num4;
			A_2[1].positionRawY = num5;
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x0003B538 File Offset: 0x00039738
		private int IgIbbPnvXcnWJIsiACxBgCtIJLVI(int A_1, bool A_2, int A_3)
		{
			if (!A_2)
			{
				this.MXhWiNbxjlcVpknkdDsbQaXXSfcf[A_1] = -1;
				this.jmYgNpTcfdxHDtaeGCYIdWvPjAjcA[A_1] = A_3;
				return -1;
			}
			if (A_3 != this.jmYgNpTcfdxHDtaeGCYIdWvPjAjcA[A_1])
			{
				int otfxszHjvZhLIBlRvEPnJcyMqvWCA = this.OTFXszHjvZhLIBlRvEPnJcyMqvWCA;
				if (this.OTFXszHjvZhLIBlRvEPnJcyMqvWCA == 2147483647)
				{
					this.OTFXszHjvZhLIBlRvEPnJcyMqvWCA = 0;
				}
				else
				{
					this.OTFXszHjvZhLIBlRvEPnJcyMqvWCA++;
				}
				this.jmYgNpTcfdxHDtaeGCYIdWvPjAjcA[A_1] = A_3;
				this.MXhWiNbxjlcVpknkdDsbQaXXSfcf[A_1] = otfxszHjvZhLIBlRvEPnJcyMqvWCA;
				return otfxszHjvZhLIBlRvEPnJcyMqvWCA;
			}
			return this.MXhWiNbxjlcVpknkdDsbQaXXSfcf[A_1];
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x0000D3F5 File Offset: 0x0000B5F5
		private void aINHWosBZKpKvpoKYgaKVKIFOXW()
		{
			this.neZoaEKgKtEJUxZIKEsBHIoDMHEn = true;
			this.VBSQhTMpYwBjGiEDbtxRSbHtdUxY();
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x0000D3F5 File Offset: 0x0000B5F5
		private void iJzSMlioeaoyTIcjekNKkRelRYFi()
		{
			this.neZoaEKgKtEJUxZIKEsBHIoDMHEn = true;
			this.VBSQhTMpYwBjGiEDbtxRSbHtdUxY();
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x0000D404 File Offset: 0x0000B604
		private void AeiCOMCujCEJfaDEBKRpTzfjNEJaA()
		{
			this.vdcNMFbTomdhISIByJBwJaFYInPEA = true;
			this.VBSQhTMpYwBjGiEDbtxRSbHtdUxY();
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x0000D413 File Offset: 0x0000B613
		private void VBSQhTMpYwBjGiEDbtxRSbHtdUxY()
		{
			this.qdXSzsdfOcOpmffLvuoIwFYQoLkB = true;
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x0003B5B0 File Offset: 0x000397B0
		~DualSenseDriver()
		{
			this.Dispose(false);
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x0003B5E0 File Offset: 0x000397E0
		protected override void Dispose(bool disposing)
		{
			if (base.disposed)
			{
				return;
			}
			base.Dispose(disposing);
			if (disposing)
			{
				this.StopVibration();
				this.xxYQFOgakZmCMiKoDlRJprICWdtF(bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Synchronous);
				if (this.zUAjwYyBztAZZkoXXqqoxqMuaUUp != null)
				{
					this.zUAjwYyBztAZZkoXXqqoxqMuaUUp.Dispose();
				}
				if (this.eZzbmajcLAtAnwXkPOduLbglPAHFb != null)
				{
					this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Dispose();
				}
			}
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x0003B634 File Offset: 0x00039834
		public static bool Matches(int vid, int pid)
		{
			for (int i = 0; i < Consts.pidVids_sony_dualSense.Count; i++)
			{
				if ((int)Consts.pidVids_sony_dualSense[i].vendorId == vid && (int)Consts.pidVids_sony_dualSense[i].productId == pid)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x0003B680 File Offset: 0x00039880
		private static uint wUcZcsqzgKoWNfbLrjrMsUAIAUegA(NativeBuffer A_0, int A_1)
		{
			uint num = 3940166985U;
			for (int i = 0; i < A_1; i++)
			{
				num = DualSenseDriver.GehTgAWhhXTEHNMwBIghrOmzNScv[(int)((byte)num ^ A_0[i])] ^ (num >> 8);
			}
			return num;
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x0000D41C File Offset: 0x0000B61C
		private static DualSenseDriver.WUpQNfqHWeEascQpiWQxPpSTXlZQA LzsyQUtYZkzYqPqiZCDIPAmJGlSt(DualSenseOtherLightBrightness A_0)
		{
			switch (A_0)
			{
			case DualSenseOtherLightBrightness.Low:
				return DualSenseDriver.WUpQNfqHWeEascQpiWQxPpSTXlZQA.Low;
			case DualSenseOtherLightBrightness.Medium:
				return DualSenseDriver.WUpQNfqHWeEascQpiWQxPpSTXlZQA.Medium;
			case DualSenseOtherLightBrightness.High:
				return DualSenseDriver.WUpQNfqHWeEascQpiWQxPpSTXlZQA.High;
			default:
				throw new NotImplementedException();
			}
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x0000D43D File Offset: 0x0000B63D
		private static DualSenseOtherLightBrightness SxmDWDwWWhldrIUeiooZMDTKauMCA(DualSenseDriver.WUpQNfqHWeEascQpiWQxPpSTXlZQA A_0)
		{
			switch (A_0)
			{
			case DualSenseDriver.WUpQNfqHWeEascQpiWQxPpSTXlZQA.High:
				return DualSenseOtherLightBrightness.High;
			case DualSenseDriver.WUpQNfqHWeEascQpiWQxPpSTXlZQA.Medium:
				return DualSenseOtherLightBrightness.Medium;
			case DualSenseDriver.WUpQNfqHWeEascQpiWQxPpSTXlZQA.Low:
				return DualSenseOtherLightBrightness.Low;
			default:
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x0003B6B8 File Offset: 0x000398B8
		private static DualSenseDriver.tMJLdwQuymWjojjacaMWXIrfcxOX lFwpEJAaogVfrFrkZgJxVpzwwyJK(DualSenseTriggerType A_0, byte A_1)
		{
			byte b;
			if (A_0 != DualSenseTriggerType.Left)
			{
				if (A_0 != DualSenseTriggerType.Right)
				{
					return DualSenseDriver.tMJLdwQuymWjojjacaMWXIrfcxOX.Off;
				}
				b = new DualSenseDriver.DTSmeqhMLFHtbCNRaEYOMUcvreZcA(A_1).neiEqvasEflWEVRCYdNGeTIbOQMC;
			}
			else
			{
				b = new DualSenseDriver.DTSmeqhMLFHtbCNRaEYOMUcvreZcA(A_1).NRifUCgVBHANUiauVtcqIoxGBFut;
			}
			switch (b)
			{
			case 0:
				return DualSenseDriver.tMJLdwQuymWjojjacaMWXIrfcxOX.Off;
			case 1:
				return DualSenseDriver.tMJLdwQuymWjojjacaMWXIrfcxOX.Feedback;
			case 2:
				return DualSenseDriver.tMJLdwQuymWjojjacaMWXIrfcxOX.Weapon;
			case 3:
				return DualSenseDriver.tMJLdwQuymWjojjacaMWXIrfcxOX.Vibration;
			case 4:
				return DualSenseDriver.tMJLdwQuymWjojjacaMWXIrfcxOX.SlopeFeedback;
			default:
				return DualSenseDriver.tMJLdwQuymWjojjacaMWXIrfcxOX.Off;
			}
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x0003B71C File Offset: 0x0003991C
		private static DualSenseTriggerEffectState iejpKDMuzYrMSSkKjoaulouRdoScA(DualSenseTriggerType A_0, byte A_1, byte A_2)
		{
			byte b = new DualSenseDriver.DTSmeqhMLFHtbCNRaEYOMUcvreZcA(A_1).NRifUCgVBHANUiauVtcqIoxGBFut;
			switch (DualSenseDriver.lFwpEJAaogVfrFrkZgJxVpzwwyJK(A_0, A_2))
			{
			case DualSenseDriver.tMJLdwQuymWjojjacaMWXIrfcxOX.Off:
				return DualSenseTriggerEffectState.Off;
			case DualSenseDriver.tMJLdwQuymWjojjacaMWXIrfcxOX.Feedback:
				if (b == 0)
				{
					return DualSenseTriggerEffectState.FeedbackIdle;
				}
				if (b != 1)
				{
					return DualSenseTriggerEffectState.FeedbackIdle;
				}
				return DualSenseTriggerEffectState.FeedbackApplyingForce;
			case DualSenseDriver.tMJLdwQuymWjojjacaMWXIrfcxOX.Weapon:
				switch (b)
				{
				case 0:
					return DualSenseTriggerEffectState.WeaponIdle;
				case 1:
					return DualSenseTriggerEffectState.WeaponFiring;
				case 2:
					return DualSenseTriggerEffectState.WeaponFired;
				default:
					return DualSenseTriggerEffectState.WeaponIdle;
				}
				break;
			case DualSenseDriver.tMJLdwQuymWjojjacaMWXIrfcxOX.Vibration:
				if (b == 0)
				{
					return DualSenseTriggerEffectState.VibrationIdle;
				}
				if (b != 1)
				{
					return DualSenseTriggerEffectState.VibrationIdle;
				}
				return DualSenseTriggerEffectState.VibrationVibrating;
			case DualSenseDriver.tMJLdwQuymWjojjacaMWXIrfcxOX.SlopeFeedback:
				switch (b)
				{
				case 0:
					return (DualSenseTriggerEffectState)8;
				case 1:
					return (DualSenseTriggerEffectState)9;
				case 2:
					return (DualSenseTriggerEffectState)10;
				default:
					return (DualSenseTriggerEffectState)8;
				}
				break;
			default:
				return DualSenseTriggerEffectState.Off;
			}
		}

		// Token: 0x0600148C RID: 5260 RVA: 0x0000D45E File Offset: 0x0000B65E
		[Conditional("DEBUG_THIS")]
		protected static void DLog(object msg)
		{
			if (msg == null)
			{
				return;
			}
			Logger.Log("DualSenseDriver: " + ((msg != null) ? msg.ToString() : null));
		}

		// Token: 0x04002E67 RID: 11879
		private const float OgLxVKPPGjcPbMxfNVsIVenBgxrbA = 4f;

		// Token: 0x04002E68 RID: 11880
		private const int jVqJLsYShZYVfJhTCNvOVFZJFOuG = 15;

		// Token: 0x04002E69 RID: 11881
		private const int hXjdFkPjtVoEXrXEGQgbotrAKGNE = 2;

		// Token: 0x04002E6A RID: 11882
		private const int PwkbsBFXlqhyPTCCjRNnadjoTkJyA = 0;

		// Token: 0x04002E6B RID: 11883
		private const int jTtpcAJuJDoffRcpiEcqDFImxltnA = 1912;

		// Token: 0x04002E6C RID: 11884
		private const int VOYAxJBTWRsvtdidySXzzzIzchlU = 0;

		// Token: 0x04002E6D RID: 11885
		private const int qSAIViqTDQQFSgiXNQoguuOgcgJ = 941;

		// Token: 0x04002E6E RID: 11886
		private const bool WoWBPsrUgNQUJNvjYmZBNSsPgFlN = false;

		// Token: 0x04002E6F RID: 11887
		private const bool CMUGSGjIhWfSZxJvRiaVdSFMZonZ = true;

		// Token: 0x04002E70 RID: 11888
		private const float udariUGTDUaEyZppcSGTUjCjHOeM = 2.5f;

		// Token: 0x04002E71 RID: 11889
		private const int KpmDaKuYGiROjvHBdKSehJzuDNrx = 0;

		// Token: 0x04002E72 RID: 11890
		private const int EHjhmeTfLPpcflRVeTzDjROzXPvD = 0;

		// Token: 0x04002E73 RID: 11891
		private const int vKBxHyGjgdETxhWKmZtJDnydiuol = 1;

		// Token: 0x04002E74 RID: 11892
		private const int ANgkrIuRRdTDnkQWacqXvLclvllf = 0;

		// Token: 0x04002E75 RID: 11893
		private const int QuPCxBCVGBmXMRIkHROGCObNNXfrA = 0;

		// Token: 0x04002E76 RID: 11894
		private const int ABNiMtkOiwxOwsVbDVAxpzOdrTgUA = 0;

		// Token: 0x04002E77 RID: 11895
		private const int tKthvsBzGWeddzAkpBNIkPUeqyLf = 1;

		// Token: 0x04002E78 RID: 11896
		private const int LHVgieqTxIAoEjfxcGcqVxcKMOsF = 49;

		// Token: 0x04002E79 RID: 11897
		private const int hBSGFqDVFuKiChEeGOEenpjgLFmyb = 0;

		// Token: 0x04002E7A RID: 11898
		private const int rNwGCbpjmHQXhoDOgdyLSyeYhdCb = 1;

		// Token: 0x04002E7B RID: 11899
		private const int eeJkJjOpAmPmnDkEMWQPZkknLvxb = 64;

		// Token: 0x04002E7C RID: 11900
		private const int HmdEOMqtrlESpcdVQIogajVqABmM = 48;

		// Token: 0x04002E7D RID: 11901
		private const int BJUMXNTDdphjzqhKjRVhnwjJGQQW = 78;

		// Token: 0x04002E7E RID: 11902
		private const int YMJgrBQvJOeOKoqkgwPIqTlBuKbv = 5;

		// Token: 0x04002E7F RID: 11903
		private const int hOjsEOeNnPhqwjHlUeOofAsfmoXPB = 41;

		// Token: 0x04002E80 RID: 11904
		private const byte TtHvotFhIFxXydMHDTNynKZuZJPt = 1;

		// Token: 0x04002E81 RID: 11905
		private const byte qpKrYiDirFBastivUauUQDHQcGZh = 2;

		// Token: 0x04002E82 RID: 11906
		private const int JweUorlbDJfVkZxUNssndNdTBOQY = 1;

		// Token: 0x04002E83 RID: 11907
		private const int oxyzyrfHiKnkYndjWPQtwdnloiqp = 2;

		// Token: 0x04002E84 RID: 11908
		private const int vfYHqNDfAlUjSfJRSyzMmCnEATJU = 3;

		// Token: 0x04002E85 RID: 11909
		private const int xMnApshozpqXCCpIDpCxgTJFIxddE = 4;

		// Token: 0x04002E86 RID: 11910
		private const int XjvzFxRPVdBezFgnpFfXyBhavQsS = 5;

		// Token: 0x04002E87 RID: 11911
		private const int EtqhhEIFFZiZUlFRmUTlhknXBbGR = 6;

		// Token: 0x04002E88 RID: 11912
		private const int SeASwifpETWuXwtDZHQvEodbJovf = 8;

		// Token: 0x04002E89 RID: 11913
		private const int MjDRRLOrkudTEPktQlkKTBLmEXoHA = 22;

		// Token: 0x04002E8A RID: 11914
		private const int wnuIOZHfhRzYZDsdUStnkucWpUHP = 16;

		// Token: 0x04002E8B RID: 11915
		private const int xIchGBDQHwhjFlWUavlohLsTZsIi = 33;

		// Token: 0x04002E8C RID: 11916
		private const int GrRaNdqLiiJcNfijgTcIkTQjmTML = 8;

		// Token: 0x04002E8D RID: 11917
		private const int dpXUuocGniIHAmSIfzZRCUeJGQqR = 9;

		// Token: 0x04002E8E RID: 11918
		private const int HIgquBICuceEfjerFTDZelFIDZXR = 10;

		// Token: 0x04002E8F RID: 11919
		private const int nqByAJJDWepCKzCoQbSEEcqCHbZWA = 28;

		// Token: 0x04002E90 RID: 11920
		private const int vXPBMWVaFSPiBflUkgDZHbqTSObsA = 54;

		// Token: 0x04002E91 RID: 11921
		private const int thMVmztKDxHOrbJWDtwposYmfCyr = 55;

		// Token: 0x04002E92 RID: 11922
		private const int ktNEQGFZWDBUcYSfNOecdlGekNSac = 54;

		// Token: 0x04002E93 RID: 11923
		private const int YmHcrFRmVFDCRiYDJXtxUHwjUfgU = 43;

		// Token: 0x04002E94 RID: 11924
		private const int mBoVuDCuIIQAZxEAyTbjNlXufSBIA = 42;

		// Token: 0x04002E95 RID: 11925
		private const int frxOWBIJMmJzYXKrZeJghaXPVuyk = 48;

		// Token: 0x04002E96 RID: 11926
		private const bool NguVRxENyJqcmPocePBANeJluter = true;

		// Token: 0x04002E97 RID: 11927
		private const int rVSHxIxfWiipPmnbgBbjicKQAvnz = 60;

		// Token: 0x04002E98 RID: 11928
		private const int YTnOHKliKTIcTFCDKeAKaeheigCFc = 60;

		// Token: 0x04002E99 RID: 11929
		private const int ObrzRuZXQBCMxQmjphmAbwAXmtbfA = 3000000;

		// Token: 0x04002E9A RID: 11930
		private const float LhBRYjgQKCMvwxraTBuuRzASHhyy = 8192f;

		// Token: 0x04002E9B RID: 11931
		private const float lYXcjLSqmXHcTaYMPqlPdbAvLxQP = 0.0010652969f;

		// Token: 0x04002E9C RID: 11932
		private const float tgfJUEBPocgnbEnbrbetTsbhpTqaA = 0.06103702f;

		// Token: 0x04002E9D RID: 11933
		private const bool gTkVgcnKATtFNGOcYTrdgunHSXTV = true;

		// Token: 0x04002E9E RID: 11934
		private const bool CxJkaNUOCEQAOjfChQmZGDrbkuko = true;

		// Token: 0x04002E9F RID: 11935
		private const bool kVCjOtuZLeSqtlxydpEUDKYbHaSG = true;

		// Token: 0x04002EA0 RID: 11936
		private const bool aKteBJhYnGNgBMacYkFcurZrkZArA = true;

		// Token: 0x04002EA1 RID: 11937
		private const float MEimZavVCqpppIecAWQTqMeRINRAA = 4096f;

		// Token: 0x04002EA2 RID: 11938
		private const float faeiUuVSerfnSAGtwfbsZyjNIRLKA = 16384f;

		// Token: 0x04002EA3 RID: 11939
		private const float itfpMgEgbrztlloaqHWJcbXvlOQrA = 16777216f;

		// Token: 0x04002EA4 RID: 11940
		private const float dacEBIBnkRlURWGKsEabavdTISqEA = 268435460f;

		// Token: 0x04002EA5 RID: 11941
		private const float BFYubHIvrXPxHDSKLGnRihQyNrrX = 0.01999998f;

		// Token: 0x04002EA6 RID: 11942
		private const float SEIehQYipHeFuLSykhKWMoDucjkf = 8192f;

		// Token: 0x04002EA7 RID: 11943
		private const float JDzhbfdplLPIBcjNFjWUlokNtcIob = 0.98f;

		// Token: 0x04002EA8 RID: 11944
		private const float WIWCORUWQXdgwjTEPeIiAWbPCSaL = 45f;

		// Token: 0x04002EA9 RID: 11945
		private const float tGykdlwvEbvWaREPPBhbarcHFMmhb = 20f;

		// Token: 0x04002EAA RID: 11946
		private readonly HIDDeviceDriver.IHIDDevice iuzhZXVciVCdTYFgjQLFpFFhNilq;

		// Token: 0x04002EAB RID: 11947
		private readonly HIDDeviceDriver.HIDProperties XUhdQQyVbUkxgURHXODvbNskDGgK;

		// Token: 0x04002EAC RID: 11948
		private readonly bool JxoscOuSZBRZwaBrMCwPpZzAFRJQ;

		// Token: 0x04002EAD RID: 11949
		private readonly int CcHNCeQsYBRtPsjdylVqFiNQgfnd;

		// Token: 0x04002EAE RID: 11950
		private readonly int EwpcKfIIEMEotAcIgrNMABwLewlZ;

		// Token: 0x04002EAF RID: 11951
		private readonly bool OLrYabICqzUHhNHiMImPlyaKbTOC;

		// Token: 0x04002EB0 RID: 11952
		private readonly byte ViznfBNpFSednhPHlqeleuZFCfYMc;

		// Token: 0x04002EB1 RID: 11953
		private readonly int NaKHKMaMMDgOmznapIgtzKDRuRxB;

		// Token: 0x04002EB2 RID: 11954
		private readonly int BHHJTAhkZEHUGogFgmNcEiLzgJteA;

		// Token: 0x04002EB3 RID: 11955
		private readonly int SeporfvdATyofYbbVGToQSpLbHSgA;

		// Token: 0x04002EB4 RID: 11956
		private readonly int sJwPEawrYRgvqPwXBfGXRJFupewk;

		// Token: 0x04002EB5 RID: 11957
		private readonly NativeBuffer zUAjwYyBztAZZkoXXqqoxqMuaUUp;

		// Token: 0x04002EB6 RID: 11958
		private readonly NativeBuffer eZzbmajcLAtAnwXkPOduLbglPAHFb;

		// Token: 0x04002EB7 RID: 11959
		private YiAVkYfVaWwdVWmgPHVsvhMHnzrB nyanlHpXCMYyVICbSYEGOwBJyjOA;

		// Token: 0x04002EB8 RID: 11960
		private int zdjOaacfnjEdRjrfrbTNAgFatfceb;

		// Token: 0x04002EB9 RID: 11961
		private bool qdXSzsdfOcOpmffLvuoIwFYQoLkB;

		// Token: 0x04002EBA RID: 11962
		private bool qdxYMdadwsFXbdLxCveBqeSqzOpSA;

		// Token: 0x04002EBB RID: 11963
		private double BcxGeJbxSNXhAkALZcjbJtqKFDMgB;

		// Token: 0x04002EBC RID: 11964
		private byte bAAgAhGEHAKBqCurddUBtQXPbIVIB;

		// Token: 0x04002EBD RID: 11965
		private bool amREBvcUsPqEzgEkbMTBXApZpiSHA;

		// Token: 0x04002EBE RID: 11966
		private bool nsyZAvfJwczSZbShEUHbmzXCqFui;

		// Token: 0x04002EBF RID: 11967
		private bool gjAuYuGcluiqXEmBnGRgoZUQfOiY;

		// Token: 0x04002EC0 RID: 11968
		private Quaternion IApCnCUFLmEfeuXsqYZpgiplBhVx = Quaternion.identity;

		// Token: 0x04002EC1 RID: 11969
		private DualSenseMicrophoneLightMode uIGepYfsyPKoZBahPiUZCbvEuzNRB;

		// Token: 0x04002EC2 RID: 11970
		private DualSenseDriver.WUpQNfqHWeEascQpiWQxPpSTXlZQA WlfPapApUGKJfuyJjLFaAsxxQFkr;

		// Token: 0x04002EC3 RID: 11971
		private DualSensePlayerLightFlags XbgkcXBjefNEufEcBLmrYssfIVPG;

		// Token: 0x04002EC4 RID: 11972
		private bool vNFzZlueqaolFWRqHEzYCyBGIckD;

		// Token: 0x04002EC5 RID: 11973
		private uint tNviAnpMxnAUtcuFqDWBivgtOUcI;

		// Token: 0x04002EC6 RID: 11974
		private float UJEOhnXTHiONyIENJWWzuQQXDcxD;

		// Token: 0x04002EC7 RID: 11975
		private double CeKmgzDfouyNGYwbwffOyQDrRqvc;

		// Token: 0x04002EC8 RID: 11976
		private float hHiasbluqrfQVGAzfAVrxhxbvAix;

		// Token: 0x04002EC9 RID: 11977
		private readonly IDualSenseTriggerEffect[] OsxAFUdADtFetueiuMEIfzqtfJpI = new IDualSenseTriggerEffect[2];

		// Token: 0x04002ECA RID: 11978
		private readonly byte[] FmFIKvCvpLKbbuGFDdozswOIjxfs = new byte[10];

		// Token: 0x04002ECB RID: 11979
		private readonly byte[] ISIumVFRxibCGgoADDFGdOQCVImbA = new byte[11];

		// Token: 0x04002ECC RID: 11980
		private DualSenseTriggerEffectState[] yjjfaYdTMwrkWbjzyKCuiOpFlWzV = new DualSenseTriggerEffectState[2];

		// Token: 0x04002ECD RID: 11981
		private bool cIciJhJTuFDBgdhOdFcaAopePsYR;

		// Token: 0x04002ECE RID: 11982
		private byte zoQeIsGmckOJMPETsOXWEhRmAInj;

		// Token: 0x04002ECF RID: 11983
		private bool vdcNMFbTomdhISIByJBwJaFYInPEA;

		// Token: 0x04002ED0 RID: 11984
		private bool mZVDthRddnTMAgNjreKAYgBRpPuT;

		// Token: 0x04002ED1 RID: 11985
		private bool BJsysIbELYhpIjYBwIpEooGONhYP;

		// Token: 0x04002ED2 RID: 11986
		private bool lkldZuGCsgXSvNARnnAFBaKesVqc;

		// Token: 0x04002ED3 RID: 11987
		private bool NGSYGOsYEraMRfKlkEJblDNIUdcU;

		// Token: 0x04002ED4 RID: 11988
		private bool uJiJSGVgDpejGiHCmQkjBuGAEfkKb;

		// Token: 0x04002ED5 RID: 11989
		private bool neZoaEKgKtEJUxZIKEsBHIoDMHEn;

		// Token: 0x04002ED6 RID: 11990
		private bool uuGwMrXlDFtsgUppEeStDUaPCfveb;

		// Token: 0x04002ED7 RID: 11991
		private bool lnHWCavJGtxbKkHGXSBNuDUPqyTf;

		// Token: 0x04002ED8 RID: 11992
		private byte RpIgIeWULCidRDVDuWVoqMyTallHb;

		// Token: 0x04002ED9 RID: 11993
		private byte mPvsTpeXbkToSFdGcuQvWERRlLfD;

		// Token: 0x04002EDA RID: 11994
		private Quaternion MLuZxZZjEhTJRhnUfAsBeYYQylQC = Quaternion.identity;

		// Token: 0x04002EDB RID: 11995
		private Quaternion PKCVqYYnQOCUIeSEVuIssRoCPZJq = Quaternion.identity;

		// Token: 0x04002EDC RID: 11996
		private bool PQLoPKnjblWDNeiyuCMeDgBRAPCfA;

		// Token: 0x04002EDD RID: 11997
		private int OTFXszHjvZhLIBlRvEPnJcyMqvWCA;

		// Token: 0x04002EDE RID: 11998
		private int[] MXhWiNbxjlcVpknkdDsbQaXXSfcf = new int[2];

		// Token: 0x04002EDF RID: 11999
		private int[] jmYgNpTcfdxHDtaeGCYIdWvPjAjcA = new int[2];

		// Token: 0x04002EE0 RID: 12000
		private static uint[] GehTgAWhhXTEHNMwBIghrOmzNScv = new uint[]
		{
			3523407757U, 2768625435U, 1007455905U, 1259060791U, 3580832660U, 2724731650U, 996231864U, 1281784366U, 3705235391U, 2883475241U,
			852952723U, 1171273221U, 3686048678U, 2897449776U, 901431946U, 1119744540U, 3484811241U, 3098726271U, 565944005U, 1455205971U,
			3369614320U, 3219065702U, 651582172U, 1372678730U, 3245242331U, 3060352845U, 794826487U, 1483155041U, 3322131394U, 2969862996U,
			671994606U, 1594548856U, 3916222277U, 2657877971U, 123907689U, 1885708031U, 3993045852U, 2567322570U, 1010288U, 1997036262U,
			3887548279U, 2427484129U, 163128923U, 2126386893U, 3772416878U, 2547889144U, 248832578U, 2043925204U, 4108050209U, 2212294583U,
			450215437U, 1842515611U, 4088798008U, 2226203566U, 498629140U, 1790921346U, 4194326291U, 2366072709U, 336475711U, 1661535913U,
			4251816714U, 2322244508U, 325317158U, 1684325040U, 2766056989U, 3554254475U, 1255198513U, 1037565863U, 2746444292U, 3568589458U,
			1304234792U, 985283518U, 2852464175U, 3707901625U, 1141589763U, 856455061U, 2909332022U, 3664761504U, 1130791706U, 878818188U,
			3110715001U, 3463352047U, 1466425173U, 543223747U, 3187964512U, 3372436214U, 1342839628U, 655174618U, 3081909835U, 3233089245U,
			1505515367U, 784033777U, 2967466578U, 3352871620U, 1590793086U, 701932520U, 2679148245U, 3904355907U, 1908338681U, 112844655U,
			2564639436U, 4024072794U, 1993550816U, 30677878U, 2439710439U, 3865851505U, 2137352139U, 140662621U, 2517025534U, 3775001192U,
			2013832146U, 252678980U, 2181537457U, 4110462503U, 1812594589U, 453955339U, 2238339752U, 4067256894U, 1801730948U, 476252946U,
			2363233923U, 4225443349U, 1657960367U, 366298937U, 2343686810U, 4239843852U, 1707062198U, 314082080U, 1069182125U, 1220369467U,
			3518238081U, 2796764439U, 953657524U, 1339070498U, 3604597144U, 2715744526U, 828499103U, 1181144073U, 3748627891U, 2825434405U,
			906764422U, 1091244048U, 3624026538U, 2936369468U, 571309257U, 1426738271U, 3422756325U, 3137613171U, 627095760U, 1382516806U,
			3413039612U, 3161057642U, 752284923U, 1540473965U, 3268974039U, 3051332929U, 733688034U, 1555824756U, 3316994510U, 2998034776U,
			81022053U, 1943239923U, 3940166985U, 2648514015U, 62490748U, 1958656234U, 3988253008U, 2595281350U, 168805463U, 2097738945U,
			3825313147U, 2466682349U, 224526414U, 2053451992U, 3815530850U, 2490061300U, 425942017U, 1852075159U, 4151131437U, 2154433979U,
			504272920U, 1762240654U, 4026595636U, 2265434530U, 397988915U, 1623188645U, 4189500703U, 2393998729U, 282398762U, 1741824188U,
			4275794182U, 2312913296U, 1231433021U, 1046551979U, 2808630289U, 3496967303U, 1309403428U, 957143474U, 2684717064U, 3607279774U,
			1203610895U, 817534361U, 2847130659U, 3736401077U, 1087398166U, 936857984U, 2933784634U, 3654889644U, 1422998873U, 601230799U,
			3135200373U, 3453512931U, 1404893504U, 616286678U, 3182598252U, 3400902906U, 1510651243U, 755860989U, 3020215367U, 3271812305U,
			1567060338U, 710951396U, 3010007134U, 3295551688U, 1913130485U, 84884835U, 2617666777U, 3942734927U, 1969605100U, 40040826U,
			2607524032U, 3966539862U, 2094237127U, 198489425U, 2464015595U, 3856323709U, 2076066270U, 213479752U, 2511347954U, 3803648100U,
			1874795921U, 414723335U, 2175892669U, 4139142187U, 1758648712U, 534112542U, 2262612132U, 4057696306U, 1633981859U, 375629109U,
			2406151311U, 4167943193U, 1711886778U, 286155052U, 2282172566U, 4278190080U
		};

		// Token: 0x04002EE1 RID: 12001
		private const uint BrYbyhyivZAOPNhnwPlMMkDewNxT = 3940166985U;

		// Token: 0x020002B7 RID: 695
		private enum TiDfeZzDWSMTIXJascplxNosbFUV
		{
			// Token: 0x04002EE3 RID: 12003
			X,
			// Token: 0x04002EE4 RID: 12004
			Y,
			// Token: 0x04002EE5 RID: 12005
			Z
		}

		// Token: 0x020002B8 RID: 696
		private enum THkjUUSYqVMOvRhtYmGppzDDHIbG
		{
			// Token: 0x04002EE7 RID: 12007
			None,
			// Token: 0x04002EE8 RID: 12008
			XZ,
			// Token: 0x04002EE9 RID: 12009
			Y
		}

		// Token: 0x020002B9 RID: 697
		private enum tMJLdwQuymWjojjacaMWXIrfcxOX : byte
		{
			// Token: 0x04002EEB RID: 12011
			Off,
			// Token: 0x04002EEC RID: 12012
			Feedback,
			// Token: 0x04002EED RID: 12013
			Weapon,
			// Token: 0x04002EEE RID: 12014
			Vibration,
			// Token: 0x04002EEF RID: 12015
			SlopeFeedback
		}

		// Token: 0x020002BA RID: 698
		private enum WUpQNfqHWeEascQpiWQxPpSTXlZQA : byte
		{
			// Token: 0x04002EF1 RID: 12017
			High,
			// Token: 0x04002EF2 RID: 12018
			Medium,
			// Token: 0x04002EF3 RID: 12019
			Low
		}

		// Token: 0x020002BB RID: 699
		private enum qSkITJfqyLzAhJczIbwgGzLFhmVQ : byte
		{
			// Token: 0x04002EF5 RID: 12021
			None,
			// Token: 0x04002EF6 RID: 12022
			CompatibleVibrationMode1,
			// Token: 0x04002EF7 RID: 12023
			HapticsSelect,
			// Token: 0x04002EF8 RID: 12024
			RightTriggerEffect = 4,
			// Token: 0x04002EF9 RID: 12025
			LeftTriggerEffect = 8,
			// Token: 0x04002EFA RID: 12026
			AudioVolume = 16,
			// Token: 0x04002EFB RID: 12027
			ToggleInternalSpeaker = 32,
			// Token: 0x04002EFC RID: 12028
			MicrophoneVolume = 64,
			// Token: 0x04002EFD RID: 12029
			ToggleInternalMicOrExternalSpeaker = 128
		}

		// Token: 0x020002BC RID: 700
		private enum RVOUWfZFTnPCxtznQhWqNomvEqKw : byte
		{
			// Token: 0x04002EFF RID: 12031
			None,
			// Token: 0x04002F00 RID: 12032
			MicrophoneLEDControl,
			// Token: 0x04002F01 RID: 12033
			PowerSaveControl,
			// Token: 0x04002F02 RID: 12034
			LightbarControl = 4,
			// Token: 0x04002F03 RID: 12035
			TurnOffLEDs = 8,
			// Token: 0x04002F04 RID: 12036
			PlayerIndicatorLEDControl = 16,
			// Token: 0x04002F05 RID: 12037
			Unknown1 = 32,
			// Token: 0x04002F06 RID: 12038
			ChangeOverallMotorEffectPower = 64,
			// Token: 0x04002F07 RID: 12039
			Unknown2 = 128
		}

		// Token: 0x020002BD RID: 701
		private enum mbKDOTUdwvHzaGHzGshCnkXEmkmw : byte
		{
			// Token: 0x04002F09 RID: 12041
			None,
			// Token: 0x04002F0A RID: 12042
			OtherLightBrightnessControl,
			// Token: 0x04002F0B RID: 12043
			LightbarSetupControl,
			// Token: 0x04002F0C RID: 12044
			CompatibleVibrationMode2 = 4
		}

		// Token: 0x020002BE RID: 702
		private struct DTSmeqhMLFHtbCNRaEYOMUcvreZcA
		{
			// Token: 0x1700033E RID: 830
			// (get) Token: 0x0600148E RID: 5262 RVA: 0x0000D49B File Offset: 0x0000B69B
			// (set) Token: 0x0600148F RID: 5263 RVA: 0x0000D4A7 File Offset: 0x0000B6A7
			public byte neiEqvasEflWEVRCYdNGeTIbOQMC
			{
				get
				{
					return this.YrgAYpAZDOaABbrREYaBPPjtMBtBA & 15;
				}
				set
				{
					if (value >= 16)
					{
						throw new ArithmeticException("Value must be between 0 and 16.");
					}
					this.YrgAYpAZDOaABbrREYaBPPjtMBtBA = (byte)(((int)this.NRifUCgVBHANUiauVtcqIoxGBFut << 4) | (int)(value & 15));
				}
			}

			// Token: 0x1700033F RID: 831
			// (get) Token: 0x06001490 RID: 5264 RVA: 0x0000D4CD File Offset: 0x0000B6CD
			// (set) Token: 0x06001491 RID: 5265 RVA: 0x0000D4D8 File Offset: 0x0000B6D8
			public byte NRifUCgVBHANUiauVtcqIoxGBFut
			{
				get
				{
					return (byte)(this.YrgAYpAZDOaABbrREYaBPPjtMBtBA >> 4);
				}
				set
				{
					if (value >= 16)
					{
						throw new ArithmeticException("Value must be between 0 and 16.");
					}
					this.YrgAYpAZDOaABbrREYaBPPjtMBtBA = (byte)(((int)value << 4) | (int)this.neiEqvasEflWEVRCYdNGeTIbOQMC);
				}
			}

			// Token: 0x06001492 RID: 5266 RVA: 0x0000D4FB File Offset: 0x0000B6FB
			public DTSmeqhMLFHtbCNRaEYOMUcvreZcA(byte A_1)
			{
				this.YrgAYpAZDOaABbrREYaBPPjtMBtBA = A_1;
			}

			// Token: 0x06001493 RID: 5267 RVA: 0x0000D504 File Offset: 0x0000B704
			public DTSmeqhMLFHtbCNRaEYOMUcvreZcA(byte A_1, byte A_2)
			{
				if (A_1 >= 16 || A_2 >= 16)
				{
					throw new ArithmeticException("Value must be between 0 and 16.");
				}
				this.YrgAYpAZDOaABbrREYaBPPjtMBtBA = (byte)(((int)A_2 << 4) | (int)A_1);
			}

			// Token: 0x04002F0D RID: 12045
			private const string QOWNZYmGCxWHImmKAMgjzrTdHTLm = "Value must be between 0 and 16.";

			// Token: 0x04002F0E RID: 12046
			public byte YrgAYpAZDOaABbrREYaBPPjtMBtBA;
		}

		// Token: 0x020002BF RID: 703
		private static class qaevpzswEudaCZxVLSAJGKhvlqJP
		{
			// Token: 0x020002C0 RID: 704
			public enum HrsEKWFgZvBKVxhNEWVDApIRcEFg : byte
			{
				// Token: 0x04002F10 RID: 12048
				Off = 5,
				// Token: 0x04002F11 RID: 12049
				Feedback = 33,
				// Token: 0x04002F12 RID: 12050
				Weapon = 37,
				// Token: 0x04002F13 RID: 12051
				Vibration,
				// Token: 0x04002F14 RID: 12052
				Bow = 34,
				// Token: 0x04002F15 RID: 12053
				Galloping,
				// Token: 0x04002F16 RID: 12054
				Machine = 39,
				// Token: 0x04002F17 RID: 12055
				Simple_Feedback = 1,
				// Token: 0x04002F18 RID: 12056
				Simple_Weapon,
				// Token: 0x04002F19 RID: 12057
				Simple_Vibration = 6,
				// Token: 0x04002F1A RID: 12058
				Limited_Feedback = 17,
				// Token: 0x04002F1B RID: 12059
				Limited_Weapon,
				// Token: 0x04002F1C RID: 12060
				DebugFC = 252,
				// Token: 0x04002F1D RID: 12061
				DebugFD,
				// Token: 0x04002F1E RID: 12062
				DebugFE
			}

			// Token: 0x020002C1 RID: 705
			public static class FjcNDOxZNNkKzocEzCEHYPdhdRAl
			{
				// Token: 0x06001494 RID: 5268 RVA: 0x0003B7B8 File Offset: 0x000399B8
				public static bool uCAFjbdumKMLngNFeKgSzJhzLYpy(byte[] A_0, int A_1)
				{
					A_0[A_1] = 5;
					A_0[A_1 + 1] = 0;
					A_0[A_1 + 2] = 0;
					A_0[A_1 + 3] = 0;
					A_0[A_1 + 4] = 0;
					A_0[A_1 + 5] = 0;
					A_0[A_1 + 6] = 0;
					A_0[A_1 + 7] = 0;
					A_0[A_1 + 8] = 0;
					A_0[A_1 + 9] = 0;
					A_0[A_1 + 10] = 0;
					return true;
				}

				// Token: 0x06001495 RID: 5269 RVA: 0x0003B808 File Offset: 0x00039A08
				public static bool GdgAiODShLNQuErGDMhITRHTBUqeA(byte[] A_0, int A_1, byte A_2, byte A_3)
				{
					if (A_2 > 9)
					{
						return false;
					}
					if (A_3 > 8)
					{
						return false;
					}
					if (A_3 > 0)
					{
						byte b = (A_3 - 1) & 7;
						uint num = 0U;
						ushort num2 = 0;
						for (int i = (int)A_2; i < 10; i++)
						{
							num |= (uint)((uint)b << 3 * i);
							num2 |= (ushort)(1 << i);
						}
						A_0[A_1] = 33;
						A_0[A_1 + 1] = (byte)(num2 & 255);
						A_0[A_1 + 2] = (byte)((num2 >> 8) & 255);
						A_0[A_1 + 3] = (byte)(num & 255U);
						A_0[A_1 + 4] = (byte)((num >> 8) & 255U);
						A_0[A_1 + 5] = (byte)((num >> 16) & 255U);
						A_0[A_1 + 6] = (byte)((num >> 24) & 255U);
						A_0[A_1 + 7] = 0;
						A_0[A_1 + 8] = 0;
						A_0[A_1 + 9] = 0;
						A_0[A_1 + 10] = 0;
						return true;
					}
					return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.uCAFjbdumKMLngNFeKgSzJhzLYpy(A_0, A_1);
				}

				// Token: 0x06001496 RID: 5270 RVA: 0x0003B8D8 File Offset: 0x00039AD8
				public static bool ZYgftxehHUwdGCaudBbBeHmiRNWKc(byte[] A_0, int A_1, byte A_2, byte A_3, byte A_4)
				{
					if (A_2 > 7 || A_2 < 2)
					{
						return false;
					}
					if (A_3 > 8)
					{
						return false;
					}
					if (A_3 <= A_2)
					{
						return false;
					}
					if (A_4 > 8)
					{
						return false;
					}
					if (A_4 > 0)
					{
						ushort num = (ushort)((1 << (int)A_2) | (1 << (int)A_3));
						A_0[A_1] = 37;
						A_0[A_1 + 1] = (byte)(num & 255);
						A_0[A_1 + 2] = (byte)((num >> 8) & 255);
						A_0[A_1 + 3] = A_4 - 1;
						A_0[A_1 + 4] = 0;
						A_0[A_1 + 5] = 0;
						A_0[A_1 + 6] = 0;
						A_0[A_1 + 7] = 0;
						A_0[A_1 + 8] = 0;
						A_0[A_1 + 9] = 0;
						A_0[A_1 + 10] = 0;
						return true;
					}
					return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.uCAFjbdumKMLngNFeKgSzJhzLYpy(A_0, A_1);
				}

				// Token: 0x06001497 RID: 5271 RVA: 0x0003B978 File Offset: 0x00039B78
				public static bool QkzYxcURQkmLrMnsreqiRwafOlQd(byte[] A_0, int A_1, byte A_2, byte A_3, byte A_4)
				{
					if (A_2 > 9)
					{
						return false;
					}
					if (A_3 > 8)
					{
						return false;
					}
					if (A_3 > 0 && A_4 > 0)
					{
						byte b = (A_3 - 1) & 7;
						uint num = 0U;
						ushort num2 = 0;
						for (int i = (int)A_2; i < 10; i++)
						{
							num |= (uint)((uint)b << 3 * i);
							num2 |= (ushort)(1 << i);
						}
						A_0[A_1] = 38;
						A_0[A_1 + 1] = (byte)(num2 & 255);
						A_0[A_1 + 2] = (byte)((num2 >> 8) & 255);
						A_0[A_1 + 3] = (byte)(num & 255U);
						A_0[A_1 + 4] = (byte)((num >> 8) & 255U);
						A_0[A_1 + 5] = (byte)((num >> 16) & 255U);
						A_0[A_1 + 6] = (byte)((num >> 24) & 255U);
						A_0[A_1 + 7] = 0;
						A_0[A_1 + 8] = 0;
						A_0[A_1 + 9] = A_4;
						A_0[A_1 + 10] = 0;
						return true;
					}
					return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.uCAFjbdumKMLngNFeKgSzJhzLYpy(A_0, A_1);
				}

				// Token: 0x06001498 RID: 5272 RVA: 0x0003BA50 File Offset: 0x00039C50
				public static bool FMivARqVmgnqLcvQQhqeGlXmQoQf(byte[] A_0, int A_1, byte[] A_2)
				{
					if (A_2.Length != 10)
					{
						return false;
					}
					if (Enumerable.Any<byte>(A_2, new Func<byte, bool>(DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.lFDEmqDBXlNcVLWxzsXdkPimiehbb.<>9.zdfwNBsLIKQMBpNycLchXpyFKPej)))
					{
						uint num = 0U;
						ushort num2 = 0;
						for (int i = 0; i < 10; i++)
						{
							if (A_2[i] > 0)
							{
								byte b = (A_2[i] - 1) & 7;
								num |= (uint)((uint)b << 3 * i);
								num2 |= (ushort)(1 << i);
							}
						}
						A_0[A_1] = 33;
						A_0[A_1 + 1] = (byte)(num2 & 255);
						A_0[A_1 + 2] = (byte)((num2 >> 8) & 255);
						A_0[A_1 + 3] = (byte)(num & 255U);
						A_0[A_1 + 4] = (byte)((num >> 8) & 255U);
						A_0[A_1 + 5] = (byte)((num >> 16) & 255U);
						A_0[A_1 + 6] = (byte)((num >> 24) & 255U);
						A_0[A_1 + 7] = 0;
						A_0[A_1 + 8] = 0;
						A_0[A_1 + 9] = 0;
						A_0[A_1 + 10] = 0;
						return true;
					}
					return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.uCAFjbdumKMLngNFeKgSzJhzLYpy(A_0, A_1);
				}

				// Token: 0x06001499 RID: 5273 RVA: 0x0003BB48 File Offset: 0x00039D48
				public static bool nAHuydXLdHjjmEnLOXNrtXKJuoJW(byte[] A_0, int A_1, byte A_2, byte A_3, byte A_4, byte A_5)
				{
					if (A_2 > 8 || A_2 < 0)
					{
						return false;
					}
					if (A_3 > 9)
					{
						return false;
					}
					if (A_3 <= A_2)
					{
						return false;
					}
					if (A_4 > 8)
					{
						return false;
					}
					if (A_4 < 1)
					{
						return false;
					}
					if (A_5 > 8)
					{
						return false;
					}
					if (A_5 < 1)
					{
						return false;
					}
					byte[] array = new byte[10];
					float num = 1f * (float)(A_5 - A_4) / (float)(A_3 - A_2);
					for (int i = (int)A_2; i < 10; i++)
					{
						if (i <= (int)A_3)
						{
							array[i] = (byte)Math.Round((double)((float)A_4 + num * (float)(i - (int)A_2)));
						}
						else
						{
							array[i] = A_5;
						}
					}
					return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.FMivARqVmgnqLcvQQhqeGlXmQoQf(A_0, A_1, array);
				}

				// Token: 0x0600149A RID: 5274 RVA: 0x0003BBD8 File Offset: 0x00039DD8
				public static bool FmBWnBjktTLKyLfvipjgLDUVFhXo(byte[] A_0, int A_1, byte A_2, byte[] A_3)
				{
					if (A_3.Length != 10)
					{
						return false;
					}
					if (A_2 > 0)
					{
						if (Enumerable.Any<byte>(A_3, new Func<byte, bool>(DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.lFDEmqDBXlNcVLWxzsXdkPimiehbb.<>9.pqtxuKAQgCqLLMweVOXMSIONzghm)))
						{
							uint num = 0U;
							ushort num2 = 0;
							for (int i = 0; i < 10; i++)
							{
								if (A_3[i] > 0)
								{
									byte b = (A_3[i] - 1) & 7;
									num |= (uint)((uint)b << 3 * i);
									num2 |= (ushort)(1 << i);
								}
							}
							A_0[A_1] = 38;
							A_0[A_1 + 1] = (byte)(num2 & 255);
							A_0[A_1 + 2] = (byte)((num2 >> 8) & 255);
							A_0[A_1 + 3] = (byte)(num & 255U);
							A_0[A_1 + 4] = (byte)((num >> 8) & 255U);
							A_0[A_1 + 5] = (byte)((num >> 16) & 255U);
							A_0[A_1 + 6] = (byte)((num >> 24) & 255U);
							A_0[A_1 + 7] = 0;
							A_0[A_1 + 8] = 0;
							A_0[A_1 + 9] = A_2;
							A_0[A_1 + 10] = 0;
							return true;
						}
					}
					return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.uCAFjbdumKMLngNFeKgSzJhzLYpy(A_0, A_1);
				}

				// Token: 0x0600149B RID: 5275 RVA: 0x0003BCD8 File Offset: 0x00039ED8
				public static bool PHAQEYMfINXgCGkNGzWimnBWHiOs(byte[] A_0, int A_1, byte A_2, byte A_3, byte A_4, byte A_5)
				{
					if (A_2 > 8)
					{
						return false;
					}
					if (A_3 > 8)
					{
						return false;
					}
					if (A_2 >= A_3)
					{
						return false;
					}
					if (A_4 > 8)
					{
						return false;
					}
					if (A_5 > 8)
					{
						return false;
					}
					if (A_3 > 0 && A_4 > 0 && A_5 > 0)
					{
						ushort num = (ushort)((1 << (int)A_2) | (1 << (int)A_3));
						uint num2 = (uint)((int)((A_4 - 1) & 7) | ((int)((A_5 - 1) & 7) << 3));
						A_0[A_1] = 34;
						A_0[A_1 + 1] = (byte)(num & 255);
						A_0[A_1 + 2] = (byte)((num >> 8) & 255);
						A_0[A_1 + 3] = (byte)(num2 & 255U);
						A_0[A_1 + 4] = (byte)((num2 >> 8) & 255U);
						A_0[A_1 + 5] = 0;
						A_0[A_1 + 6] = 0;
						A_0[A_1 + 7] = 0;
						A_0[A_1 + 8] = 0;
						A_0[A_1 + 9] = 0;
						A_0[A_1 + 10] = 0;
						return true;
					}
					return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.uCAFjbdumKMLngNFeKgSzJhzLYpy(A_0, A_1);
				}

				// Token: 0x0600149C RID: 5276 RVA: 0x0003BDA8 File Offset: 0x00039FA8
				public static bool RFyAGjgcrWiQqDscXqOtXIqRRXmtA(byte[] A_0, int A_1, byte A_2, byte A_3, byte A_4, byte A_5, byte A_6)
				{
					if (A_2 > 8)
					{
						return false;
					}
					if (A_3 > 9)
					{
						return false;
					}
					if (A_2 >= A_3)
					{
						return false;
					}
					if (A_5 > 7)
					{
						return false;
					}
					if (A_4 > 6)
					{
						return false;
					}
					if (A_4 >= A_5)
					{
						return false;
					}
					if (A_6 > 0)
					{
						ushort num = (ushort)((1 << (int)A_2) | (1 << (int)A_3));
						uint num2 = (uint)((int)(A_5 & 7) | ((int)(A_4 & 7) << 3));
						A_0[A_1] = 35;
						A_0[A_1 + 1] = (byte)(num & 255);
						A_0[A_1 + 2] = (byte)((num >> 8) & 255);
						A_0[A_1 + 3] = (byte)(num2 & 255U);
						A_0[A_1 + 4] = A_6;
						A_0[A_1 + 5] = 0;
						A_0[A_1 + 6] = 0;
						A_0[A_1 + 7] = 0;
						A_0[A_1 + 8] = 0;
						A_0[A_1 + 9] = 0;
						A_0[A_1 + 10] = 0;
						return true;
					}
					return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.uCAFjbdumKMLngNFeKgSzJhzLYpy(A_0, A_1);
				}

				// Token: 0x0600149D RID: 5277 RVA: 0x0003BE64 File Offset: 0x0003A064
				public static bool OVuvRjpGbfejpCvbZrDKbTTtcFWM(byte[] A_0, int A_1, byte A_2, byte A_3, byte A_4, byte A_5, byte A_6, byte A_7)
				{
					if (A_2 > 8)
					{
						return false;
					}
					if (A_3 > 9)
					{
						return false;
					}
					if (A_3 <= A_2)
					{
						return false;
					}
					if (A_4 > 7)
					{
						return false;
					}
					if (A_5 > 7)
					{
						return false;
					}
					if (A_6 > 0)
					{
						ushort num = (ushort)((1 << (int)A_2) | (1 << (int)A_3));
						uint num2 = (uint)((int)(A_4 & 7) | ((int)(A_5 & 7) << 3));
						A_0[A_1] = 39;
						A_0[A_1 + 1] = (byte)(num & 255);
						A_0[A_1 + 2] = (byte)((num >> 8) & 255);
						A_0[A_1 + 3] = (byte)(num2 & 255U);
						A_0[A_1 + 4] = A_6;
						A_0[A_1 + 5] = A_7;
						A_0[A_1 + 6] = 0;
						A_0[A_1 + 7] = 0;
						A_0[A_1 + 8] = 0;
						A_0[A_1 + 9] = 0;
						A_0[A_1 + 10] = 0;
						return true;
					}
					return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.uCAFjbdumKMLngNFeKgSzJhzLYpy(A_0, A_1);
				}

				// Token: 0x0600149E RID: 5278 RVA: 0x0003BF18 File Offset: 0x0003A118
				public static bool GhMuecLwnYmBIOHIrEOnbgWSlgwcA(byte[] A_0, int A_1, byte A_2, byte A_3)
				{
					A_0[A_1] = 1;
					A_0[A_1 + 1] = A_2;
					A_0[A_1 + 2] = A_3;
					A_0[A_1 + 3] = 0;
					A_0[A_1 + 4] = 0;
					A_0[A_1 + 5] = 0;
					A_0[A_1 + 6] = 0;
					A_0[A_1 + 7] = 0;
					A_0[A_1 + 8] = 0;
					A_0[A_1 + 9] = 0;
					A_0[A_1 + 10] = 0;
					return true;
				}

				// Token: 0x0600149F RID: 5279 RVA: 0x0003BF68 File Offset: 0x0003A168
				public static bool xxKNAcXGPRvuFLZitQNALIQArhZw(byte[] A_0, int A_1, byte A_2, byte A_3, byte A_4)
				{
					A_0[A_1] = 2;
					A_0[A_1 + 1] = A_2;
					A_0[A_1 + 2] = A_3;
					A_0[A_1 + 3] = A_4;
					A_0[A_1 + 4] = 0;
					A_0[A_1 + 5] = 0;
					A_0[A_1 + 6] = 0;
					A_0[A_1 + 7] = 0;
					A_0[A_1 + 8] = 0;
					A_0[A_1 + 9] = 0;
					A_0[A_1 + 10] = 0;
					return true;
				}

				// Token: 0x060014A0 RID: 5280 RVA: 0x0003BFBC File Offset: 0x0003A1BC
				public static bool NEFXhMfPlPdjqJRCxaeoAzZhQNi(byte[] A_0, int A_1, byte A_2, byte A_3, byte A_4)
				{
					if (A_4 > 0 && A_3 > 0)
					{
						A_0[A_1] = 6;
						A_0[A_1 + 1] = A_4;
						A_0[A_1 + 2] = A_3;
						A_0[A_1 + 3] = A_2;
						A_0[A_1 + 4] = 0;
						A_0[A_1 + 5] = 0;
						A_0[A_1 + 6] = 0;
						A_0[A_1 + 7] = 0;
						A_0[A_1 + 8] = 0;
						A_0[A_1 + 9] = 0;
						A_0[A_1 + 10] = 0;
						return true;
					}
					return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.uCAFjbdumKMLngNFeKgSzJhzLYpy(A_0, A_1);
				}

				// Token: 0x060014A1 RID: 5281 RVA: 0x0003C020 File Offset: 0x0003A220
				public static bool BAiDHdkVgfUgvsJyQEtdBkdGDVzRb(byte[] A_0, int A_1, byte A_2, byte A_3)
				{
					if (A_3 > 10)
					{
						return false;
					}
					if (A_3 > 0)
					{
						A_0[A_1] = 17;
						A_0[A_1 + 1] = A_2;
						A_0[A_1 + 2] = A_3;
						A_0[A_1 + 3] = 0;
						A_0[A_1 + 4] = 0;
						A_0[A_1 + 5] = 0;
						A_0[A_1 + 6] = 0;
						A_0[A_1 + 7] = 0;
						A_0[A_1 + 8] = 0;
						A_0[A_1 + 9] = 0;
						A_0[A_1 + 10] = 0;
						return true;
					}
					return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.uCAFjbdumKMLngNFeKgSzJhzLYpy(A_0, A_1);
				}

				// Token: 0x060014A2 RID: 5282 RVA: 0x0003C084 File Offset: 0x0003A284
				public static bool WfyGdUBjhknvwLYcMOnnvTTgDkcbb(byte[] A_0, int A_1, byte A_2, byte A_3, byte A_4)
				{
					if (A_2 < 16)
					{
						return false;
					}
					if (A_3 < A_2 || A_2 + 100 < A_3)
					{
						return false;
					}
					if (A_4 > 10)
					{
						return false;
					}
					if (A_4 > 0)
					{
						A_0[A_1] = 18;
						A_0[A_1 + 1] = A_2;
						A_0[A_1 + 2] = A_3;
						A_0[A_1 + 3] = A_4;
						A_0[A_1 + 4] = 0;
						A_0[A_1 + 5] = 0;
						A_0[A_1 + 6] = 0;
						A_0[A_1 + 7] = 0;
						A_0[A_1 + 8] = 0;
						A_0[A_1 + 9] = 0;
						A_0[A_1 + 10] = 0;
						return true;
					}
					return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.uCAFjbdumKMLngNFeKgSzJhzLYpy(A_0, A_1);
				}

				// Token: 0x020002C2 RID: 706
				public static class bquwZuaXrnthqQvVxACbOhLvhKjbA
				{
					// Token: 0x060014A3 RID: 5283 RVA: 0x0000D527 File Offset: 0x0000B727
					public static bool OGFnCxlgiqBsaAQpBNFcwQyXAbR(byte[] A_0, int A_1)
					{
						return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.uCAFjbdumKMLngNFeKgSzJhzLYpy(A_0, A_1);
					}

					// Token: 0x060014A4 RID: 5284 RVA: 0x0000D530 File Offset: 0x0000B730
					public static bool UymKIwwbJLdvlIfcJgsFTdnWiWQcA(byte[] A_0, int A_1, float A_2, float A_3)
					{
						A_2 = (float)Math.Round((double)(A_2 * 9f));
						A_3 = (float)Math.Round((double)(A_3 * 8f));
						return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.GdgAiODShLNQuErGDMhITRHTBUqeA(A_0, A_1, (byte)A_2, (byte)A_3);
					}

					// Token: 0x060014A5 RID: 5285 RVA: 0x0003C100 File Offset: 0x0003A300
					public static bool MskgXLEQKmlmjgAwIAAaHhzlMjzl(byte[] A_0, int A_1, float A_2, float A_3, float A_4)
					{
						A_2 = (float)Math.Round((double)(A_2 * 9f));
						A_3 = (float)Math.Round((double)(A_3 * 9f));
						A_4 = (float)Math.Round((double)(A_4 * 8f));
						return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.ZYgftxehHUwdGCaudBbBeHmiRNWKc(A_0, A_1, (byte)A_2, (byte)A_3, (byte)A_4);
					}

					// Token: 0x060014A6 RID: 5286 RVA: 0x0003C14C File Offset: 0x0003A34C
					public static bool ohACHzDnVSRpToVgwmkXgiOAmVcTB(byte[] A_0, int A_1, float A_2, float A_3, float A_4)
					{
						A_2 = (float)Math.Round((double)(A_2 * 9f));
						A_3 = (float)Math.Round((double)(A_3 * 8f));
						A_4 = (float)Math.Round((double)(A_4 * 255f));
						return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.QkzYxcURQkmLrMnsreqiRwafOlQd(A_0, A_1, (byte)A_2, (byte)A_3, (byte)A_4);
					}

					// Token: 0x060014A7 RID: 5287 RVA: 0x0003C198 File Offset: 0x0003A398
					public static bool VNpgfeMevAeFQXOxQIkmbMlkvphr(byte[] A_0, int A_1, float[] A_2)
					{
						if (A_2.Length != 10)
						{
							return false;
						}
						byte[] array = new byte[10];
						for (int i = 0; i < 10; i++)
						{
							array[i] = (byte)Math.Round((double)(A_2[i] * 8f));
						}
						return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.FMivARqVmgnqLcvQQhqeGlXmQoQf(A_0, A_1, array);
					}

					// Token: 0x060014A8 RID: 5288 RVA: 0x0003C1E0 File Offset: 0x0003A3E0
					public static bool SkyaDEhBXpfmZyNDPjKcVYJvMLOGA(byte[] A_0, int A_1, float A_2, float A_3, float A_4, float A_5)
					{
						A_2 = (float)Math.Round((double)(A_2 * 9f));
						A_3 = (float)Math.Round((double)(A_3 * 9f));
						A_4 = (float)Math.Round((double)(A_4 * 8f));
						A_5 = (float)Math.Round((double)(A_5 * 8f));
						return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.nAHuydXLdHjjmEnLOXNrtXKJuoJW(A_0, A_1, (byte)A_2, (byte)A_3, (byte)A_4, (byte)A_5);
					}

					// Token: 0x060014A9 RID: 5289 RVA: 0x0003C240 File Offset: 0x0003A440
					public static bool zTaLtotuQLWthKiGSYCkPyLeBvHQ(byte[] A_0, int A_1, float[] A_2, float A_3)
					{
						if (A_2.Length != 10)
						{
							return false;
						}
						A_3 = (float)Math.Round((double)(A_3 * 255f));
						byte[] array = new byte[10];
						for (int i = 0; i < 10; i++)
						{
							array[i] = (byte)Math.Round((double)(A_2[i] * 8f));
						}
						return DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.FmBWnBjktTLKyLfvipjgLDUVFhXo(A_0, A_1, (byte)A_3, array);
					}
				}

				// Token: 0x020002C3 RID: 707
				[CompilerGenerated]
				[Serializable]
				private sealed class lFDEmqDBXlNcVLWxzsXdkPimiehbb
				{
					// Token: 0x060014AC RID: 5292 RVA: 0x0000D569 File Offset: 0x0000B769
					internal bool zdfwNBsLIKQMBpNycLchXpyFKPej(byte A_1)
					{
						return A_1 > 0;
					}

					// Token: 0x060014AD RID: 5293 RVA: 0x0000D569 File Offset: 0x0000B769
					internal bool pqtxuKAQgCqLLMweVOXMSIONzghm(byte A_1)
					{
						return A_1 > 0;
					}

					// Token: 0x04002F1F RID: 12063
					public static readonly DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.lFDEmqDBXlNcVLWxzsXdkPimiehbb <>9 = new DualSenseDriver.qaevpzswEudaCZxVLSAJGKhvlqJP.FjcNDOxZNNkKzocEzCEHYPdhdRAl.lFDEmqDBXlNcVLWxzsXdkPimiehbb();

					// Token: 0x04002F20 RID: 12064
					public static Func<byte, bool> <>9__4_0;

					// Token: 0x04002F21 RID: 12065
					public static Func<byte, bool> <>9__6_0;
				}
			}
		}
	}
}
