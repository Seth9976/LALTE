using System;
using System.Diagnostics;
using Rewired.ControllerExtensions;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using UnityEngine;

namespace Rewired.HID.Drivers
{
	// Token: 0x020002C4 RID: 708
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class DualShock4Driver : HIDDeviceDriver, IDisposable, IHIDControllerExtension, IControllerDriver, IDriver_DualShock4
	{
		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060014AE RID: 5294 RVA: 0x000399CC File Offset: 0x00037BCC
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

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060014AF RID: 5295 RVA: 0x0003C298 File Offset: 0x0003A498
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

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060014B0 RID: 5296 RVA: 0x0000CF4D File Offset: 0x0000B14D
		// (set) Token: 0x060014B1 RID: 5297 RVA: 0x0000CF5C File Offset: 0x0000B15C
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

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060014B2 RID: 5298 RVA: 0x0000CF6C File Offset: 0x0000B16C
		// (set) Token: 0x060014B3 RID: 5299 RVA: 0x0000CF7B File Offset: 0x0000B17B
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

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060014B4 RID: 5300 RVA: 0x0000CF8B File Offset: 0x0000B18B
		// (set) Token: 0x060014B5 RID: 5301 RVA: 0x0000CF9A File Offset: 0x0000B19A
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

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060014B6 RID: 5302 RVA: 0x0000CFAA File Offset: 0x0000B1AA
		// (set) Token: 0x060014B7 RID: 5303 RVA: 0x0000CFB9 File Offset: 0x0000B1B9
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

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060014B8 RID: 5304 RVA: 0x0000CFC9 File Offset: 0x0000B1C9
		// (set) Token: 0x060014B9 RID: 5305 RVA: 0x0000CFD8 File Offset: 0x0000B1D8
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

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060014BA RID: 5306 RVA: 0x0000D56F File Offset: 0x0000B76F
		// (set) Token: 0x060014BB RID: 5307 RVA: 0x0003C2E8 File Offset: 0x0003A4E8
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

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060014BC RID: 5308 RVA: 0x0000D578 File Offset: 0x0000B778
		// (set) Token: 0x060014BD RID: 5309 RVA: 0x0003C340 File Offset: 0x0003A540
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

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x060014BE RID: 5310 RVA: 0x0000D581 File Offset: 0x0000B781
		public Vector3 AccelerometerValue
		{
			get
			{
				return this.dXUShajpCpEXuhrAHnaEzcMqMTUrA(this.accelerometers[0].fMhqucJRJNsUdAJvmXXypyMclolM);
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x060014BF RID: 5311 RVA: 0x0000D076 File Offset: 0x0000B276
		public Vector3 AccelerometerValueRaw
		{
			get
			{
				return new Vector3(this.accelerometers[0].fMhqucJRJNsUdAJvmXXypyMclolM[0], this.accelerometers[0].fMhqucJRJNsUdAJvmXXypyMclolM[1], this.accelerometers[0].fMhqucJRJNsUdAJvmXXypyMclolM[2]);
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x060014C0 RID: 5312 RVA: 0x0000D596 File Offset: 0x0000B796
		public Vector3 GyroscopeValue
		{
			get
			{
				return this.ndQVLDoeMtKTqUvmwopRhDymsOCq(this.gyroscopes[0].ZCdIbtzJnETHcTQNFkISScjOvOYs);
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x060014C1 RID: 5313 RVA: 0x0000D0BF File Offset: 0x0000B2BF
		public Vector3 GyroscopeValueRaw
		{
			get
			{
				return new Vector3(this.gyroscopes[0].fMhqucJRJNsUdAJvmXXypyMclolM[0], this.gyroscopes[0].fMhqucJRJNsUdAJvmXXypyMclolM[1], this.gyroscopes[0].fMhqucJRJNsUdAJvmXXypyMclolM[2]);
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x060014C2 RID: 5314 RVA: 0x0003C398 File Offset: 0x0003A598
		public Vector3 LastGyroscopeValue
		{
			get
			{
				Vector3 vector = new Vector3(this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[0], this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[1], this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[2]);
				return this.ndQVLDoeMtKTqUvmwopRhDymsOCq(vector, this.UJEOhnXTHiONyIENJWWzuQQXDcxD);
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x060014C3 RID: 5315 RVA: 0x0000D0F3 File Offset: 0x0000B2F3
		public Vector3 LastGyroscopeValueRaw
		{
			get
			{
				return new Vector3(this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[0], this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[1], this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[2]);
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x060014C4 RID: 5316 RVA: 0x0000D5AB File Offset: 0x0000B7AB
		public Quaternion Orientation
		{
			get
			{
				return this.IApCnCUFLmEfeuXsqYZpgiplBhVx;
			}
		}

		// Token: 0x060014C5 RID: 5317 RVA: 0x0000D5B3 File Offset: 0x0000B7B3
		public void ResetOrientation()
		{
			this.IApCnCUFLmEfeuXsqYZpgiplBhVx = Quaternion.identity;
			this.PQLoPKnjblWDNeiyuCMeDgBRAPCfA = false;
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x00003511 File Offset: 0x00001711
		public int MaxTouches
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x060014C7 RID: 5319 RVA: 0x00039B50 File Offset: 0x00037D50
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

		// Token: 0x060014C8 RID: 5320 RVA: 0x0000D143 File Offset: 0x0000B343
		public bool IsTouchingAtIndex(int index)
		{
			return index >= 0 && index < 2 && this.touchpads[0].YvDDONNkSwUpVINRGYwGOQghIGOb[index].isTouching;
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x0000D167 File Offset: 0x0000B367
		public bool IsTouchingAtTouchId(int touchId)
		{
			return this.touchpads[0].IUIHgTMjTCuvXqNhHFPvKAcxCcEaA(touchId);
		}

		// Token: 0x060014CA RID: 5322 RVA: 0x0000D177 File Offset: 0x0000B377
		public int GetTouchIdAtIndex(int index)
		{
			if (index < 0 || index >= 2)
			{
				return -1;
			}
			return this.touchpads[0].YvDDONNkSwUpVINRGYwGOQghIGOb[index].touchId;
		}

		// Token: 0x060014CB RID: 5323 RVA: 0x00039B8C File Offset: 0x00037D8C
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

		// Token: 0x060014CC RID: 5324 RVA: 0x00039BF0 File Offset: 0x00037DF0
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

		// Token: 0x060014CD RID: 5325 RVA: 0x00039C68 File Offset: 0x00037E68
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

		// Token: 0x060014CE RID: 5326 RVA: 0x00039CC0 File Offset: 0x00037EC0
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

		// Token: 0x060014CF RID: 5327 RVA: 0x0000D5C7 File Offset: 0x0000B7C7
		public void StopLightFlash()
		{
			this.RpIgIeWULCidRDVDuWVoqMyTallHb = 0;
			this.mPvsTpeXbkToSFdGcuQvWERRlLfD = 0;
			this.qdXSzsdfOcOpmffLvuoIwFYQoLkB = true;
			this.qdxYMdadwsFXbdLxCveBqeSqzOpSA = true;
			this.cTGKHciJBPiVCOSZaDQrOEAWQugp = true;
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x00039D2C File Offset: 0x00037F2C
		public void StopVibration()
		{
			int vibrationMotorCount = base.VibrationMotorCount;
			for (int i = 0; i < vibrationMotorCount; i++)
			{
				this.vibrationMotors[i].bixaqUKvUdJEoeZestXAdanMNdddb = 0;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x060014D1 RID: 5329 RVA: 0x0000D5EC File Offset: 0x0000B7EC
		ushort IHIDControllerExtension.vendorId
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.vendorId;
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x060014D2 RID: 5330 RVA: 0x0000D5F9 File Offset: 0x0000B7F9
		ushort IHIDControllerExtension.productId
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.productId;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x060014D3 RID: 5331 RVA: 0x0000D606 File Offset: 0x0000B806
		string IHIDControllerExtension.productName
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.productName;
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x060014D4 RID: 5332 RVA: 0x0000D613 File Offset: 0x0000B813
		string IHIDControllerExtension.manufacturer
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.manufacturer;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x060014D5 RID: 5333 RVA: 0x0000D620 File Offset: 0x0000B820
		ushort IHIDControllerExtension.usagePage
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.usagePage;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x060014D6 RID: 5334 RVA: 0x0000D62D File Offset: 0x0000B82D
		ushort IHIDControllerExtension.usage
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.usage;
			}
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x0003C3E8 File Offset: 0x0003A5E8
		public DualShock4Driver(HIDDeviceDriver.InitArgs A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("initArgs");
			}
			this.iuzhZXVciVCdTYFgjQLFpFFhNilq = A_1.hidDevice;
			this.XUhdQQyVbUkxgURHXODvbNskDGgK = this.iuzhZXVciVCdTYFgjQLFpFFhNilq.properties;
			this.CcHNCeQsYBRtPsjdylVqFiNQgfnd = A_1.hatZeroValue;
			this.EwpcKfIIEMEotAcIgrNMABwLewlZ = A_1.hatSpan;
			this.HGPHeNWkGetGfhkdghutGdLBspMW = A_1.connectionType;
			this.JxoscOuSZBRZwaBrMCwPpZzAFRJQ = this.HGPHeNWkGetGfhkdghutGdLBspMW == iregGygLtpZBitDqAAhPTKPmXKsu.Bluetooth;
			if (this.JxoscOuSZBRZwaBrMCwPpZzAFRJQ)
			{
				this.XUhdQQyVbUkxgURHXODvbNskDGgK.maxOutputReportLength = 78;
			}
			if (this.XUhdQQyVbUkxgURHXODvbNskDGgK.maxOutputReportLength < 23)
			{
				this.XUhdQQyVbUkxgURHXODvbNskDGgK.maxOutputReportLength = 23;
			}
			this.zUAjwYyBztAZZkoXXqqoxqMuaUUp = new NativeBuffer(64);
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb = new NativeBuffer(this.XUhdQQyVbUkxgURHXODvbNskDGgK.maxOutputReportLength);
			this.nyanlHpXCMYyVICbSYEGOwBJyjOA = new YiAVkYfVaWwdVWmgPHVsvhMHnzrB(this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Pointer, this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Length, this.XUhdQQyVbUkxgURHXODvbNskDGgK.maxOutputReportLength);
			this.lights = new JQchiSsEhdSQoTlTTOdbSMSObyhL[]
			{
				new JQchiSsEhdSQoTlTTOdbSMSObyhL(11, 24, 28)
			};
			this.lights[0].UtKpjVHxCjmuqBcXEsXDJGhRYrer += new Action(this.aINHWosBZKpKvpoKYgaKVKIFOXW);
			this.pEOpnSbmHbCALkPpNZEnqnVzBjBJ = true;
			this.vibrationMotors = new OnisXuOTGALBUYOBwJPGlZiUYLki[]
			{
				new OnisXuOTGALBUYOBwJPGlZiUYLki(0, 255),
				new OnisXuOTGALBUYOBwJPGlZiUYLki(0, 255)
			};
			this.vibrationMotors[0].UtKpjVHxCjmuqBcXEsXDJGhRYrer += new Action(this.AeiCOMCujCEJfaDEBKRpTzfjNEJaA);
			this.vibrationMotors[1].UtKpjVHxCjmuqBcXEsXDJGhRYrer += new Action(this.AeiCOMCujCEJfaDEBKRpTzfjNEJaA);
			if (this.iuzhZXVciVCdTYFgjQLFpFFhNilq.GetHidFeatureData(2, 37, 1000, 3) == null)
			{
				throw new Exception();
			}
			this.PWhFRVjeEqOZrDAyKQkgRnrimNQc = true;
			if (this.JxoscOuSZBRZwaBrMCwPpZzAFRJQ)
			{
				this.OLrYabICqzUHhNHiMImPlyaKbTOC = true;
				this.nyanlHpXCMYyVICbSYEGOwBJyjOA.MSfZAMTnnBaSKwhzTEMpkDQhxVgN = this.nyanlHpXCMYyVICbSYEGOwBJyjOA.MSfZAMTnnBaSKwhzTEMpkDQhxVgN | QejIIYftuBwaRAfYxAKkDeUhVEdpB.WriteDirect;
				this.OLrYabICqzUHhNHiMImPlyaKbTOC = this.NjuNrRGwaVQrbiqVSfBdidpWnHrUA(bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Synchronous);
				if (!this.OLrYabICqzUHhNHiMImPlyaKbTOC)
				{
					this.nyanlHpXCMYyVICbSYEGOwBJyjOA.MSfZAMTnnBaSKwhzTEMpkDQhxVgN = this.nyanlHpXCMYyVICbSYEGOwBJyjOA.MSfZAMTnnBaSKwhzTEMpkDQhxVgN & ~QejIIYftuBwaRAfYxAKkDeUhVEdpB.WriteDirect;
				}
			}
			else
			{
				this.OLrYabICqzUHhNHiMImPlyaKbTOC = this.NjuNrRGwaVQrbiqVSfBdidpWnHrUA(bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Synchronous);
			}
			if (!this.OLrYabICqzUHhNHiMImPlyaKbTOC)
			{
				throw new Exception();
			}
			this.ViznfBNpFSednhPHlqeleuZFCfYMc = 1;
			this.NaKHKMaMMDgOmznapIgtzKDRuRxB = 0;
			if (this.JxoscOuSZBRZwaBrMCwPpZzAFRJQ && this.OLrYabICqzUHhNHiMImPlyaKbTOC)
			{
				this.ViznfBNpFSednhPHlqeleuZFCfYMc = 17;
				this.NaKHKMaMMDgOmznapIgtzKDRuRxB = 2;
			}
			this.BHHJTAhkZEHUGogFgmNcEiLzgJteA = 5 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB;
			this.SeporfvdATyofYbbVGToQSpLbHSgA = 6 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB;
			this.sJwPEawrYRgvqPwXBfGXRJFupewk = 7 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB;
			this.buttons = new nLOPZBhaSIJrpeFrhJLpgMohlJfT[14];
			for (int i = 0; i < 14; i++)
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
					dataIndex = 8 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB,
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
					dataIndex = 9 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB,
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
					dataIndex = 5 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB,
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
					dataIndex = 19 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB,
					bitSize = 48
				}, 3, new Action<byte[], float[]>(this.DWpHfWGocTwXzKaRaLxqQLWkGrME))
			};
			this.gyroscopes = new PrqLKSduhKYilvtruHzpeKfPsVCE[]
			{
				new PrqLKSduhKYilvtruHzpeKfPsVCE(A_1.updateLoopSetting, this.ViznfBNpFSednhPHlqeleuZFCfYMc, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					dataIndex = 13 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB,
					bitSize = 48
				}, 3, 60, new Action<byte[], float[]>(this.EYmHZghBHlFaZGeQUAfjPTPMFrnd), new Func<float>(this.BtAshdQBwMbALKbjFqKGfKSrHmI))
			};
			this.touchpads = new liTsYutoFOvrpNKmHVndAdhSDnQZ[]
			{
				new liTsYutoFOvrpNKmHVndAdhSDnQZ(this.ViznfBNpFSednhPHlqeleuZFCfYMc, new liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchpadInfo(2, 0, 1912, 0, 941, false, true), new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					dataIndex = 35 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB,
					bitSize = 48
				}, 60, new Action<NativeBuffer, liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData[]>(this.KjlMHffdhjgslUhEhITmNnCREBvM))
			};
			this.CeKmgzDfouyNGYwbwffOyQDrRqvc = ReInput.realTime;
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x0000D63A File Offset: 0x0000B83A
		public override void Update(UpdateLoopType updateLoop)
		{
			this.kdZWxlvOrMcEKfwgVcgypsacgDfL();
			this.xxYQFOgakZmCMiKoDlRJprICWdtF(bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Asynchronous);
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x0003CAEC File Offset: 0x0003ACEC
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
			this.bAAgAhGEHAKBqCurddUBtQXPbIVIB = this.zUAjwYyBztAZZkoXXqqoxqMuaUUp[30 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB] & 15;
			this.lrFJxpPhfRfIFAsTjTJfPfidNDpj();
			return true;
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x0000D649 File Offset: 0x0000B849
		public override Controller.Extension CreateControllerExtension()
		{
			return new DualShock4Extension(this);
		}

		// Token: 0x060014DB RID: 5339 RVA: 0x0000D651 File Offset: 0x0000B851
		private void xxYQFOgakZmCMiKoDlRJprICWdtF(bqbqgMtLvTiZIvoyOANqWGQrBfqHA A_1)
		{
			if (!this.qdXSzsdfOcOpmffLvuoIwFYQoLkB)
			{
				return;
			}
			this.NjuNrRGwaVQrbiqVSfBdidpWnHrUA(A_1);
			this.qdXSzsdfOcOpmffLvuoIwFYQoLkB = false;
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x0003CBF0 File Offset: 0x0003ADF0
		private bool NjuNrRGwaVQrbiqVSfBdidpWnHrUA(bqbqgMtLvTiZIvoyOANqWGQrBfqHA A_1)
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

		// Token: 0x060014DD RID: 5341 RVA: 0x0003CC24 File Offset: 0x0003AE24
		private unsafe void cpoYPrvylHWXEyiBkiJyuIeuuzjE()
		{
			byte b = 0;
			b |= 1;
			this.vdcNMFbTomdhISIByJBwJaFYInPEA = false;
			b |= 2;
			this.pEOpnSbmHbCALkPpNZEnqnVzBjBJ = false;
			b |= 4;
			this.cTGKHciJBPiVCOSZaDQrOEAWQugp = false;
			byte b2 = 128;
			if (this.JxoscOuSZBRZwaBrMCwPpZzAFRJQ)
			{
				b2 |= 64;
			}
			if (this.PWhFRVjeEqOZrDAyKQkgRnrimNQc)
			{
				b2 |= 4;
				this.PWhFRVjeEqOZrDAyKQkgRnrimNQc = false;
			}
			if (this.JxoscOuSZBRZwaBrMCwPpZzAFRJQ && this.OLrYabICqzUHhNHiMImPlyaKbTOC)
			{
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[0] = 17;
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[1] = b2;
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[2] = 0;
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[3] = b;
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[4] = 0;
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[5] = 0;
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[6] = (byte)this.vibrationMotors[1].bixaqUKvUdJEoeZestXAdanMNdddb;
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[7] = (byte)this.vibrationMotors[0].bixaqUKvUdJEoeZestXAdanMNdddb;
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[8] = this.lights[0].BcLjsMbYLXnuansWshXGctIyfBfY;
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[9] = this.lights[0].GXjREgTziWmbCSYSdEvjCDOMIswI;
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[10] = this.lights[0].WncrDYmxIonNmoPoERNIjezrJEdT;
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[11] = this.RpIgIeWULCidRDVDuWVoqMyTallHb;
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[12] = this.mPvsTpeXbkToSFdGcuQvWERRlLfD;
				int bdvfOgeLGegbCqEUUUlqWPXQJvs = this.nyanlHpXCMYyVICbSYEGOwBJyjOA.BdvfOgeLGegbCqEUUUlqWPXQJvs;
				uint num = DualShock4Driver.PZhkEEusgxzeLpJqiDzNomwlFpAM.fleZuBNzLSTTFEahbxyIDOpcdsiX((byte*)(void*)this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Pointer, bdvfOgeLGegbCqEUUUlqWPXQJvs - 4, 162U);
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Write(num, bdvfOgeLGegbCqEUUUlqWPXQJvs - 4);
				return;
			}
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[0] = 5;
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[1] = b;
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[2] = 0;
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[4] = (byte)this.vibrationMotors[1].bixaqUKvUdJEoeZestXAdanMNdddb;
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[5] = (byte)this.vibrationMotors[0].bixaqUKvUdJEoeZestXAdanMNdddb;
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[6] = this.lights[0].BcLjsMbYLXnuansWshXGctIyfBfY;
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[7] = this.lights[0].GXjREgTziWmbCSYSdEvjCDOMIswI;
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[8] = this.lights[0].WncrDYmxIonNmoPoERNIjezrJEdT;
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[9] = this.RpIgIeWULCidRDVDuWVoqMyTallHb;
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[10] = this.mPvsTpeXbkToSFdGcuQvWERRlLfD;
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x0003CE94 File Offset: 0x0003B094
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

		// Token: 0x060014DF RID: 5343 RVA: 0x0003CEF0 File Offset: 0x0003B0F0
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
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x0003ACF8 File Offset: 0x00038EF8
		private void OFmCPdfzcEKkOwSVPjpxAGJFxZYpB(naSilbgWWWNxaYcuzKEMBztgnQAf[] A_1, NativeBuffer A_2, double A_3)
		{
			for (int i = 0; i < A_1.Length; i++)
			{
				A_1[i].CwNzGKiwukgOrPrCcBDTwrHkfBDu(A_2, A_3);
			}
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x0000D66B File Offset: 0x0000B86B
		private void kdZWxlvOrMcEKfwgVcgypsacgDfL()
		{
			if (this.isVibrating && ReInput.realTime >= this.BcxGeJbxSNXhAkALZcjbJtqKFDMgB)
			{
				this.qdXSzsdfOcOpmffLvuoIwFYQoLkB = true;
				this.vdcNMFbTomdhISIByJBwJaFYInPEA = true;
			}
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x0003D050 File Offset: 0x0003B250
		private void vyOursnYqmPcAQehIYJcKkuGqlGH(NativeBuffer A_1)
		{
			if (!this.OLrYabICqzUHhNHiMImPlyaKbTOC)
			{
				return;
			}
			ushort num = this.zUAjwYyBztAZZkoXXqqoxqMuaUUp.ReadUShort(10 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB);
			float num3;
			if (num != this.tNviAnpMxnAUtcuFqDWBivgtOUcI)
			{
				int num2;
				if (num < this.tNviAnpMxnAUtcuFqDWBivgtOUcI)
				{
					num2 = (int)(num + ushort.MaxValue - this.tNviAnpMxnAUtcuFqDWBivgtOUcI);
				}
				else
				{
					num2 = (int)(num - this.tNviAnpMxnAUtcuFqDWBivgtOUcI);
				}
				num3 = (float)num2 / 187500f;
			}
			else
			{
				num3 = 0f;
			}
			this.tNviAnpMxnAUtcuFqDWBivgtOUcI = num;
			this.UJEOhnXTHiONyIENJWWzuQQXDcxD = num3;
		}

		// Token: 0x060014E3 RID: 5347 RVA: 0x0003D0C8 File Offset: 0x0003B2C8
		private void lrFJxpPhfRfIFAsTjTJfPfidNDpj()
		{
			if (!this.OLrYabICqzUHhNHiMImPlyaKbTOC)
			{
				return;
			}
			float ujeohnXTHiONyIENJWWzuQQXDcxD = this.UJEOhnXTHiONyIENJWWzuQQXDcxD;
			Vector3 vector = this.ndQVLDoeMtKTqUvmwopRhDymsOCq(new Vector3(this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[0], this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[1], this.gyroscopes[0].KOUsxqLxeYqdMWjLXdnXdSFoIupsA[2]), this.UJEOhnXTHiONyIENJWWzuQQXDcxD);
			DualShock4Driver.EsYBMTdrwoaSVzJNZHVldAVqMEWnA(ref vector);
			Vector3 vector2 = new Vector3(this.accelerometers[0].fMhqucJRJNsUdAJvmXXypyMclolM[0] * -1f, this.accelerometers[0].fMhqucJRJNsUdAJvmXXypyMclolM[1] * -1f, this.accelerometers[0].fMhqucJRJNsUdAJvmXXypyMclolM[2] * -1f);
			this.wYrHNQQZCtGETBuyCQjmZnoluOsH(vector2, vector);
		}

		// Token: 0x060014E4 RID: 5348 RVA: 0x0000D2A2 File Offset: 0x0000B4A2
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

		// Token: 0x060014E5 RID: 5349 RVA: 0x0003D180 File Offset: 0x0003B380
		private void wYrHNQQZCtGETBuyCQjmZnoluOsH(Vector3 A_1, Vector3 A_2)
		{
			Quaternion quaternion = Quaternion.Euler(A_2);
			float sqrMagnitude = A_1.sqrMagnitude;
			DualShock4Driver.LaZiStZuAvpDqNoLMTNNIvXIQPPN laZiStZuAvpDqNoLMTNNIvXIQPPN;
			if (sqrMagnitude > 16777216f && sqrMagnitude < 268435460f && this.LjYtNcGwmloOXtuzwIhebhfloNHl(A_1, out laZiStZuAvpDqNoLMTNNIvXIQPPN))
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
				if ((laZiStZuAvpDqNoLMTNNIvXIQPPN & DualShock4Driver.LaZiStZuAvpDqNoLMTNNIvXIQPPN.XZ) != DualShock4Driver.LaZiStZuAvpDqNoLMTNNIvXIQPPN.None)
				{
					quaternion3 = this.ybcblQWRHwyNoOnPTYmzdNeMCXxP(A_1, quaternion2.eulerAngles.y);
				}
				else if ((laZiStZuAvpDqNoLMTNNIvXIQPPN & DualShock4Driver.LaZiStZuAvpDqNoLMTNNIvXIQPPN.Y) != DualShock4Driver.LaZiStZuAvpDqNoLMTNNIvXIQPPN.None)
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

		// Token: 0x060014E6 RID: 5350 RVA: 0x0003D2F8 File Offset: 0x0003B4F8
		private static Quaternion LUYZLzkePwXaxulusDQwXpGDGeTk(Quaternion A_0, Vector3 A_1)
		{
			Vector3 vector = DualShock4Driver.tiQBBXEoZfmUhNzrmuqBFuwkliDHA(new Vector3(A_0.x, A_0.y, A_0.z), A_1);
			return new Quaternion(vector.x, vector.y, vector.z, A_0.w);
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x0003B018 File Offset: 0x00039218
		private static Vector3 tiQBBXEoZfmUhNzrmuqBFuwkliDHA(Vector3 A_0, Vector3 A_1)
		{
			float num = Vector3.Dot(A_1, A_1);
			if (num < 1E-45f)
			{
				return Vector3.zero;
			}
			return A_1 * Vector3.Dot(A_0, A_1) / num;
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x0003B050 File Offset: 0x00039250
		private Quaternion TLyZAdmzkqBnqgBJZLIGPkxGazAm(Quaternion A_1, DualShock4Driver.BUsosPjmkyytrrbTeAnvJgckltAh A_2)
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

		// Token: 0x060014E9 RID: 5353 RVA: 0x0003B0FC File Offset: 0x000392FC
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

		// Token: 0x060014EA RID: 5354 RVA: 0x0003B18C File Offset: 0x0003938C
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

		// Token: 0x060014EB RID: 5355 RVA: 0x0003B1D8 File Offset: 0x000393D8
		private Vector3 dVlHzmvhQqodQUPEfQKeIxcfeZDb(Vector3 A_1, float A_2 = 0f)
		{
			float num = MathTools.Atan2(A_1.z, A_1.y);
			float num2 = MathTools.Sqrt(MathTools.Pow(A_1.y, 2f) + MathTools.Pow(A_1.z, 2f));
			float num3 = MathTools.Atan2(A_1.x, num2);
			float num4 = num * 57.29578f + 180f;
			float num5 = -num3 * 57.29578f;
			return new Vector3(num4, A_2, num5);
		}

		// Token: 0x060014EC RID: 5356 RVA: 0x0003B248 File Offset: 0x00039448
		private Quaternion ybcblQWRHwyNoOnPTYmzdNeMCXxP(Vector3 A_1, float A_2 = 0f)
		{
			float num = MathTools.Atan2(A_1.z, A_1.y);
			float num2 = MathTools.Sqrt(MathTools.Pow(A_1.y, 2f) + MathTools.Pow(A_1.z, 2f));
			float num3 = MathTools.Atan2(A_1.x, num2);
			float num4 = num * 57.29578f + 180f;
			float num5 = -num3 * 57.29578f;
			return Quaternion.Euler(num4, A_2, num5);
		}

		// Token: 0x060014ED RID: 5357 RVA: 0x0003B2B8 File Offset: 0x000394B8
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

		// Token: 0x060014EE RID: 5358 RVA: 0x0000D2D5 File Offset: 0x0000B4D5
		private float RwDcFQKdmeRqrgrdEzqGoQomzUcHA(Vector3 A_1)
		{
			return MathTools.Atan2(A_1.x, A_1.z) * 57.29578f;
		}

		// Token: 0x060014EF RID: 5359 RVA: 0x0000D2EE File Offset: 0x0000B4EE
		private bool CgaMMBTkVTdIXHdEZzYEDZGaCprJA(float A_1)
		{
			return A_1 >= 45f && A_1 <= 70f;
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x0003D340 File Offset: 0x0003B540
		private bool LjYtNcGwmloOXtuzwIhebhfloNHl(Vector3 A_1, out DualShock4Driver.LaZiStZuAvpDqNoLMTNNIvXIQPPN A_2)
		{
			A_1.Normalize();
			A_2 = DualShock4Driver.LaZiStZuAvpDqNoLMTNNIvXIQPPN.None;
			bool flag = false;
			if (this.pdDEgRJiVROVWiogRHUDlrrqYhHEA(A_1))
			{
				flag = true;
				A_2 |= DualShock4Driver.LaZiStZuAvpDqNoLMTNNIvXIQPPN.XZ;
			}
			if (this.YEnaHCAkfaKLLSawMZNnoPHJTdXt(A_1))
			{
				flag = true;
				A_2 |= DualShock4Driver.LaZiStZuAvpDqNoLMTNNIvXIQPPN.Y;
			}
			return flag;
		}

		// Token: 0x060014F1 RID: 5361 RVA: 0x0000D305 File Offset: 0x0000B505
		private bool pdDEgRJiVROVWiogRHUDlrrqYhHEA(Vector3 A_1)
		{
			return A_1.y <= 0f && Vector3.Angle(Vector3.down, A_1) <= 45f;
		}

		// Token: 0x060014F2 RID: 5362 RVA: 0x0000D32B File Offset: 0x0000B52B
		private bool YEnaHCAkfaKLLSawMZNnoPHJTdXt(Vector3 A_1)
		{
			return A_1.z >= 0f && Vector3.Angle(new Vector3(0f, 0f, 1f), A_1) <= 20f;
		}

		// Token: 0x060014F3 RID: 5363 RVA: 0x0000D360 File Offset: 0x0000B560
		private Vector3 dXUShajpCpEXuhrAHnaEzcMqMTUrA(float[] A_1)
		{
			return new Vector3(A_1[0] * 0.00012207031f * -1f, A_1[1] * 0.00012207031f * -1f, A_1[2] * 0.00012207031f);
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x0003D37C File Offset: 0x0003B57C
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

		// Token: 0x060014F5 RID: 5365 RVA: 0x0000D38E File Offset: 0x0000B58E
		private Vector3 ndQVLDoeMtKTqUvmwopRhDymsOCq(Vector3 A_1, float A_2)
		{
			A_1.x *= -1f;
			A_1.y *= -1f;
			return A_1 * 0.06103702f * A_2;
		}

		// Token: 0x060014F6 RID: 5366 RVA: 0x0000D3C1 File Offset: 0x0000B5C1
		private int XiBvLbfVXLjaXunQuipLfTwpDKMq(int A_1)
		{
			A_1 &= 15;
			return A_1;
		}

		// Token: 0x060014F7 RID: 5367 RVA: 0x0000D3CA File Offset: 0x0000B5CA
		private void DWpHfWGocTwXzKaRaLxqQLWkGrME(byte[] A_1, float[] A_2)
		{
			A_2[0] = (float)BitConverter.ToInt16(A_1, 0);
			A_2[1] = (float)BitConverter.ToInt16(A_1, 2);
			A_2[2] = (float)BitConverter.ToInt16(A_1, 4);
		}

		// Token: 0x060014F8 RID: 5368 RVA: 0x0000D3CA File Offset: 0x0000B5CA
		private void EYmHZghBHlFaZGeQUAfjPTPMFrnd(byte[] A_1, float[] A_2)
		{
			A_2[0] = (float)BitConverter.ToInt16(A_1, 0);
			A_2[1] = (float)BitConverter.ToInt16(A_1, 2);
			A_2[2] = (float)BitConverter.ToInt16(A_1, 4);
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x0000D690 File Offset: 0x0000B890
		private float BtAshdQBwMbALKbjFqKGfKSrHmI()
		{
			return this.UJEOhnXTHiONyIENJWWzuQQXDcxD;
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x0003D3C8 File Offset: 0x0003B5C8
		private void KjlMHffdhjgslUhEhITmNnCREBvM(NativeBuffer A_1, liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData[] A_2)
		{
			int num = 35 + this.NaKHKMaMMDgOmznapIgtzKDRuRxB;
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

		// Token: 0x060014FB RID: 5371 RVA: 0x0003D50C File Offset: 0x0003B70C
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

		// Token: 0x060014FC RID: 5372 RVA: 0x0000D698 File Offset: 0x0000B898
		private void aINHWosBZKpKvpoKYgaKVKIFOXW()
		{
			this.pEOpnSbmHbCALkPpNZEnqnVzBjBJ = true;
			this.VBSQhTMpYwBjGiEDbtxRSbHtdUxY();
		}

		// Token: 0x060014FD RID: 5373 RVA: 0x0000D6A7 File Offset: 0x0000B8A7
		private void iJzSMlioeaoyTIcjekNKkRelRYFi()
		{
			this.cTGKHciJBPiVCOSZaDQrOEAWQugp = true;
			this.VBSQhTMpYwBjGiEDbtxRSbHtdUxY();
		}

		// Token: 0x060014FE RID: 5374 RVA: 0x0000D6B6 File Offset: 0x0000B8B6
		private void AeiCOMCujCEJfaDEBKRpTzfjNEJaA()
		{
			this.vdcNMFbTomdhISIByJBwJaFYInPEA = true;
			this.VBSQhTMpYwBjGiEDbtxRSbHtdUxY();
		}

		// Token: 0x060014FF RID: 5375 RVA: 0x0000D6C5 File Offset: 0x0000B8C5
		private void VBSQhTMpYwBjGiEDbtxRSbHtdUxY()
		{
			this.qdXSzsdfOcOpmffLvuoIwFYQoLkB = true;
		}

		// Token: 0x06001500 RID: 5376 RVA: 0x0003B5B0 File Offset: 0x000397B0
		~DualShock4Driver()
		{
			this.Dispose(false);
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x0003D584 File Offset: 0x0003B784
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

		// Token: 0x06001502 RID: 5378 RVA: 0x0003D5D8 File Offset: 0x0003B7D8
		public static bool Matches(int vid, int pid)
		{
			for (int i = 0; i < Consts.pidVids_sony_dualShock4.Count; i++)
			{
				if ((int)Consts.pidVids_sony_dualShock4[i].vendorId == vid && (int)Consts.pidVids_sony_dualShock4[i].productId == pid)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x0000D6CE File Offset: 0x0000B8CE
		[Conditional("DEBUG_THIS")]
		private static void KgAwVdbtOYkeZUPguldCGvFtdVTq(object A_0)
		{
			Logger.Log(A_0, true);
		}

		// Token: 0x04002F22 RID: 12066
		private const float OgLxVKPPGjcPbMxfNVsIVenBgxrbA = 4f;

		// Token: 0x04002F23 RID: 12067
		private const int jVqJLsYShZYVfJhTCNvOVFZJFOuG = 14;

		// Token: 0x04002F24 RID: 12068
		private const int hXjdFkPjtVoEXrXEGQgbotrAKGNE = 2;

		// Token: 0x04002F25 RID: 12069
		private const int PwkbsBFXlqhyPTCCjRNnadjoTkJyA = 0;

		// Token: 0x04002F26 RID: 12070
		private const int jTtpcAJuJDoffRcpiEcqDFImxltnA = 1912;

		// Token: 0x04002F27 RID: 12071
		private const int VOYAxJBTWRsvtdidySXzzzIzchlU = 0;

		// Token: 0x04002F28 RID: 12072
		private const int qSAIViqTDQQFSgiXNQoguuOgcgJ = 941;

		// Token: 0x04002F29 RID: 12073
		private const bool WoWBPsrUgNQUJNvjYmZBNSsPgFlN = false;

		// Token: 0x04002F2A RID: 12074
		private const bool CMUGSGjIhWfSZxJvRiaVdSFMZonZ = true;

		// Token: 0x04002F2B RID: 12075
		private const float udariUGTDUaEyZppcSGTUjCjHOeM = 2.5f;

		// Token: 0x04002F2C RID: 12076
		private const int KpmDaKuYGiROjvHBdKSehJzuDNrx = 0;

		// Token: 0x04002F2D RID: 12077
		private const int EHjhmeTfLPpcflRVeTzDjROzXPvD = 0;

		// Token: 0x04002F2E RID: 12078
		private const int vKBxHyGjgdETxhWKmZtJDnydiuol = 1;

		// Token: 0x04002F2F RID: 12079
		private const int ANgkrIuRRdTDnkQWacqXvLclvllf = 0;

		// Token: 0x04002F30 RID: 12080
		private const int QuPCxBCVGBmXMRIkHROGCObNNXfrA = 0;

		// Token: 0x04002F31 RID: 12081
		private const int ABNiMtkOiwxOwsVbDVAxpzOdrTgUA = 0;

		// Token: 0x04002F32 RID: 12082
		private const int tKthvsBzGWeddzAkpBNIkPUeqyLf = 1;

		// Token: 0x04002F33 RID: 12083
		private const int RyfGmjQiLNoXtPtPxpDnVJfcnaET = 17;

		// Token: 0x04002F34 RID: 12084
		private const int hBSGFqDVFuKiChEeGOEenpjgLFmyb = 0;

		// Token: 0x04002F35 RID: 12085
		private const int IcgnQFHIrfejzKjmkKCXOrAAgaSb = 2;

		// Token: 0x04002F36 RID: 12086
		private const int eeJkJjOpAmPmnDkEMWQPZkknLvxb = 64;

		// Token: 0x04002F37 RID: 12087
		private const int wRDtPuRkixWWJVUbQrfNzAKRJxPq = 78;

		// Token: 0x04002F38 RID: 12088
		private const byte zttdInGLuJMueDSlrCrEsjqelfrf = 17;

		// Token: 0x04002F39 RID: 12089
		private const byte doljmLmecULUYeLbQgZVbDwVTqkt = 5;

		// Token: 0x04002F3A RID: 12090
		private const byte gdkCOWvZvSioKXOJlQCJuBhNhGseA = 2;

		// Token: 0x04002F3B RID: 12091
		private const byte hOjsEOeNnPhqwjHlUeOofAsfmoXPB = 37;

		// Token: 0x04002F3C RID: 12092
		private const byte NbEZLCGGCvpblnmVLDDcgzOYwaeD = 5;

		// Token: 0x04002F3D RID: 12093
		private const byte LlLJTAShngiOWXJovEdgAexqZmMD = 41;

		// Token: 0x04002F3E RID: 12094
		private const byte vRTGOtfLEOEyyzaAcrDUJwYOcCCiA = 163;

		// Token: 0x04002F3F RID: 12095
		private const byte XzmDauHzBUVLOwNqeBQvaDZjoSgd = 49;

		// Token: 0x04002F40 RID: 12096
		private const byte HiSepyhjeQPEJQJNJtHcnnwFRALO = 18;

		// Token: 0x04002F41 RID: 12097
		private const byte aYrfsKSqlrzCzRNqVlVdXMsLVxfT = 16;

		// Token: 0x04002F42 RID: 12098
		private const byte qXTdCjFVMsFEDNGhmLYkLICbZTwPA = 161;

		// Token: 0x04002F43 RID: 12099
		private const byte rLXEDQCGaAxgLQyJlWYimYqamMvqA = 162;

		// Token: 0x04002F44 RID: 12100
		private const byte AKyRwqiTfIcDQYQqeikJdixCudSy = 163;

		// Token: 0x04002F45 RID: 12101
		private const int JweUorlbDJfVkZxUNssndNdTBOQY = 1;

		// Token: 0x04002F46 RID: 12102
		private const int oxyzyrfHiKnkYndjWPQtwdnloiqp = 2;

		// Token: 0x04002F47 RID: 12103
		private const int vfYHqNDfAlUjSfJRSyzMmCnEATJU = 3;

		// Token: 0x04002F48 RID: 12104
		private const int xMnApshozpqXCCpIDpCxgTJFIxddE = 4;

		// Token: 0x04002F49 RID: 12105
		private const int XjvzFxRPVdBezFgnpFfXyBhavQsS = 8;

		// Token: 0x04002F4A RID: 12106
		private const int EtqhhEIFFZiZUlFRmUTlhknXBbGR = 9;

		// Token: 0x04002F4B RID: 12107
		private const int SeASwifpETWuXwtDZHQvEodbJovf = 5;

		// Token: 0x04002F4C RID: 12108
		private const int MjDRRLOrkudTEPktQlkKTBLmEXoHA = 19;

		// Token: 0x04002F4D RID: 12109
		private const int wnuIOZHfhRzYZDsdUStnkucWpUHP = 13;

		// Token: 0x04002F4E RID: 12110
		private const int xIchGBDQHwhjFlWUavlohLsTZsIi = 35;

		// Token: 0x04002F4F RID: 12111
		private const int GrRaNdqLiiJcNfijgTcIkTQjmTML = 5;

		// Token: 0x04002F50 RID: 12112
		private const int dpXUuocGniIHAmSIfzZRCUeJGQqR = 6;

		// Token: 0x04002F51 RID: 12113
		private const int HIgquBICuceEfjerFTDZelFIDZXR = 7;

		// Token: 0x04002F52 RID: 12114
		private const int nqByAJJDWepCKzCoQbSEEcqCHbZWA = 10;

		// Token: 0x04002F53 RID: 12115
		private const int vPqBBRwHkWAYMDCbZjusdUbAnLPzb = 30;

		// Token: 0x04002F54 RID: 12116
		private const int IyUvHXQcSjtIAezdHGhnQHPhEWRQ = 27;

		// Token: 0x04002F55 RID: 12117
		private const byte fkAWwyIOHIVLNkLRBPuJLacoAIkn = 200;

		// Token: 0x04002F56 RID: 12118
		private const byte JtJLxFktldqzoRYhYPXsNJdfsMwD = 53;

		// Token: 0x04002F57 RID: 12119
		private const byte ijLhbLLmuiSKesTRaFgwkvrbjHDU = 255;

		// Token: 0x04002F58 RID: 12120
		private const byte fqJGcjfSpbYcljAYhiJddLKdHqJP = 0;

		// Token: 0x04002F59 RID: 12121
		private const bool NguVRxENyJqcmPocePBANeJluter = true;

		// Token: 0x04002F5A RID: 12122
		private const int rVSHxIxfWiipPmnbgBbjicKQAvnz = 60;

		// Token: 0x04002F5B RID: 12123
		private const int YTnOHKliKTIcTFCDKeAKaeheigCFc = 60;

		// Token: 0x04002F5C RID: 12124
		private const int ObrzRuZXQBCMxQmjphmAbwAXmtbfA = 187500;

		// Token: 0x04002F5D RID: 12125
		private const float LhBRYjgQKCMvwxraTBuuRzASHhyy = 8192f;

		// Token: 0x04002F5E RID: 12126
		private const float lYXcjLSqmXHcTaYMPqlPdbAvLxQP = 0.0010652969f;

		// Token: 0x04002F5F RID: 12127
		private const float tgfJUEBPocgnbEnbrbetTsbhpTqaA = 0.06103702f;

		// Token: 0x04002F60 RID: 12128
		private const bool gTkVgcnKATtFNGOcYTrdgunHSXTV = true;

		// Token: 0x04002F61 RID: 12129
		private const bool CxJkaNUOCEQAOjfChQmZGDrbkuko = true;

		// Token: 0x04002F62 RID: 12130
		private const bool kVCjOtuZLeSqtlxydpEUDKYbHaSG = true;

		// Token: 0x04002F63 RID: 12131
		private const bool aKteBJhYnGNgBMacYkFcurZrkZArA = true;

		// Token: 0x04002F64 RID: 12132
		private const float MEimZavVCqpppIecAWQTqMeRINRAA = 4096f;

		// Token: 0x04002F65 RID: 12133
		private const float faeiUuVSerfnSAGtwfbsZyjNIRLKA = 16384f;

		// Token: 0x04002F66 RID: 12134
		private const float itfpMgEgbrztlloaqHWJcbXvlOQrA = 16777216f;

		// Token: 0x04002F67 RID: 12135
		private const float dacEBIBnkRlURWGKsEabavdTISqEA = 268435460f;

		// Token: 0x04002F68 RID: 12136
		private const float BFYubHIvrXPxHDSKLGnRihQyNrrX = 0.01999998f;

		// Token: 0x04002F69 RID: 12137
		private const float SEIehQYipHeFuLSykhKWMoDucjkf = 8192f;

		// Token: 0x04002F6A RID: 12138
		private const float JDzhbfdplLPIBcjNFjWUlokNtcIob = 0.98f;

		// Token: 0x04002F6B RID: 12139
		private const float WIWCORUWQXdgwjTEPeIiAWbPCSaL = 45f;

		// Token: 0x04002F6C RID: 12140
		private const float tGykdlwvEbvWaREPPBhbarcHFMmhb = 20f;

		// Token: 0x04002F6D RID: 12141
		private readonly HIDDeviceDriver.IHIDDevice iuzhZXVciVCdTYFgjQLFpFFhNilq;

		// Token: 0x04002F6E RID: 12142
		private readonly HIDDeviceDriver.HIDProperties XUhdQQyVbUkxgURHXODvbNskDGgK;

		// Token: 0x04002F6F RID: 12143
		private readonly bool JxoscOuSZBRZwaBrMCwPpZzAFRJQ;

		// Token: 0x04002F70 RID: 12144
		private readonly iregGygLtpZBitDqAAhPTKPmXKsu HGPHeNWkGetGfhkdghutGdLBspMW;

		// Token: 0x04002F71 RID: 12145
		private readonly int CcHNCeQsYBRtPsjdylVqFiNQgfnd;

		// Token: 0x04002F72 RID: 12146
		private readonly int EwpcKfIIEMEotAcIgrNMABwLewlZ;

		// Token: 0x04002F73 RID: 12147
		private readonly bool OLrYabICqzUHhNHiMImPlyaKbTOC;

		// Token: 0x04002F74 RID: 12148
		private readonly byte ViznfBNpFSednhPHlqeleuZFCfYMc;

		// Token: 0x04002F75 RID: 12149
		private readonly int NaKHKMaMMDgOmznapIgtzKDRuRxB;

		// Token: 0x04002F76 RID: 12150
		private readonly int BHHJTAhkZEHUGogFgmNcEiLzgJteA;

		// Token: 0x04002F77 RID: 12151
		private readonly int SeporfvdATyofYbbVGToQSpLbHSgA;

		// Token: 0x04002F78 RID: 12152
		private readonly int sJwPEawrYRgvqPwXBfGXRJFupewk;

		// Token: 0x04002F79 RID: 12153
		private readonly NativeBuffer zUAjwYyBztAZZkoXXqqoxqMuaUUp;

		// Token: 0x04002F7A RID: 12154
		private readonly NativeBuffer eZzbmajcLAtAnwXkPOduLbglPAHFb;

		// Token: 0x04002F7B RID: 12155
		private readonly YiAVkYfVaWwdVWmgPHVsvhMHnzrB nyanlHpXCMYyVICbSYEGOwBJyjOA;

		// Token: 0x04002F7C RID: 12156
		private readonly byte[] aDVbsybfZuBuOvKTHaKgavEfZRbo = new byte[] { 162 };

		// Token: 0x04002F7D RID: 12157
		private bool qdXSzsdfOcOpmffLvuoIwFYQoLkB;

		// Token: 0x04002F7E RID: 12158
		private bool qdxYMdadwsFXbdLxCveBqeSqzOpSA;

		// Token: 0x04002F7F RID: 12159
		private double BcxGeJbxSNXhAkALZcjbJtqKFDMgB;

		// Token: 0x04002F80 RID: 12160
		private byte bAAgAhGEHAKBqCurddUBtQXPbIVIB;

		// Token: 0x04002F81 RID: 12161
		private Quaternion IApCnCUFLmEfeuXsqYZpgiplBhVx = Quaternion.identity;

		// Token: 0x04002F82 RID: 12162
		private ushort tNviAnpMxnAUtcuFqDWBivgtOUcI;

		// Token: 0x04002F83 RID: 12163
		private float UJEOhnXTHiONyIENJWWzuQQXDcxD;

		// Token: 0x04002F84 RID: 12164
		private double CeKmgzDfouyNGYwbwffOyQDrRqvc;

		// Token: 0x04002F85 RID: 12165
		private float hHiasbluqrfQVGAzfAVrxhxbvAix;

		// Token: 0x04002F86 RID: 12166
		private bool vdcNMFbTomdhISIByJBwJaFYInPEA;

		// Token: 0x04002F87 RID: 12167
		private bool pEOpnSbmHbCALkPpNZEnqnVzBjBJ;

		// Token: 0x04002F88 RID: 12168
		private bool cTGKHciJBPiVCOSZaDQrOEAWQugp;

		// Token: 0x04002F89 RID: 12169
		private bool PWhFRVjeEqOZrDAyKQkgRnrimNQc;

		// Token: 0x04002F8A RID: 12170
		private byte RpIgIeWULCidRDVDuWVoqMyTallHb;

		// Token: 0x04002F8B RID: 12171
		private byte mPvsTpeXbkToSFdGcuQvWERRlLfD;

		// Token: 0x04002F8C RID: 12172
		private Quaternion MLuZxZZjEhTJRhnUfAsBeYYQylQC = Quaternion.identity;

		// Token: 0x04002F8D RID: 12173
		private Quaternion PKCVqYYnQOCUIeSEVuIssRoCPZJq = Quaternion.identity;

		// Token: 0x04002F8E RID: 12174
		private bool PQLoPKnjblWDNeiyuCMeDgBRAPCfA;

		// Token: 0x04002F8F RID: 12175
		private int OTFXszHjvZhLIBlRvEPnJcyMqvWCA;

		// Token: 0x04002F90 RID: 12176
		private int[] MXhWiNbxjlcVpknkdDsbQaXXSfcf = new int[2];

		// Token: 0x04002F91 RID: 12177
		private int[] jmYgNpTcfdxHDtaeGCYIdWvPjAjcA = new int[2];

		// Token: 0x020002C5 RID: 709
		private enum BUsosPjmkyytrrbTeAnvJgckltAh
		{
			// Token: 0x04002F93 RID: 12179
			X,
			// Token: 0x04002F94 RID: 12180
			Y,
			// Token: 0x04002F95 RID: 12181
			Z
		}

		// Token: 0x020002C6 RID: 710
		private enum LaZiStZuAvpDqNoLMTNNIvXIQPPN
		{
			// Token: 0x04002F97 RID: 12183
			None,
			// Token: 0x04002F98 RID: 12184
			XZ,
			// Token: 0x04002F99 RID: 12185
			Y
		}

		// Token: 0x020002C7 RID: 711
		private static class PZhkEEusgxzeLpJqiDzNomwlFpAM
		{
			// Token: 0x06001504 RID: 5380 RVA: 0x0000D6D7 File Offset: 0x0000B8D7
			public unsafe static uint fleZuBNzLSTTFEahbxyIDOpcdsiX(byte* A_0, int A_1, uint A_2)
			{
				return ~DualShock4Driver.PZhkEEusgxzeLpJqiDzNomwlFpAM.mfMbzoSqCEnvfLLtTtOppkVCVHBT(DualShock4Driver.PZhkEEusgxzeLpJqiDzNomwlFpAM.mfMbzoSqCEnvfLLtTtOppkVCVHBT(uint.MaxValue, (byte*)(&A_2), 1, 3988292384U), A_0, A_1, 3988292384U);
			}

			// Token: 0x06001505 RID: 5381 RVA: 0x0000D6F5 File Offset: 0x0000B8F5
			public unsafe static uint fleZuBNzLSTTFEahbxyIDOpcdsiX(uint A_0, byte* A_1, int A_2)
			{
				return DualShock4Driver.PZhkEEusgxzeLpJqiDzNomwlFpAM.mfMbzoSqCEnvfLLtTtOppkVCVHBT(A_0, A_1, A_2, 3988292384U);
			}

			// Token: 0x06001506 RID: 5382 RVA: 0x0003D624 File Offset: 0x0003B824
			private unsafe static uint mfMbzoSqCEnvfLLtTtOppkVCVHBT(uint A_0, byte* A_1, int A_2, uint A_3)
			{
				for (int i = 0; i < A_2; i++)
				{
					A_0 ^= (uint)A_1[i];
					for (int j = 0; j < 8; j++)
					{
						A_0 = (A_0 >> 1) ^ (((A_0 & 1U) != 0U) ? A_3 : 0U);
					}
				}
				return A_0;
			}

			// Token: 0x04002F9A RID: 12186
			private const uint bwbohAudVocAXhTUkrVftcQcmVhP = 3988292384U;
		}
	}
}
