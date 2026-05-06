using System;
using System.Collections.Generic;

namespace Rewired
{
	// Token: 0x02000006 RID: 6
	public struct InputActionEventData
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000111A5 File Offset: 0x0000F3A5
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000111AD File Offset: 0x0000F3AD
		public InputActionEventType eventType
		{
			get
			{
				return this.wtEWigZXfpDFIQDTXRljZCMfeoVb;
			}
			internal set
			{
				this.wtEWigZXfpDFIQDTXRljZCMfeoVb = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000111B6 File Offset: 0x0000F3B6
		public Player player
		{
			get
			{
				if (!ReInput.isReady)
				{
					return null;
				}
				return ReInput.players.GetPlayer(this.playerId);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000111D1 File Offset: 0x0000F3D1
		public string actionName
		{
			get
			{
				if (!ReInput.isReady)
				{
					return string.Empty;
				}
				return ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.DnpnlQeETKPlXpmLGXkIHYrxDjKM(this.actionId).name;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000111F5 File Offset: 0x0000F3F5
		public string actionDescriptiveName
		{
			get
			{
				if (!ReInput.isReady)
				{
					return string.Empty;
				}
				return ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.DnpnlQeETKPlXpmLGXkIHYrxDjKM(this.actionId).descriptiveName;
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00011219 File Offset: 0x0000F419
		public float GetAxis()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.AOoRHvAtxDrZUOawYzhgfxUGtzLi();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00011226 File Offset: 0x0000F426
		public float GetAxisPrev()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.wYkkeewFhKqPTfknZryzsRxAGvHC();
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00011233 File Offset: 0x0000F433
		public float GetAxisDelta()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.MeicTXoJqVNFNzedPcjXjMqbAgTd();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00011240 File Offset: 0x0000F440
		public double GetAxisTimeActive()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.DrwGuHlAUombKIhVklIPJmEjFoQC();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0001124D File Offset: 0x0000F44D
		public double GetAxisTimeInactive()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.JOMninkhsxdwkXlqSDOKbFCWxEjUA();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0001125A File Offset: 0x0000F45A
		public float GetAxisRaw()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.HDUVcQnAqxLjyZLnhIeWjqZFcbBmA();
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00011267 File Offset: 0x0000F467
		public float GetAxisRawDelta()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.vnrVWFAQDwSMyWOqLcPqhnDIrYQvA();
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00011274 File Offset: 0x0000F474
		public float GetAxisRawPrev()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.GDnMjhbXSmlQqBJIhCZmcKhFuMhcA();
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00011281 File Offset: 0x0000F481
		public double GetAxisRawTimeActive()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.KsCDfbOiqylUNRWnKwApfpidqlei();
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0001128E File Offset: 0x0000F48E
		public double GetAxisRawTimeInactive()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.WPqoWkMRTsiRLVjoCuuNrBTbyNQW();
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0001129B File Offset: 0x0000F49B
		public AxisCoordinateMode GetAxisCoordinateMode()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.EKSsfROLguDRDUmafjUTroWmsgxU();
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000112A8 File Offset: 0x0000F4A8
		public AxisCoordinateMode GetAxisCoordinateModePrev()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.ajUztPqjIaQcRauVmouMIifRovaL();
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000112B5 File Offset: 0x0000F4B5
		public AxisCoordinateMode GetAxisRawCoordinateMode()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.zQcBETGSCMZAveHLRdUneQCEQfLEc();
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000112C2 File Offset: 0x0000F4C2
		public AxisCoordinateMode GetAxisRawCoordinateModePrev()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.WZyvPMOWpXTIGVgAHStpyLHsmVYt();
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000112CF File Offset: 0x0000F4CF
		public bool GetButton()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.JYmwhgxlSjlKPbMsEQpymLWRbnxJ();
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000112DC File Offset: 0x0000F4DC
		public bool GetButtonPrev()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.BgnjuXqmnVvyAKHsfvYDJZOaVlKC();
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000112E9 File Offset: 0x0000F4E9
		public bool GetButtonDown()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.QPXYQMTUZxAqmJSZFrkGuPimduWG();
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000112F6 File Offset: 0x0000F4F6
		public bool GetButtonUp()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.wvZASSfHxtfQjeUplRKNTQBafDQj();
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00011303 File Offset: 0x0000F503
		public bool GetButtonSinglePressHold()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.IQuofRSljRorDzLGKhZWdaBgTDCPA();
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00011310 File Offset: 0x0000F510
		public bool GetButtonSinglePressDown()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.NIKXMcerwGLOyYnzsylvJOUpMDPS();
		}

		// Token: 0x06000027 RID: 39 RVA: 0x0001131D File Offset: 0x0000F51D
		public bool GetButtonSinglePressUp()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.QEijzJxGMsbDVacYfDRklBMzIJxZA();
		}

		// Token: 0x06000028 RID: 40 RVA: 0x0001132A File Offset: 0x0000F52A
		public bool GetButtonDoublePressDown()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.qzMeMpfzhBMhLjoTwTztkFinHGWeA();
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00011337 File Offset: 0x0000F537
		public bool GetButtonDoublePressDown(float speed)
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.qzMeMpfzhBMhLjoTwTztkFinHGWeA(speed);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00011345 File Offset: 0x0000F545
		public bool GetButtonDoublePressHold()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.IKsCSeaRMdLSkvbkqSCoWlLKjbCQ();
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00011352 File Offset: 0x0000F552
		public bool GetButtonDoublePressHold(float speed)
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.IKsCSeaRMdLSkvbkqSCoWlLKjbCQ(speed);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00011360 File Offset: 0x0000F560
		public bool GetButtonDoublePressUp()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.hqOZkinpDjgwtHJJiGaPRvDjKUep();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0001136D File Offset: 0x0000F56D
		public bool GetButtonDoublePressUp(float speed)
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.hqOZkinpDjgwtHJJiGaPRvDjKUep(speed);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x0001137B File Offset: 0x0000F57B
		public bool GetButtonTimedPress(float time)
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.CbmqqWAHdbKISmJuddOauabpwBiu(time, 0f);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0001138E File Offset: 0x0000F58E
		public bool GetButtonTimedPress(float time, float expireIn)
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.CbmqqWAHdbKISmJuddOauabpwBiu(time, expireIn);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0001139D File Offset: 0x0000F59D
		public bool GetButtonTimedPressDown(float time)
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.OUKkvfExPyLxXWvHeCHObpOGmaXy(time);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000113AB File Offset: 0x0000F5AB
		public bool GetButtonTimedPressUp(float time)
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.FsDvExluBzUYOzQNWcGZEUdSsadK(time, 0f);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000113BE File Offset: 0x0000F5BE
		public bool GetButtonTimedPressUp(float time, float expireIn)
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.FsDvExluBzUYOzQNWcGZEUdSsadK(time, expireIn);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000113CD File Offset: 0x0000F5CD
		public bool GetButtonShortPress()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.TGoGUAiTdurlSIJAKfoczQyKrRcgB();
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000113DA File Offset: 0x0000F5DA
		public bool GetButtonShortPressDown()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.GFmCjWarsjDRgJgoRNIpqZoYZbmgA();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000113E7 File Offset: 0x0000F5E7
		public bool GetButtonShortPressUp()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.yNGgjkrwAdhAmFnYukObAljdwBOJB();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000113F4 File Offset: 0x0000F5F4
		public bool GetButtonLongPress()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.NqleGXiucIogTCTCjUJQCSgCUzNwB();
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00011401 File Offset: 0x0000F601
		public bool GetButtonLongPressDown()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.YVfiJoMHTnbeSKWNpopVgFAmImZeb();
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0001140E File Offset: 0x0000F60E
		public bool GetButtonLongPressUp()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.QquEhLCkBbeVawwERQSBnmRZixqsA();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x0001141B File Offset: 0x0000F61B
		public bool GetButtonRepeating()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.dQybRgTirzLpspuEjFnZflxMarCKA();
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00011428 File Offset: 0x0000F628
		public double GetButtonTimePressed()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.uWpTsUqIAdnSYmcnJRWLBnywPNHx();
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00011435 File Offset: 0x0000F635
		public double GetButtonTimeUnpressed()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.OUcJwrKYegsVUIWaquYWBYqYDNsd();
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00011442 File Offset: 0x0000F642
		public bool GetNegativeButton()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.mSYaCBXxrxcmCpuUVXrnmsIEBwYH();
		}

		// Token: 0x0600003D RID: 61 RVA: 0x0001144F File Offset: 0x0000F64F
		public bool GetNegativeButtonPrev()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.vhcdnwdpZeqPGHfXJDlbpHrmrUkj();
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0001145C File Offset: 0x0000F65C
		public bool GetNegativeButtonDown()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.yUwAFVHVaxyGWcbVslevtEvPLOZcA();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00011469 File Offset: 0x0000F669
		public bool GetNegativeButtonUp()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.lRDMvuIThLAXmeslsfRMKYLRaGAj();
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00011476 File Offset: 0x0000F676
		public bool GetNegativeButtonSinglePressHold()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.gaRDavqWyhpuhZVNVnyqGrYhbQYq();
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00011483 File Offset: 0x0000F683
		public bool GetNegativeButtonSinglePressDown()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.bAelivlpKnlYhGQpESsLcIklZXHA();
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00011490 File Offset: 0x0000F690
		public bool GetNegativeButtonSinglePressUp()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.PlbCLWZVyuKSQHSaWROjnCPFeHWQ();
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0001149D File Offset: 0x0000F69D
		public bool GetNegativeButtonDoublePressDown()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.qCpLSBjwmvtIplpzCtLFBMdiKMMb();
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000114AA File Offset: 0x0000F6AA
		public bool GetNegativeButtonDoublePressDown(float speed)
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.qCpLSBjwmvtIplpzCtLFBMdiKMMb(speed);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000114B8 File Offset: 0x0000F6B8
		public bool GetNegativeButtonDoublePressHold()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.axpimzQBBpWlXsHqUufCXPUqBrhI();
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000114C5 File Offset: 0x0000F6C5
		public bool GetNegativeButtonDoublePressHold(float speed)
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.axpimzQBBpWlXsHqUufCXPUqBrhI(speed);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000114D3 File Offset: 0x0000F6D3
		public bool GetNegativeButtonDoublePressUp()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.GARCpCVVDkRWUzwykupDQPvkMogx();
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000114E0 File Offset: 0x0000F6E0
		public bool GetNegativeButtonDoublePressUp(float speed)
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.GARCpCVVDkRWUzwykupDQPvkMogx(speed);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000114EE File Offset: 0x0000F6EE
		public bool GetNegativeButtonTimedPress(float time)
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.ZWkgAjIzeleWHXopVJPFjrNisJXib(time, 0f);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00011501 File Offset: 0x0000F701
		public bool GetNegativeButtonTimedPress(float time, float expireIn)
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.ZWkgAjIzeleWHXopVJPFjrNisJXib(time, expireIn);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00011510 File Offset: 0x0000F710
		public bool GetNegativeButtonTimedPressDown(float time)
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.idobOaDIapqzkejoTvChFBiATXYxA(time);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x0001151E File Offset: 0x0000F71E
		public bool GetNegativeButtonTimedPressUp(float time)
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.zfeUUwsNdAjJGDftsosnfNWjByylc(time, 0f);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00011531 File Offset: 0x0000F731
		public bool GetNegativeButtonTimedPressUp(float time, float expireIn)
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.zfeUUwsNdAjJGDftsosnfNWjByylc(time, expireIn);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00011540 File Offset: 0x0000F740
		public bool GetNegativeButtonShortPress()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.lbTHqdFtzZexwlYmmXOpaXwAyaSJ();
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0001154D File Offset: 0x0000F74D
		public bool GetNegativeButtonShortPressDown()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.YwBHhlCpfbEVhadRWjhqTLeOoHyS();
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0001155A File Offset: 0x0000F75A
		public bool GetNegativeButtonShortPressUp()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.ZEuimQXLwTRLXqlCkiBLhqVRVvFT();
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00011567 File Offset: 0x0000F767
		public bool GetNegativeButtonLongPress()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.UwvLjuwJpTdvLFEGXwtnCJNKSrsz();
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00011574 File Offset: 0x0000F774
		public bool GetNegativeButtonLongPressDown()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.ZzXalBfuudvlJGudicYXVdSebycgb();
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00011581 File Offset: 0x0000F781
		public bool GetNegativeButtonLongPressUp()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.RDMccIxVSjdjnCqlhzbtIsPfVYcgA();
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0001158E File Offset: 0x0000F78E
		public bool GetNegativeButtonRepeating()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.zkiUJLBGdUirnIZZWqPMLEytWvIh();
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0001159B File Offset: 0x0000F79B
		public double GetNegativeButtonTimePressed()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.BYrgjbjUBypkvDFQEQuURAArTJiY();
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000115A8 File Offset: 0x0000F7A8
		public double GetNegativeButtonTimeUnpressed()
		{
			return this.cEUMEWweshfFYTcGdMMXOBalJYhU.NiOYyiWplNllxaoZXFElVwtWbUdfA();
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00036ECC File Offset: 0x000350CC
		public IList<InputActionSourceData> GetCurrentInputSources()
		{
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.playerId, this.actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return null;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.apcQyEBpaPIYTZvOHQSsjcmdJsaO();
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00036EFC File Offset: 0x000350FC
		public bool IsCurrentInputSource(ControllerType controllerType)
		{
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.playerId, this.actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.MbPBmxshHCOSUgiZEhJSYZHigtyg(controllerType);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00036F30 File Offset: 0x00035130
		public bool IsCurrentInputSource(ControllerType controllerType, int controllerId)
		{
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.playerId, this.actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.MbPBmxshHCOSUgiZEhJSYZHigtyg(controllerType, controllerId);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00036F64 File Offset: 0x00035164
		public bool IsCurrentInputSource(Controller controller)
		{
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.playerId, this.actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.MbPBmxshHCOSUgiZEhJSYZHigtyg(controller);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000115B5 File Offset: 0x0000F7B5
		internal InputActionEventData(HHUgoGscljksMCrhxeFKtowFweVp A_1, int A_2, int A_3, UpdateLoopType A_4)
		{
			this.wtEWigZXfpDFIQDTXRljZCMfeoVb = InputActionEventType.Update;
			this.cEUMEWweshfFYTcGdMMXOBalJYhU = A_1;
			this.playerId = A_2;
			this.actionId = A_3;
			this.updateLoop = A_4;
		}

		// Token: 0x0400000A RID: 10
		private HHUgoGscljksMCrhxeFKtowFweVp cEUMEWweshfFYTcGdMMXOBalJYhU;

		// Token: 0x0400000B RID: 11
		private InputActionEventType wtEWigZXfpDFIQDTXRljZCMfeoVb;

		// Token: 0x0400000C RID: 12
		public readonly int playerId;

		// Token: 0x0400000D RID: 13
		public readonly int actionId;

		// Token: 0x0400000E RID: 14
		public readonly UpdateLoopType updateLoop;
	}
}
