using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using Rewired.Data.Mapping;
using Rewired.Utils;
using Rewired.Utils.Classes;
using Rewired.Utils.Classes.Data;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000155 RID: 341
	public sealed class Player
	{
		// Token: 0x06000E10 RID: 3600 RVA: 0x0005EA48 File Offset: 0x0005CC48
		internal Player(bool A_1, int A_2, string A_3, string A_4, bbMuRPYWjKCvjepVeNbEOzLQMFvp A_5, ControllerMapLayoutManager.nOtansuTQNETpiIAFLyWZtWaFGBxA A_6, ControllerMapEnabler.lrBwLqLFedzNwAsPkFqzHmQVXoDp A_7)
		{
			this.OcnysghRihpDydDkaBLpxIUDEMFT = A_1;
			this.HmgGGbdglhzdnCdelKEWIQOfpoRbc = A_2;
			this.cThpMIMwABeOIHYQbsAbNnnwbFLm = A_3;
			this.PEBYIXZJulpokZFGuMcysqtwEhnG = A_4;
			this.TJBlqEMqdAobgIXGnGqmmgxkkdye = ReInput.id;
			this.controllers = new Player.ControllerHelper(this, A_5, A_6, A_7);
			this.iFDPSaVVHLvQoHkzYcSBiwchugxOA = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs;
			this.ghcFXaeluEzFoqotslqiBdlfTausB();
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x0001BBAC File Offset: 0x00019DAC
		// (set) Token: 0x06000E12 RID: 3602 RVA: 0x0001BBCF File Offset: 0x00019DCF
		public int id
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return -1;
				}
				return this.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
			}
			internal set
			{
				this.HmgGGbdglhzdnCdelKEWIQOfpoRbc = value;
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x0001BBD8 File Offset: 0x00019DD8
		// (set) Token: 0x06000E14 RID: 3604 RVA: 0x0001BBFF File Offset: 0x00019DFF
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
			internal set
			{
				this.cThpMIMwABeOIHYQbsAbNnnwbFLm = value;
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000E15 RID: 3605 RVA: 0x0001BC08 File Offset: 0x00019E08
		// (set) Token: 0x06000E16 RID: 3606 RVA: 0x0001BC2F File Offset: 0x00019E2F
		public string descriptiveName
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return string.Empty;
				}
				return this.PEBYIXZJulpokZFGuMcysqtwEhnG;
			}
			internal set
			{
				this.PEBYIXZJulpokZFGuMcysqtwEhnG = value;
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000E17 RID: 3607 RVA: 0x0001BC38 File Offset: 0x00019E38
		// (set) Token: 0x06000E18 RID: 3608 RVA: 0x0001BC5B File Offset: 0x00019E5B
		public bool isPlaying
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return false;
				}
				return this.hqoBYGKcHPgrbArRsAAsnAFllbcW;
			}
			set
			{
				this.hqoBYGKcHPgrbArRsAAsnAFllbcW = value;
			}
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x0005EAA8 File Offset: 0x0005CCA8
		public PlayerSaveData GetSaveData(bool userAssignableMapsOnly)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return default(PlayerSaveData);
			}
			return new PlayerSaveData(this.controllers.maps.GetAllMapSaveData<JoystickMapSaveData>(userAssignableMapsOnly), this.controllers.maps.GetAllMapSaveData<KeyboardMapSaveData>(userAssignableMapsOnly), this.controllers.maps.GetAllMapSaveData<MouseMapSaveData>(userAssignableMapsOnly), this.controllers.maps.GetAllMapSaveData<CustomControllerMapSaveData>(userAssignableMapsOnly), ReInput.mapping.GetInputBehaviors(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc));
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x0005EB34 File Offset: 0x0005CD34
		public bool GetButton(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.JYmwhgxlSjlKPbMsEQpymLWRbnxJ();
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x0005EB7C File Offset: 0x0005CD7C
		public bool GetButton(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.JYmwhgxlSjlKPbMsEQpymLWRbnxJ();
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0005EBC4 File Offset: 0x0005CDC4
		public bool GetButtonDown(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.QPXYQMTUZxAqmJSZFrkGuPimduWG();
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0005EC0C File Offset: 0x0005CE0C
		public bool GetButtonDown(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.QPXYQMTUZxAqmJSZFrkGuPimduWG();
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0005EC54 File Offset: 0x0005CE54
		public bool GetButtonUp(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.wvZASSfHxtfQjeUplRKNTQBafDQj();
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0005EC9C File Offset: 0x0005CE9C
		public bool GetButtonUp(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.wvZASSfHxtfQjeUplRKNTQBafDQj();
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x0005ECE4 File Offset: 0x0005CEE4
		public bool GetButtonPrev(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.BgnjuXqmnVvyAKHsfvYDJZOaVlKC();
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0005ED2C File Offset: 0x0005CF2C
		public bool GetButtonPrev(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.BgnjuXqmnVvyAKHsfvYDJZOaVlKC();
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x0005ED74 File Offset: 0x0005CF74
		public bool GetButtonSinglePressHold(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.IQuofRSljRorDzLGKhZWdaBgTDCPA();
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x0005EDBC File Offset: 0x0005CFBC
		public bool GetButtonSinglePressHold(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.IQuofRSljRorDzLGKhZWdaBgTDCPA();
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x0005EE04 File Offset: 0x0005D004
		public bool GetButtonSinglePressDown(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.NIKXMcerwGLOyYnzsylvJOUpMDPS();
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x0005EE4C File Offset: 0x0005D04C
		public bool GetButtonSinglePressDown(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.NIKXMcerwGLOyYnzsylvJOUpMDPS();
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x0005EE94 File Offset: 0x0005D094
		public bool GetButtonSinglePressUp(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.QEijzJxGMsbDVacYfDRklBMzIJxZA();
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x0005EEDC File Offset: 0x0005D0DC
		public bool GetButtonSinglePressUp(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.QEijzJxGMsbDVacYfDRklBMzIJxZA();
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0005EF24 File Offset: 0x0005D124
		public bool GetButtonDoublePressHold(string actionName, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.IKsCSeaRMdLSkvbkqSCoWlLKjbCQ(speed);
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x0005EF6C File Offset: 0x0005D16C
		public bool GetButtonDoublePressHold(int actionId, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.IKsCSeaRMdLSkvbkqSCoWlLKjbCQ(speed);
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0001BC64 File Offset: 0x00019E64
		public bool GetButtonDoublePressHold(string actionName)
		{
			return this.GetButtonDoublePressHold(actionName, 0f);
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x0001BC72 File Offset: 0x00019E72
		public bool GetButtonDoublePressHold(int actionId)
		{
			return this.GetButtonDoublePressHold(actionId, 0f);
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x0005EFB4 File Offset: 0x0005D1B4
		public bool GetButtonDoublePressDown(string actionName, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.qzMeMpfzhBMhLjoTwTztkFinHGWeA(speed);
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x0005EFFC File Offset: 0x0005D1FC
		public bool GetButtonDoublePressDown(int actionId, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.qzMeMpfzhBMhLjoTwTztkFinHGWeA(speed);
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x0001BC80 File Offset: 0x00019E80
		public bool GetButtonDoublePressDown(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return this.GetButtonDoublePressDown(actionName, 0f);
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x0001BCA9 File Offset: 0x00019EA9
		public bool GetButtonDoublePressDown(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return this.GetButtonDoublePressDown(actionId, 0f);
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x0005F044 File Offset: 0x0005D244
		public bool GetButtonDoublePressUp(string actionName, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.hqOZkinpDjgwtHJJiGaPRvDjKUep(speed);
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x0005F08C File Offset: 0x0005D28C
		public bool GetButtonDoublePressUp(int actionId, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.hqOZkinpDjgwtHJJiGaPRvDjKUep(speed);
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0001BCD2 File Offset: 0x00019ED2
		public bool GetButtonDoublePressUp(string actionName)
		{
			return this.GetButtonDoublePressUp(actionName, 0f);
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x0001BCE0 File Offset: 0x00019EE0
		public bool GetButtonDoublePressUp(int actionId)
		{
			return this.GetButtonDoublePressUp(actionId, 0f);
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x0005F0D4 File Offset: 0x0005D2D4
		public bool GetButtonTimedPress(string actionName, float time)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.CbmqqWAHdbKISmJuddOauabpwBiu(time, 0f);
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x0005F124 File Offset: 0x0005D324
		public bool GetButtonTimedPress(int actionId, float time)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.CbmqqWAHdbKISmJuddOauabpwBiu(time, 0f);
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x0005F174 File Offset: 0x0005D374
		public bool GetButtonTimedPress(string actionName, float time, float expireIn)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.CbmqqWAHdbKISmJuddOauabpwBiu(time, expireIn);
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x0005F1C0 File Offset: 0x0005D3C0
		public bool GetButtonTimedPress(int actionId, float time, float expireIn)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.CbmqqWAHdbKISmJuddOauabpwBiu(time, expireIn);
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x0005F20C File Offset: 0x0005D40C
		public bool GetButtonTimedPressDown(string actionName, float time)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.OUKkvfExPyLxXWvHeCHObpOGmaXy(time);
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x0005F254 File Offset: 0x0005D454
		public bool GetButtonTimedPressDown(int actionId, float time)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.OUKkvfExPyLxXWvHeCHObpOGmaXy(time);
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x0005F29C File Offset: 0x0005D49C
		public bool GetButtonTimedPressUp(string actionName, float time)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.FsDvExluBzUYOzQNWcGZEUdSsadK(time, 0f);
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x0005F2EC File Offset: 0x0005D4EC
		public bool GetButtonTimedPressUp(int actionId, float time)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.FsDvExluBzUYOzQNWcGZEUdSsadK(time, 0f);
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x0005F33C File Offset: 0x0005D53C
		public bool GetButtonTimedPressUp(string actionName, float time, float expireIn)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.FsDvExluBzUYOzQNWcGZEUdSsadK(time, expireIn);
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x0005F388 File Offset: 0x0005D588
		public bool GetButtonTimedPressUp(int actionId, float time, float expireIn)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.FsDvExluBzUYOzQNWcGZEUdSsadK(time, expireIn);
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x0005F3D4 File Offset: 0x0005D5D4
		public bool GetButtonShortPress(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.TGoGUAiTdurlSIJAKfoczQyKrRcgB();
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x0005F41C File Offset: 0x0005D61C
		public bool GetButtonShortPress(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.TGoGUAiTdurlSIJAKfoczQyKrRcgB();
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x0005F464 File Offset: 0x0005D664
		public bool GetButtonShortPressDown(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.GFmCjWarsjDRgJgoRNIpqZoYZbmgA();
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x0005F4AC File Offset: 0x0005D6AC
		public bool GetButtonShortPressDown(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.GFmCjWarsjDRgJgoRNIpqZoYZbmgA();
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x0005F4F4 File Offset: 0x0005D6F4
		public bool GetButtonShortPressUp(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.yNGgjkrwAdhAmFnYukObAljdwBOJB();
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x0005F53C File Offset: 0x0005D73C
		public bool GetButtonShortPressUp(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.yNGgjkrwAdhAmFnYukObAljdwBOJB();
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x0005F584 File Offset: 0x0005D784
		public bool GetButtonLongPress(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.NqleGXiucIogTCTCjUJQCSgCUzNwB();
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x0005F5CC File Offset: 0x0005D7CC
		public bool GetButtonLongPress(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.NqleGXiucIogTCTCjUJQCSgCUzNwB();
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x0005F614 File Offset: 0x0005D814
		public bool GetButtonLongPressDown(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.YVfiJoMHTnbeSKWNpopVgFAmImZeb();
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x0005F65C File Offset: 0x0005D85C
		public bool GetButtonLongPressDown(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.YVfiJoMHTnbeSKWNpopVgFAmImZeb();
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x0005F6A4 File Offset: 0x0005D8A4
		public bool GetButtonLongPressUp(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.QquEhLCkBbeVawwERQSBnmRZixqsA();
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x0005F6EC File Offset: 0x0005D8EC
		public bool GetButtonLongPressUp(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.QquEhLCkBbeVawwERQSBnmRZixqsA();
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x0005F734 File Offset: 0x0005D934
		public bool GetButtonRepeating(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.dQybRgTirzLpspuEjFnZflxMarCKA();
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x0005F77C File Offset: 0x0005D97C
		public bool GetButtonRepeating(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.dQybRgTirzLpspuEjFnZflxMarCKA();
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x0001BCEE File Offset: 0x00019EEE
		public bool GetAnyButton()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.ZDoTLxYJpsXYkZFajDaTrbphBams(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc);
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x0001BD1C File Offset: 0x00019F1C
		public bool GetAnyButtonDown()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.NIBeAkKiiYcFuXGsipHiVKwqzBDM(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc);
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x0001BD4A File Offset: 0x00019F4A
		public bool GetAnyButtonUp()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.ExAXJoErFaUwpuCpVHlNaUDkilBUA(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc);
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x0001BD78 File Offset: 0x00019F78
		public bool GetAnyButtonPrev()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.ZGbDiMcdcmGgAsacgeXNFtKwLjHmA(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc);
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x0005F7C4 File Offset: 0x0005D9C4
		public double GetButtonTimePressed(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0.0;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.uWpTsUqIAdnSYmcnJRWLBnywPNHx();
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x0005F81C File Offset: 0x0005DA1C
		public double GetButtonTimePressed(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0.0;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.uWpTsUqIAdnSYmcnJRWLBnywPNHx();
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x0005F874 File Offset: 0x0005DA74
		public double GetButtonTimeUnpressed(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0.0;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.OUcJwrKYegsVUIWaquYWBYqYDNsd();
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x0005F8CC File Offset: 0x0005DACC
		public double GetButtonTimeUnpressed(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0.0;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.OUcJwrKYegsVUIWaquYWBYqYDNsd();
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x0005F924 File Offset: 0x0005DB24
		public bool GetNegativeButton(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.mSYaCBXxrxcmCpuUVXrnmsIEBwYH();
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x0005F96C File Offset: 0x0005DB6C
		public bool GetNegativeButton(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.mSYaCBXxrxcmCpuUVXrnmsIEBwYH();
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x0005F9B4 File Offset: 0x0005DBB4
		public bool GetNegativeButtonDown(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.yUwAFVHVaxyGWcbVslevtEvPLOZcA();
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x0005F9FC File Offset: 0x0005DBFC
		public bool GetNegativeButtonDown(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.yUwAFVHVaxyGWcbVslevtEvPLOZcA();
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x0005FA44 File Offset: 0x0005DC44
		public bool GetNegativeButtonUp(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.lRDMvuIThLAXmeslsfRMKYLRaGAj();
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x0005FA8C File Offset: 0x0005DC8C
		public bool GetNegativeButtonUp(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.lRDMvuIThLAXmeslsfRMKYLRaGAj();
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x0005FAD4 File Offset: 0x0005DCD4
		public bool GetNegativeButtonPrev(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.vhcdnwdpZeqPGHfXJDlbpHrmrUkj();
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x0005FB1C File Offset: 0x0005DD1C
		public bool GetNegativeButtonPrev(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.vhcdnwdpZeqPGHfXJDlbpHrmrUkj();
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x0005FB64 File Offset: 0x0005DD64
		public bool GetNegativeButtonSinglePressHold(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.gaRDavqWyhpuhZVNVnyqGrYhbQYq();
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x0005FBAC File Offset: 0x0005DDAC
		public bool GetNegativeButtonSinglePressHold(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.gaRDavqWyhpuhZVNVnyqGrYhbQYq();
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x0005FBF4 File Offset: 0x0005DDF4
		public bool GetNegativeButtonSinglePressDown(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.bAelivlpKnlYhGQpESsLcIklZXHA();
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x0005FC3C File Offset: 0x0005DE3C
		public bool GetNegativeButtonSinglePressDown(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.bAelivlpKnlYhGQpESsLcIklZXHA();
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x0005FC84 File Offset: 0x0005DE84
		public bool GetNegativeButtonSinglePressUp(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.PlbCLWZVyuKSQHSaWROjnCPFeHWQ();
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x0005FCCC File Offset: 0x0005DECC
		public bool GetNegativeButtonSinglePressUp(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.PlbCLWZVyuKSQHSaWROjnCPFeHWQ();
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x0005FD14 File Offset: 0x0005DF14
		public bool GetNegativeButtonDoublePressHold(string actionName, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.axpimzQBBpWlXsHqUufCXPUqBrhI(speed);
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x0005FD5C File Offset: 0x0005DF5C
		public bool GetNegativeButtonDoublePressHold(int actionId, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.axpimzQBBpWlXsHqUufCXPUqBrhI(speed);
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x0001BDA6 File Offset: 0x00019FA6
		public bool GetNegativeButtonDoublePressHold(string actionName)
		{
			return this.GetNegativeButtonDoublePressHold(actionName, 0f);
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x0001BDB4 File Offset: 0x00019FB4
		public bool GetNegativeButtonDoublePressHold(int actionId)
		{
			return this.GetNegativeButtonDoublePressHold(actionId, 0f);
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x0005FDA4 File Offset: 0x0005DFA4
		public bool GetNegativeButtonDoublePressDown(string actionName, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.qCpLSBjwmvtIplpzCtLFBMdiKMMb(speed);
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x0005FDEC File Offset: 0x0005DFEC
		public bool GetNegativeButtonDoublePressDown(int actionId, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.qCpLSBjwmvtIplpzCtLFBMdiKMMb(speed);
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x0001BDC2 File Offset: 0x00019FC2
		public bool GetNegativeButtonDoublePressDown(string actionName)
		{
			return this.GetNegativeButtonDoublePressDown(actionName, 0f);
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x0001BDD0 File Offset: 0x00019FD0
		public bool GetNegativeButtonDoublePressDown(int actionId)
		{
			return this.GetNegativeButtonDoublePressDown(actionId, 0f);
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x0005FE34 File Offset: 0x0005E034
		public bool GetNegativeButtonDoublePressUp(string actionName, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.GARCpCVVDkRWUzwykupDQPvkMogx(speed);
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x0005FE7C File Offset: 0x0005E07C
		public bool GetNegativeButtonDoublePressUp(int actionId, float speed)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.GARCpCVVDkRWUzwykupDQPvkMogx(speed);
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x0001BDDE File Offset: 0x00019FDE
		public bool GetNegativeButtonDoublePressUp(string actionName)
		{
			return this.GetNegativeButtonDoublePressUp(actionName, 0f);
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x0001BDEC File Offset: 0x00019FEC
		public bool GetNegativeButtonDoublePressUp(int actionId)
		{
			return this.GetNegativeButtonDoublePressUp(actionId, 0f);
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x0005FEC4 File Offset: 0x0005E0C4
		public bool GetNegativeButtonTimedPress(string actionName, float time)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.ZWkgAjIzeleWHXopVJPFjrNisJXib(time, 0f);
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x0005FF14 File Offset: 0x0005E114
		public bool GetNegativeButtonTimedPress(int actionId, float time)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.ZWkgAjIzeleWHXopVJPFjrNisJXib(time, 0f);
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x0005FF64 File Offset: 0x0005E164
		public bool GetNegativeButtonTimedPress(string actionName, float time, float expireIn)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.ZWkgAjIzeleWHXopVJPFjrNisJXib(time, expireIn);
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x0005FFB0 File Offset: 0x0005E1B0
		public bool GetNegativeButtonTimedPress(int actionId, float time, float expireIn)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.ZWkgAjIzeleWHXopVJPFjrNisJXib(time, expireIn);
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x0005FFFC File Offset: 0x0005E1FC
		public bool GetNegativeButtonTimedPressDown(string actionName, float time)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.idobOaDIapqzkejoTvChFBiATXYxA(time);
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x00060044 File Offset: 0x0005E244
		public bool GetNegativeButtonTimedPressDown(int actionId, float time)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.idobOaDIapqzkejoTvChFBiATXYxA(time);
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x0006008C File Offset: 0x0005E28C
		public bool GetNegativeButtonTimedPressUp(string actionName, float time)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.zfeUUwsNdAjJGDftsosnfNWjByylc(time, 0f);
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x000600DC File Offset: 0x0005E2DC
		public bool GetNegativeButtonTimedPressUp(int actionId, float time)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.zfeUUwsNdAjJGDftsosnfNWjByylc(time, 0f);
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x0006012C File Offset: 0x0005E32C
		public bool GetNegativeButtonTimedPressUp(string actionName, float time, float expireIn)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.zfeUUwsNdAjJGDftsosnfNWjByylc(time, expireIn);
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x00060178 File Offset: 0x0005E378
		public bool GetNegativeButtonTimedPressUp(int actionId, float time, float expireIn)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.zfeUUwsNdAjJGDftsosnfNWjByylc(time, expireIn);
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x000601C4 File Offset: 0x0005E3C4
		public bool GetNegativeButtonShortPress(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.lbTHqdFtzZexwlYmmXOpaXwAyaSJ();
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x0006020C File Offset: 0x0005E40C
		public bool GetNegativeButtonShortPress(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.lbTHqdFtzZexwlYmmXOpaXwAyaSJ();
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x00060254 File Offset: 0x0005E454
		public bool GetNegativeButtonShortPressDown(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.YwBHhlCpfbEVhadRWjhqTLeOoHyS();
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x0006029C File Offset: 0x0005E49C
		public bool GetNegativeButtonShortPressDown(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.YwBHhlCpfbEVhadRWjhqTLeOoHyS();
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x000602E4 File Offset: 0x0005E4E4
		public bool GetNegativeButtonShortPressUp(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.ZEuimQXLwTRLXqlCkiBLhqVRVvFT();
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x0006032C File Offset: 0x0005E52C
		public bool GetNegativeButtonShortPressUp(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.ZEuimQXLwTRLXqlCkiBLhqVRVvFT();
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x00060374 File Offset: 0x0005E574
		public bool GetNegativeButtonLongPress(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.UwvLjuwJpTdvLFEGXwtnCJNKSrsz();
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x000603BC File Offset: 0x0005E5BC
		public bool GetNegativeButtonLongPress(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.UwvLjuwJpTdvLFEGXwtnCJNKSrsz();
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x00060404 File Offset: 0x0005E604
		public bool GetNegativeButtonLongPressDown(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.ZzXalBfuudvlJGudicYXVdSebycgb();
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x0006044C File Offset: 0x0005E64C
		public bool GetNegativeButtonLongPressDown(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.ZzXalBfuudvlJGudicYXVdSebycgb();
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x00060494 File Offset: 0x0005E694
		public bool GetNegativeButtonLongPressUp(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.RDMccIxVSjdjnCqlhzbtIsPfVYcgA();
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x000604DC File Offset: 0x0005E6DC
		public bool GetNegativeButtonLongPressUp(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.RDMccIxVSjdjnCqlhzbtIsPfVYcgA();
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x00060524 File Offset: 0x0005E724
		public bool GetNegativeButtonRepeating(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.zkiUJLBGdUirnIZZWqPMLEytWvIh();
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x0006056C File Offset: 0x0005E76C
		public bool GetNegativeButtonRepeating(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.zkiUJLBGdUirnIZZWqPMLEytWvIh();
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x0001BDFA File Offset: 0x00019FFA
		public bool GetAnyNegativeButton()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.zqbZyFWUqnhmgqrkJVMyalTnDZie(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc);
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x0001BE28 File Offset: 0x0001A028
		public bool GetAnyNegativeButtonDown()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.lVyHxzSxrgtKwifdoYEgvKVTBwGG(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc);
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x0001BE56 File Offset: 0x0001A056
		public bool GetAnyNegativeButtonUp()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.WlfZtCjyLpjssqenCdLqAewddeIJ(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc);
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x0001BE84 File Offset: 0x0001A084
		public bool GetAnyNegativeButtonPrev()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.EwrfsLTrDHzyJrdTaFMrVpxzCvIbA(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc);
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x000605B4 File Offset: 0x0005E7B4
		public double GetNegativeButtonTimePressed(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0.0;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.BYrgjbjUBypkvDFQEQuURAArTJiY();
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x0006060C File Offset: 0x0005E80C
		public double GetNegativeButtonTimePressed(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0.0;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.BYrgjbjUBypkvDFQEQuURAArTJiY();
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x00060664 File Offset: 0x0005E864
		public double GetNegativeButtonTimeUnpressed(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0.0;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.NiOYyiWplNllxaoZXFElVwtWbUdfA();
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x000606BC File Offset: 0x0005E8BC
		public double GetNegativeButtonTimeUnpressed(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0.0;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.NiOYyiWplNllxaoZXFElVwtWbUdfA();
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x00060714 File Offset: 0x0005E914
		public float GetAxis(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0f;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.AOoRHvAtxDrZUOawYzhgfxUGtzLi();
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x00060764 File Offset: 0x0005E964
		public float GetAxis(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0f;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.AOoRHvAtxDrZUOawYzhgfxUGtzLi();
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x000607B4 File Offset: 0x0005E9B4
		public float GetAxisRaw(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0f;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.HDUVcQnAqxLjyZLnhIeWjqZFcbBmA();
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00060804 File Offset: 0x0005EA04
		public float GetAxisRaw(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0f;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.HDUVcQnAqxLjyZLnhIeWjqZFcbBmA();
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x00060854 File Offset: 0x0005EA54
		public float GetAxisPrev(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0f;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.wYkkeewFhKqPTfknZryzsRxAGvHC();
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x000608A4 File Offset: 0x0005EAA4
		public float GetAxisPrev(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0f;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.wYkkeewFhKqPTfknZryzsRxAGvHC();
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x000608F4 File Offset: 0x0005EAF4
		public float GetAxisRawPrev(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0f;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.GDnMjhbXSmlQqBJIhCZmcKhFuMhcA();
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x00060944 File Offset: 0x0005EB44
		public float GetAxisRawPrev(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0f;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.GDnMjhbXSmlQqBJIhCZmcKhFuMhcA();
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x00060994 File Offset: 0x0005EB94
		public float GetAxisDelta(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0f;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.MeicTXoJqVNFNzedPcjXjMqbAgTd();
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x000609E4 File Offset: 0x0005EBE4
		public float GetAxisDelta(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0f;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.MeicTXoJqVNFNzedPcjXjMqbAgTd();
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x00060A34 File Offset: 0x0005EC34
		public float GetAxisRawDelta(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0f;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.vnrVWFAQDwSMyWOqLcPqhnDIrYQvA();
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x00060A84 File Offset: 0x0005EC84
		public float GetAxisRawDelta(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0f;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.vnrVWFAQDwSMyWOqLcPqhnDIrYQvA();
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x00060AD4 File Offset: 0x0005ECD4
		public Vector2 GetAxis2D(string xAxisActionName, string yAxisActionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return Vector2.zero;
			}
			Vector2 vector = default(Vector2);
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, xAxisActionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp != null)
			{
				vector.x = hhugoGscljksMCrhxeFKtowFweVp.AOoRHvAtxDrZUOawYzhgfxUGtzLi();
			}
			hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, yAxisActionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp != null)
			{
				vector.y = hhugoGscljksMCrhxeFKtowFweVp.AOoRHvAtxDrZUOawYzhgfxUGtzLi();
			}
			return vector;
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x00060B54 File Offset: 0x0005ED54
		public Vector2 GetAxis2D(int xAxisActionId, int yAxisActionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return Vector2.zero;
			}
			Vector2 vector = default(Vector2);
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, xAxisActionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp != null)
			{
				vector.x = hhugoGscljksMCrhxeFKtowFweVp.AOoRHvAtxDrZUOawYzhgfxUGtzLi();
			}
			hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, yAxisActionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp != null)
			{
				vector.y = hhugoGscljksMCrhxeFKtowFweVp.AOoRHvAtxDrZUOawYzhgfxUGtzLi();
			}
			return vector;
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x00060BD4 File Offset: 0x0005EDD4
		public Vector2 GetAxis2DPrev(string xAxisActionName, string yAxisActionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return Vector2.zero;
			}
			Vector2 vector = default(Vector2);
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, xAxisActionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp != null)
			{
				vector.x = hhugoGscljksMCrhxeFKtowFweVp.wYkkeewFhKqPTfknZryzsRxAGvHC();
			}
			hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, yAxisActionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp != null)
			{
				vector.y = hhugoGscljksMCrhxeFKtowFweVp.wYkkeewFhKqPTfknZryzsRxAGvHC();
			}
			return vector;
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x00060C54 File Offset: 0x0005EE54
		public Vector2 GetAxis2DPrev(int xAxisActionId, int yAxisActionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return Vector2.zero;
			}
			Vector2 vector = default(Vector2);
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, xAxisActionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp != null)
			{
				vector.x = hhugoGscljksMCrhxeFKtowFweVp.wYkkeewFhKqPTfknZryzsRxAGvHC();
			}
			hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, yAxisActionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp != null)
			{
				vector.y = hhugoGscljksMCrhxeFKtowFweVp.wYkkeewFhKqPTfknZryzsRxAGvHC();
			}
			return vector;
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x00060CD4 File Offset: 0x0005EED4
		public Vector2 GetAxis2DRaw(string xAxisActionName, string yAxisActionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return Vector2.zero;
			}
			Vector2 vector = default(Vector2);
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, xAxisActionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp != null)
			{
				vector.x = hhugoGscljksMCrhxeFKtowFweVp.HDUVcQnAqxLjyZLnhIeWjqZFcbBmA();
			}
			hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, yAxisActionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp != null)
			{
				vector.y = hhugoGscljksMCrhxeFKtowFweVp.HDUVcQnAqxLjyZLnhIeWjqZFcbBmA();
			}
			return vector;
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x00060D54 File Offset: 0x0005EF54
		public Vector2 GetAxis2DRaw(int xAxisActionId, int yAxisActionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return Vector2.zero;
			}
			Vector2 vector = default(Vector2);
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, xAxisActionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp != null)
			{
				vector.x = hhugoGscljksMCrhxeFKtowFweVp.HDUVcQnAqxLjyZLnhIeWjqZFcbBmA();
			}
			hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, yAxisActionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp != null)
			{
				vector.y = hhugoGscljksMCrhxeFKtowFweVp.HDUVcQnAqxLjyZLnhIeWjqZFcbBmA();
			}
			return vector;
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x00060DD4 File Offset: 0x0005EFD4
		public Vector2 GetAxis2DRawPrev(string xAxisActionName, string yAxisActionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return Vector2.zero;
			}
			Vector2 vector = default(Vector2);
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, xAxisActionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp != null)
			{
				vector.x = hhugoGscljksMCrhxeFKtowFweVp.GDnMjhbXSmlQqBJIhCZmcKhFuMhcA();
			}
			hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, yAxisActionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp != null)
			{
				vector.y = hhugoGscljksMCrhxeFKtowFweVp.GDnMjhbXSmlQqBJIhCZmcKhFuMhcA();
			}
			return vector;
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x00060E54 File Offset: 0x0005F054
		public Vector2 GetAxis2DRawPrev(int xAxisActionId, int yAxisActionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return Vector2.zero;
			}
			Vector2 vector = default(Vector2);
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, xAxisActionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp != null)
			{
				vector.x = hhugoGscljksMCrhxeFKtowFweVp.GDnMjhbXSmlQqBJIhCZmcKhFuMhcA();
			}
			hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, yAxisActionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp != null)
			{
				vector.y = hhugoGscljksMCrhxeFKtowFweVp.GDnMjhbXSmlQqBJIhCZmcKhFuMhcA();
			}
			return vector;
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x00060ED4 File Offset: 0x0005F0D4
		public double GetAxisTimeActive(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0.0;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.DrwGuHlAUombKIhVklIPJmEjFoQC();
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x00060F2C File Offset: 0x0005F12C
		public double GetAxisTimeActive(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0.0;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.DrwGuHlAUombKIhVklIPJmEjFoQC();
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x00060F84 File Offset: 0x0005F184
		public double GetAxisTimeInactive(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0.0;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.JOMninkhsxdwkXlqSDOKbFCWxEjUA();
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x00060FDC File Offset: 0x0005F1DC
		public double GetAxisTimeInactive(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0.0;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.JOMninkhsxdwkXlqSDOKbFCWxEjUA();
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x00061034 File Offset: 0x0005F234
		public double GetAxisRawTimeActive(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0.0;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.KsCDfbOiqylUNRWnKwApfpidqlei();
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x0006108C File Offset: 0x0005F28C
		public double GetAxisRawTimeActive(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0.0;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.KsCDfbOiqylUNRWnKwApfpidqlei();
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x000610E4 File Offset: 0x0005F2E4
		public double GetAxisRawTimeInactive(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0.0;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.WPqoWkMRTsiRLVjoCuuNrBTbyNQW();
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x0006113C File Offset: 0x0005F33C
		public double GetAxisRawTimeInactive(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return 0.0;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.WPqoWkMRTsiRLVjoCuuNrBTbyNQW();
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x00061194 File Offset: 0x0005F394
		public AxisCoordinateMode GetAxisCoordinateMode(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return AxisCoordinateMode.Absolute;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return AxisCoordinateMode.Absolute;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.EKSsfROLguDRDUmafjUTroWmsgxU();
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x000611DC File Offset: 0x0005F3DC
		public AxisCoordinateMode GetAxisCoordinateMode(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return AxisCoordinateMode.Absolute;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return AxisCoordinateMode.Absolute;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.EKSsfROLguDRDUmafjUTroWmsgxU();
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x00061224 File Offset: 0x0005F424
		public AxisCoordinateMode GetAxisRawCoordinateMode(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return AxisCoordinateMode.Absolute;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return AxisCoordinateMode.Absolute;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.zQcBETGSCMZAveHLRdUneQCEQfLEc();
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x0006126C File Offset: 0x0005F46C
		public AxisCoordinateMode GetAxisRawCoordinateMode(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return AxisCoordinateMode.Absolute;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return AxisCoordinateMode.Absolute;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.zQcBETGSCMZAveHLRdUneQCEQfLEc();
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x000612B4 File Offset: 0x0005F4B4
		public AxisCoordinateMode GetAxisCoordinateModePrev(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return AxisCoordinateMode.Absolute;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return AxisCoordinateMode.Absolute;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.ajUztPqjIaQcRauVmouMIifRovaL();
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x000612FC File Offset: 0x0005F4FC
		public AxisCoordinateMode GetAxisCoordinateModePrev(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return AxisCoordinateMode.Absolute;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return AxisCoordinateMode.Absolute;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.ajUztPqjIaQcRauVmouMIifRovaL();
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00061344 File Offset: 0x0005F544
		public AxisCoordinateMode GetAxisRawCoordinateModePrev(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return AxisCoordinateMode.Absolute;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return AxisCoordinateMode.Absolute;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.WZyvPMOWpXTIGVgAHStpyLHsmVYt();
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x0006138C File Offset: 0x0005F58C
		public AxisCoordinateMode GetAxisRawCoordinateModePrev(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return AxisCoordinateMode.Absolute;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return AxisCoordinateMode.Absolute;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.WZyvPMOWpXTIGVgAHStpyLHsmVYt();
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x000613D4 File Offset: 0x0005F5D4
		public IList<InputActionSourceData> GetCurrentInputSources(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<InputActionSourceData>.EmptyReadOnlyIListT;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return null;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.apcQyEBpaPIYTZvOHQSsjcmdJsaO();
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x00061420 File Offset: 0x0005F620
		public IList<InputActionSourceData> GetCurrentInputSources(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<InputActionSourceData>.EmptyReadOnlyIListT;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			if (hhugoGscljksMCrhxeFKtowFweVp == null)
			{
				return null;
			}
			return hhugoGscljksMCrhxeFKtowFweVp.apcQyEBpaPIYTZvOHQSsjcmdJsaO();
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x0006146C File Offset: 0x0005F66C
		public bool IsCurrentInputSource(string actionName, ControllerType controllerType)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.MbPBmxshHCOSUgiZEhJSYZHigtyg(controllerType);
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x000614B4 File Offset: 0x0005F6B4
		public bool IsCurrentInputSource(int actionId, ControllerType controllerType)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.MbPBmxshHCOSUgiZEhJSYZHigtyg(controllerType);
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x000614FC File Offset: 0x0005F6FC
		public bool IsCurrentInputSource(string actionName, ControllerType controllerType, int controllerId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.MbPBmxshHCOSUgiZEhJSYZHigtyg(controllerType, controllerId);
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x00061548 File Offset: 0x0005F748
		public bool IsCurrentInputSource(int actionId, ControllerType controllerType, int controllerId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.MbPBmxshHCOSUgiZEhJSYZHigtyg(controllerType, controllerId);
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x00061594 File Offset: 0x0005F794
		public bool IsCurrentInputSource(string actionName, Controller controller)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionName, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.MbPBmxshHCOSUgiZEhJSYZHigtyg(controller);
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x000615DC File Offset: 0x0005F7DC
		public bool IsCurrentInputSource(int actionId, Controller controller)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.JEdakdoSbCJjGeJrpLmDFeOscsmi(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId, true);
			return hhugoGscljksMCrhxeFKtowFweVp != null && hhugoGscljksMCrhxeFKtowFweVp.MbPBmxshHCOSUgiZEhJSYZHigtyg(controller);
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x0001BEB2 File Offset: 0x0001A0B2
		public void AddInputEventDelegate(Action<InputActionEventData> callback, UpdateLoopType updateLoop)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.oiXRnNvwHFOTaYXLGbETWZXLivAj(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, callback, updateLoop);
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x0001BEE9 File Offset: 0x0001A0E9
		public void AddInputEventDelegate(Action<InputActionEventData> callback, UpdateLoopType updateLoop, int actionId)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.oiXRnNvwHFOTaYXLGbETWZXLivAj(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, callback, updateLoop, actionId);
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x00061624 File Offset: 0x0005F824
		public void AddInputEventDelegate(Action<InputActionEventData> callback, UpdateLoopType updateLoop, string actionName)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			if (num < 0)
			{
				return;
			}
			this.AddInputEventDelegate(callback, updateLoop, num);
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x0001BF21 File Offset: 0x0001A121
		public void AddInputEventDelegate(Action<InputActionEventData> callback, UpdateLoopType updateLoop, InputActionEventType eventType)
		{
			this.AddInputEventDelegate(callback, updateLoop, eventType, null);
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x0001BF2D File Offset: 0x0001A12D
		public void AddInputEventDelegate(Action<InputActionEventData> callback, UpdateLoopType updateLoop, InputActionEventType eventType, int actionId)
		{
			this.AddInputEventDelegate(callback, updateLoop, eventType, actionId, null);
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x0001BF3B File Offset: 0x0001A13B
		public void AddInputEventDelegate(Action<InputActionEventData> callback, UpdateLoopType updateLoop, InputActionEventType eventType, string actionName)
		{
			this.AddInputEventDelegate(callback, updateLoop, eventType, actionName, null);
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x0001BF49 File Offset: 0x0001A149
		public void AddInputEventDelegate(Action<InputActionEventData> callback, UpdateLoopType updateLoop, InputActionEventType eventType, object[] arguments)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.oiXRnNvwHFOTaYXLGbETWZXLivAj(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, callback, updateLoop, eventType, arguments);
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x0001BF83 File Offset: 0x0001A183
		public void AddInputEventDelegate(Action<InputActionEventData> callback, UpdateLoopType updateLoop, InputActionEventType eventType, int actionId, object[] arguments)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.oiXRnNvwHFOTaYXLGbETWZXLivAj(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, callback, updateLoop, eventType, actionId, arguments);
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x00061670 File Offset: 0x0005F870
		public void AddInputEventDelegate(Action<InputActionEventData> callback, UpdateLoopType updateLoop, InputActionEventType eventType, string actionName, object[] arguments)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, true);
			if (num < 0)
			{
				return;
			}
			this.AddInputEventDelegate(callback, updateLoop, eventType, num, arguments);
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x0001BFBF File Offset: 0x0001A1BF
		public void RemoveInputEventDelegate(Action<InputActionEventData> callback)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.nEsgfTCjBJQfHDfmHkfWSQhqJqin(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, callback);
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x0001BFF5 File Offset: 0x0001A1F5
		public void RemoveInputEventDelegate(Action<InputActionEventData> callback, int actionId)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.nEsgfTCjBJQfHDfmHkfWSQhqJqin(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, callback, actionId);
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x000616C0 File Offset: 0x0005F8C0
		public void RemoveInputEventDelegate(Action<InputActionEventData> callback, string actionName)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			if (num < 0)
			{
				return;
			}
			this.RemoveInputEventDelegate(callback, num);
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x0001C02C File Offset: 0x0001A22C
		public void RemoveInputEventDelegate(Action<InputActionEventData> callback, UpdateLoopType updateLoop)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.nEsgfTCjBJQfHDfmHkfWSQhqJqin(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, callback, updateLoop);
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x0001C063 File Offset: 0x0001A263
		public void RemoveInputEventDelegate(Action<InputActionEventData> callback, InputActionEventType eventType)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.nEsgfTCjBJQfHDfmHkfWSQhqJqin(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, callback, eventType);
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x0001C09A File Offset: 0x0001A29A
		public void RemoveInputEventDelegate(Action<InputActionEventData> callback, UpdateLoopType updateLoop, int actionId)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.nEsgfTCjBJQfHDfmHkfWSQhqJqin(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, callback, updateLoop, actionId);
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x0006170C File Offset: 0x0005F90C
		public void RemoveInputEventDelegate(Action<InputActionEventData> callback, UpdateLoopType updateLoop, string actionName)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			if (num < 0)
			{
				return;
			}
			this.RemoveInputEventDelegate(callback, updateLoop, num);
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x0001C0D2 File Offset: 0x0001A2D2
		public void RemoveInputEventDelegate(Action<InputActionEventData> callback, InputActionEventType eventType, int actionId)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.nEsgfTCjBJQfHDfmHkfWSQhqJqin(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, callback, eventType, actionId);
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x00061758 File Offset: 0x0005F958
		public void RemoveInputEventDelegate(Action<InputActionEventData> callback, InputActionEventType eventType, string actionName)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			if (num < 0)
			{
				return;
			}
			this.RemoveInputEventDelegate(callback, eventType, num);
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x0001C10A File Offset: 0x0001A30A
		public void RemoveInputEventDelegate(Action<InputActionEventData> callback, UpdateLoopType updateLoop, InputActionEventType eventType)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.nEsgfTCjBJQfHDfmHkfWSQhqJqin(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, callback, updateLoop, eventType);
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x0001C142 File Offset: 0x0001A342
		public void RemoveInputEventDelegate(Action<InputActionEventData> callback, UpdateLoopType updateLoop, InputActionEventType eventType, int actionId)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.nEsgfTCjBJQfHDfmHkfWSQhqJqin(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc, callback, updateLoop, eventType, actionId);
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x000617A4 File Offset: 0x0005F9A4
		public void RemoveInputEventDelegate(Action<InputActionEventData> callback, UpdateLoopType updateLoop, InputActionEventType eventType, string actionName)
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			if (num < 0)
			{
				return;
			}
			this.RemoveInputEventDelegate(callback, updateLoop, eventType, num);
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x0001C17C File Offset: 0x0001A37C
		public void ClearInputEventDelegates()
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			this.iFDPSaVVHLvQoHkzYcSBiwchugxOA.mXtxOHSMazjWuCLRtVPZkkIyLHapA(this.HmgGGbdglhzdnCdelKEWIQOfpoRbc);
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x0001C1B1 File Offset: 0x0001A3B1
		public void SetVibration(int motorIndex, float motorLevel)
		{
			this.SetVibration(motorIndex, motorLevel, 0f, false);
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x0001C1C1 File Offset: 0x0001A3C1
		public void SetVibration(int motorIndex, float motorLevel, float duration)
		{
			this.SetVibration(motorIndex, motorLevel, duration, false);
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x0001C1CD File Offset: 0x0001A3CD
		public void SetVibration(int motorIndex, float motorLevel, bool stopOtherMotors)
		{
			this.SetVibration(motorIndex, motorLevel, 0f, stopOtherMotors);
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x000617F0 File Offset: 0x0005F9F0
		public void SetVibration(int motorIndex, float motorLevel, float duration, bool stopOtherMotors)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			IList<Joystick> joysticks = this.controllers.Joysticks;
			int count = joysticks.Count;
			for (int i = 0; i < count; i++)
			{
				Joystick joystick = joysticks[i];
				if (joystick.supportsVibration)
				{
					joystick.SetVibration(motorIndex, motorLevel, duration, stopOtherMotors);
				}
			}
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x00061854 File Offset: 0x0005FA54
		public float GetVibration(int motorIndex)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			IList<Joystick> joysticks = this.controllers.Joysticks;
			int count = joysticks.Count;
			float num = 0f;
			for (int i = 0; i < count; i++)
			{
				Joystick joystick = joysticks[i];
				if (joystick.supportsVibration)
				{
					num = MathTools.Max(joystick.GetVibration(motorIndex), num);
				}
			}
			return num;
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x000618C8 File Offset: 0x0005FAC8
		public void StopVibration()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			IList<Joystick> joysticks = this.controllers.Joysticks;
			int count = joysticks.Count;
			for (int i = 0; i < count; i++)
			{
				Joystick joystick = joysticks[i];
				if (joystick.supportsVibration)
				{
					joystick.StopVibration();
				}
			}
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x0001C1DD File Offset: 0x0001A3DD
		internal void uaQAiMSRTNHttQZtFveCeMbunbih()
		{
			this.ghcFXaeluEzFoqotslqiBdlfTausB();
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x0001C1E5 File Offset: 0x0001A3E5
		private void ghcFXaeluEzFoqotslqiBdlfTausB()
		{
			this.controllers.ghcFXaeluEzFoqotslqiBdlfTausB();
			this.hqoBYGKcHPgrbArRsAAsnAFllbcW = false;
		}

		// Token: 0x040008D5 RID: 2261
		private readonly wyLTgoXsbiQeqErVVzuSYAwFkhfE iFDPSaVVHLvQoHkzYcSBiwchugxOA;

		// Token: 0x040008D6 RID: 2262
		private bool OcnysghRihpDydDkaBLpxIUDEMFT;

		// Token: 0x040008D7 RID: 2263
		private int HmgGGbdglhzdnCdelKEWIQOfpoRbc;

		// Token: 0x040008D8 RID: 2264
		private string cThpMIMwABeOIHYQbsAbNnnwbFLm;

		// Token: 0x040008D9 RID: 2265
		private string PEBYIXZJulpokZFGuMcysqtwEhnG;

		// Token: 0x040008DA RID: 2266
		private bool hqoBYGKcHPgrbArRsAAsnAFllbcW;

		// Token: 0x040008DB RID: 2267
		private readonly int TJBlqEMqdAobgIXGnGqmmgxkkdye;

		// Token: 0x040008DC RID: 2268
		public readonly Player.ControllerHelper controllers;

		// Token: 0x02000156 RID: 342
		[EditorBrowsable(1)]
		[Browsable(false)]
		public sealed class ControllerHelper
		{
			// Token: 0x170003CC RID: 972
			// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x0001C1F9 File Offset: 0x0001A3F9
			private Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<Joystick, JoystickMap> PQEGQnDfmUModRBOEAiCBnoFYQXbA
			{
				get
				{
					return (Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<Joystick, JoystickMap>)this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Joystick);
				}
			}

			// Token: 0x170003CD RID: 973
			// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x0001C20C File Offset: 0x0001A40C
			private kydvEFJhKrjRITsJqSgaMLhYJyHh<KeyboardMap> hrqetSOogktVIilwaCmJZiqEpkVb
			{
				get
				{
					return (kydvEFJhKrjRITsJqSgaMLhYJyHh<KeyboardMap>)this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Keyboard).GLZwhBvxtSPdPZNMQYPcpByWaHpC(0).ZbipOggctlfwHxEWpCkGjWzOEMLo;
				}
			}

			// Token: 0x170003CE RID: 974
			// (get) Token: 0x06000EDA RID: 3802 RVA: 0x0001C22A File Offset: 0x0001A42A
			private kydvEFJhKrjRITsJqSgaMLhYJyHh<MouseMap> cLuMKNxlVYYKkRfHVxNXTtIlLpKr
			{
				get
				{
					return (kydvEFJhKrjRITsJqSgaMLhYJyHh<MouseMap>)this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Mouse).GLZwhBvxtSPdPZNMQYPcpByWaHpC(0).ZbipOggctlfwHxEWpCkGjWzOEMLo;
				}
			}

			// Token: 0x170003CF RID: 975
			// (get) Token: 0x06000EDB RID: 3803 RVA: 0x0001C248 File Offset: 0x0001A448
			private Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<CustomController, CustomControllerMap> ytYcitcurDDokHPGIrJBrudLJieF
			{
				get
				{
					return (Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<CustomController, CustomControllerMap>)this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Custom);
				}
			}

			// Token: 0x06000EDC RID: 3804 RVA: 0x00061924 File Offset: 0x0005FB24
			internal ControllerHelper(Player A_1, bbMuRPYWjKCvjepVeNbEOzLQMFvp A_2, ControllerMapLayoutManager.nOtansuTQNETpiIAFLyWZtWaFGBxA A_3, ControllerMapEnabler.lrBwLqLFedzNwAsPkFqzHmQVXoDp A_4)
			{
				this.TJBlqEMqdAobgIXGnGqmmgxkkdye = ReInput.id;
				this.QoPzDigcAwRaeDvSAhRZwZAfJjYR = A_1;
				this.maps = new Player.ControllerHelper.MapHelper(A_1, this, A_2, A_3, A_4);
				this.polling = new Player.ControllerHelper.PollingHelper(A_1, this);
				this.conflictChecking = new Player.ControllerHelper.ConflictCheckingHelper(A_1, this);
				this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA = new Player.ControllerHelper.MLWjRzFkxqKwAmHzllUBgaxWiSDF(4);
				this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.McXfGBWgKYGFyfZoqOdLuGQFgEun(0, ControllerType.Joystick, new Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<Joystick, JoystickMap>());
				this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.McXfGBWgKYGFyfZoqOdLuGQFgEun(1, ControllerType.Keyboard, new Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<Keyboard, KeyboardMap>());
				this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.McXfGBWgKYGFyfZoqOdLuGQFgEun(2, ControllerType.Mouse, new Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<Mouse, MouseMap>());
				this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.McXfGBWgKYGFyfZoqOdLuGQFgEun(3, ControllerType.Custom, new Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<CustomController, CustomControllerMap>());
				this.fBGufrXFKkbPovkbWTiJhyOVUpxJ = new Player.ControllerHelper.NutFsIdRyYnFNOWdSgsxvfamhKpt(A_1);
				this.lAKlPKkcRxYxHIQmHWKnSzujuKkj = new kLQfphIbxIBSaSqoaiVCURcwkqlsA(UnityTools.externalTools.GetControllerTemplateTypes(), UnityTools.externalTools.GetControllerTemplateInterfaceTypes());
			}

			// Token: 0x1400001A RID: 26
			// (add) Token: 0x06000EDD RID: 3805 RVA: 0x0001C25C File Offset: 0x0001A45C
			// (remove) Token: 0x06000EDE RID: 3806 RVA: 0x0001C26A File Offset: 0x0001A46A
			public event Action<ControllerAssignmentChangedEventArgs> ControllerAddedEvent
			{
				add
				{
					this.PSiPFOpnNMTXwAckCQylyxGrfDlU.AddDelegate(value);
				}
				remove
				{
					this.PSiPFOpnNMTXwAckCQylyxGrfDlU.RemoveDelegate(value);
				}
			}

			// Token: 0x1400001B RID: 27
			// (add) Token: 0x06000EDF RID: 3807 RVA: 0x0001C278 File Offset: 0x0001A478
			// (remove) Token: 0x06000EE0 RID: 3808 RVA: 0x0001C286 File Offset: 0x0001A486
			public event Action<ControllerAssignmentChangedEventArgs> ControllerRemovedEvent
			{
				add
				{
					this.ADQBMBSREaonBANIxceovENEjaABA.AddDelegate(value);
				}
				remove
				{
					this.ADQBMBSREaonBANIxceovENEjaABA.RemoveDelegate(value);
				}
			}

			// Token: 0x170003D0 RID: 976
			// (get) Token: 0x06000EE1 RID: 3809 RVA: 0x0001C294 File Offset: 0x0001A494
			// (set) Token: 0x06000EE2 RID: 3810 RVA: 0x00061A48 File Offset: 0x0005FC48
			public bool hasMouse
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return this.jkeULTpYOHLrCdgMUFJOhObJGXjbA;
				}
				set
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					if (this.jkeULTpYOHLrCdgMUFJOhObJGXjbA == value)
					{
						return;
					}
					this.jkeULTpYOHLrCdgMUFJOhObJGXjbA = value;
					if (value)
					{
						this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.xFktdDKxyAvLPKkcFFjasedljYGB(this.Mouse);
					}
					else
					{
						this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.OPMxMSwYLOJSYSrrSqsyllVdkTHr(this.Mouse);
					}
					if (value)
					{
						this.maps.layoutManager.Apply();
						if (this.PSiPFOpnNMTXwAckCQylyxGrfDlU.Count > 0)
						{
							this.PSiPFOpnNMTXwAckCQylyxGrfDlU.Invoke(new ControllerAssignmentChangedEventArgs(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.id, ReInput.controllers.Mouse.id, ControllerType.Mouse, value));
							return;
						}
					}
					else if (this.ADQBMBSREaonBANIxceovENEjaABA.Count > 0)
					{
						this.ADQBMBSREaonBANIxceovENEjaABA.Invoke(new ControllerAssignmentChangedEventArgs(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.id, ReInput.controllers.Mouse.id, ControllerType.Mouse, value));
					}
				}
			}

			// Token: 0x170003D1 RID: 977
			// (get) Token: 0x06000EE3 RID: 3811 RVA: 0x0001C2B7 File Offset: 0x0001A4B7
			// (set) Token: 0x06000EE4 RID: 3812 RVA: 0x00061B30 File Offset: 0x0005FD30
			public bool hasKeyboard
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return this.GzuXLZfWiihhSKVRcgEudfJMIlzp;
				}
				set
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					if (this.GzuXLZfWiihhSKVRcgEudfJMIlzp == value)
					{
						return;
					}
					this.GzuXLZfWiihhSKVRcgEudfJMIlzp = value;
					if (value)
					{
						this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.xFktdDKxyAvLPKkcFFjasedljYGB(this.Keyboard);
					}
					else
					{
						this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.OPMxMSwYLOJSYSrrSqsyllVdkTHr(this.Keyboard);
					}
					if (value)
					{
						this.maps.layoutManager.Apply();
						if (this.PSiPFOpnNMTXwAckCQylyxGrfDlU.Count > 0)
						{
							this.PSiPFOpnNMTXwAckCQylyxGrfDlU.Invoke(new ControllerAssignmentChangedEventArgs(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.id, ReInput.controllers.Keyboard.id, ControllerType.Keyboard, value));
							return;
						}
					}
					else if (this.ADQBMBSREaonBANIxceovENEjaABA.Count > 0)
					{
						this.ADQBMBSREaonBANIxceovENEjaABA.Invoke(new ControllerAssignmentChangedEventArgs(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.id, ReInput.controllers.Keyboard.id, ControllerType.Keyboard, value));
					}
				}
			}

			// Token: 0x170003D2 RID: 978
			// (get) Token: 0x06000EE5 RID: 3813 RVA: 0x0001C2DA File Offset: 0x0001A4DA
			// (set) Token: 0x06000EE6 RID: 3814 RVA: 0x0001C2FD File Offset: 0x0001A4FD
			public bool excludeFromControllerAutoAssignment
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return this.bqfITAwsMTOvwvpxLmTCADZClSpu;
				}
				set
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.bqfITAwsMTOvwvpxLmTCADZClSpu = value;
				}
			}

			// Token: 0x170003D3 RID: 979
			// (get) Token: 0x06000EE7 RID: 3815 RVA: 0x0001C320 File Offset: 0x0001A520
			public Keyboard Keyboard
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return ReInput.controllers.Keyboard;
				}
			}

			// Token: 0x170003D4 RID: 980
			// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x0001C347 File Offset: 0x0001A547
			public Mouse Mouse
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return ReInput.controllers.Mouse;
				}
			}

			// Token: 0x170003D5 RID: 981
			// (get) Token: 0x06000EE9 RID: 3817 RVA: 0x0001C36E File Offset: 0x0001A56E
			public int joystickCount
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					return this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Joystick).wgnAONpkIEXkoTKPvuHuqNIPoOEL;
				}
			}

			// Token: 0x170003D6 RID: 982
			// (get) Token: 0x06000EEA RID: 3818 RVA: 0x0001C39C File Offset: 0x0001A59C
			public IList<Joystick> Joysticks
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<Joystick>.EmptyReadOnlyIListT;
					}
					return (this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Joystick) as Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<Joystick, JoystickMap>).RTfeXhWFTRbWRGnydjYCEjaPcnfB;
				}
			}

			// Token: 0x170003D7 RID: 983
			// (get) Token: 0x06000EEB RID: 3819 RVA: 0x0001C3D3 File Offset: 0x0001A5D3
			public int customControllerCount
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					return this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Custom).wgnAONpkIEXkoTKPvuHuqNIPoOEL;
				}
			}

			// Token: 0x170003D8 RID: 984
			// (get) Token: 0x06000EEC RID: 3820 RVA: 0x0001C402 File Offset: 0x0001A602
			public IList<CustomController> CustomControllers
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<CustomController>.EmptyReadOnlyIListT;
					}
					return (this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Custom) as Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<CustomController, CustomControllerMap>).RTfeXhWFTRbWRGnydjYCEjaPcnfB;
				}
			}

			// Token: 0x170003D9 RID: 985
			// (get) Token: 0x06000EED RID: 3821 RVA: 0x0001C43A File Offset: 0x0001A63A
			public IEnumerable<Controller> Controllers
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						yield break;
					}
					if (this.jkeULTpYOHLrCdgMUFJOhObJGXjbA)
					{
						yield return this.Mouse;
					}
					if (this.GzuXLZfWiihhSKVRcgEudfJMIlzp)
					{
						yield return this.Keyboard;
					}
					int joystickCount = this.joystickCount;
					IList<Joystick> joysticks = this.Joysticks;
					int num;
					for (int i = 0; i < joystickCount; i = num + 1)
					{
						yield return joysticks[i];
						num = i;
					}
					int customControllerCount = this.customControllerCount;
					IList<CustomController> customControllers = this.CustomControllers;
					for (int i = 0; i < customControllerCount; i = num + 1)
					{
						yield return customControllers[i];
						num = i;
					}
					yield break;
				}
			}

			// Token: 0x06000EEE RID: 3822 RVA: 0x00061C18 File Offset: 0x0005FE18
			public T GetController<T>(int controllerId) where T : Controller
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return default(T);
				}
				return (T)((object)this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(HlJJhrOCNRZFbalBBztYxXocpltn.SAIzpTvsQdYzteoYEwKwiqZujIEA<T>()).RlEkxOznXejsVEaEPDBrHSAOjDAV(controllerId));
			}

			// Token: 0x06000EEF RID: 3823 RVA: 0x0001C44A File Offset: 0x0001A64A
			public Controller GetController(ControllerType controllerType, int controllerId)
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType).RlEkxOznXejsVEaEPDBrHSAOjDAV(controllerId);
			}

			// Token: 0x06000EF0 RID: 3824 RVA: 0x00061C64 File Offset: 0x0005FE64
			public T GetControllerWithTag<T>(string tag) where T : Controller
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return default(T);
				}
				return (T)((object)this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(HlJJhrOCNRZFbalBBztYxXocpltn.SAIzpTvsQdYzteoYEwKwiqZujIEA<T>()).jhfUXOlURRfzFPpZQJGwvGgDcSXQ(tag));
			}

			// Token: 0x06000EF1 RID: 3825 RVA: 0x0001C479 File Offset: 0x0001A679
			public Controller GetControllerWithTag(ControllerType controllerType, string tag)
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType).jhfUXOlURRfzFPpZQJGwvGgDcSXQ(tag);
			}

			// Token: 0x06000EF2 RID: 3826 RVA: 0x00061CB0 File Offset: 0x0005FEB0
			public void AddController<T>(int controllerId, bool removeFromOtherPlayers) where T : Controller
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				Type typeFromHandle = typeof(T);
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Joystick)))
				{
					this.fnEpSvDpKrBfshGjfmavVeTzJKAt(controllerId, removeFromOtherPlayers);
					return;
				}
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Keyboard)))
				{
					this.AddController(ControllerType.Keyboard, controllerId, removeFromOtherPlayers);
					return;
				}
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Mouse)))
				{
					this.AddController(ControllerType.Mouse, controllerId, removeFromOtherPlayers);
					return;
				}
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(CustomController)))
				{
					this.hOMczTHDZDbLGUnXKQZBIzUngiIvA(controllerId, removeFromOtherPlayers);
					return;
				}
				throw new NotImplementedException();
			}

			// Token: 0x06000EF3 RID: 3827 RVA: 0x00061D58 File Offset: 0x0005FF58
			public void AddController(Controller controller, bool removeFromOtherPlayers)
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				if (controller == null)
				{
					return;
				}
				ControllerType type = controller.type;
				switch (type)
				{
				case ControllerType.Keyboard:
					this.AddController(controller.type, controller.id, removeFromOtherPlayers);
					return;
				case ControllerType.Mouse:
					this.AddController(controller.type, controller.id, removeFromOtherPlayers);
					return;
				case ControllerType.Joystick:
					this.fnEpSvDpKrBfshGjfmavVeTzJKAt(controller as Joystick, removeFromOtherPlayers);
					return;
				default:
					if (type != ControllerType.Custom)
					{
						throw new NotImplementedException();
					}
					this.hOMczTHDZDbLGUnXKQZBIzUngiIvA(controller as CustomController, removeFromOtherPlayers);
					return;
				}
			}

			// Token: 0x06000EF4 RID: 3828 RVA: 0x00061DEC File Offset: 0x0005FFEC
			public void AddController(ControllerType controllerType, int controllerId, bool removeFromOtherPlayers)
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				switch (controllerType)
				{
				case ControllerType.Keyboard:
					if (removeFromOtherPlayers)
					{
						ReInput.controllers.RemoveControllerFromAllPlayers(controllerType, controllerId, true);
					}
					this.hasKeyboard = true;
					return;
				case ControllerType.Mouse:
					if (removeFromOtherPlayers)
					{
						ReInput.controllers.RemoveControllerFromAllPlayers(controllerType, controllerId, true);
					}
					this.hasMouse = true;
					return;
				case ControllerType.Joystick:
					this.fnEpSvDpKrBfshGjfmavVeTzJKAt(ReInput.controllers.GetController(controllerType, controllerId) as Joystick, removeFromOtherPlayers);
					return;
				default:
					if (controllerType != ControllerType.Custom)
					{
						throw new NotImplementedException();
					}
					this.hOMczTHDZDbLGUnXKQZBIzUngiIvA(ReInput.controllers.GetController(controllerType, controllerId) as CustomController, removeFromOtherPlayers);
					return;
				}
			}

			// Token: 0x06000EF5 RID: 3829 RVA: 0x00061E94 File Offset: 0x00060094
			public void RemoveController<T>(int controllerId) where T : Controller
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				Type typeFromHandle = typeof(T);
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Joystick)))
				{
					this.BtjfavjwnYkWdEtcQwJmQcxaozGN(controllerId);
					return;
				}
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Keyboard)))
				{
					this.RemoveController(ControllerType.Keyboard, 0);
					return;
				}
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Mouse)))
				{
					this.RemoveController(ControllerType.Mouse, 0);
					return;
				}
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(CustomController)))
				{
					this.zgUCnjxSJFTGmPWWGrCwitvxtgad(controllerId);
					return;
				}
				throw new NotImplementedException();
			}

			// Token: 0x06000EF6 RID: 3830 RVA: 0x00061F38 File Offset: 0x00060138
			public void RemoveController(ControllerType controllerType, int controllerId)
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				switch (controllerType)
				{
				case ControllerType.Keyboard:
					this.hasKeyboard = false;
					return;
				case ControllerType.Mouse:
					this.hasMouse = false;
					return;
				case ControllerType.Joystick:
					this.BtjfavjwnYkWdEtcQwJmQcxaozGN(controllerId);
					return;
				default:
					if (controllerType != ControllerType.Custom)
					{
						throw new NotImplementedException();
					}
					this.zgUCnjxSJFTGmPWWGrCwitvxtgad(controllerId);
					return;
				}
			}

			// Token: 0x06000EF7 RID: 3831 RVA: 0x00061FA0 File Offset: 0x000601A0
			public void RemoveController(Controller controller)
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				if (controller == null)
				{
					return;
				}
				ControllerType type = controller.type;
				switch (type)
				{
				case ControllerType.Keyboard:
					this.hasKeyboard = false;
					return;
				case ControllerType.Mouse:
					this.hasMouse = false;
					return;
				case ControllerType.Joystick:
					this.BtjfavjwnYkWdEtcQwJmQcxaozGN(controller as Joystick);
					return;
				default:
					if (type != ControllerType.Custom)
					{
						throw new NotImplementedException();
					}
					this.zgUCnjxSJFTGmPWWGrCwitvxtgad(controller as CustomController);
					return;
				}
			}

			// Token: 0x06000EF8 RID: 3832 RVA: 0x0006201C File Offset: 0x0006021C
			public bool ContainsController<T>(int controllerId) where T : Controller
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return false;
				}
				Type typeFromHandle = typeof(T);
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Joystick)))
				{
					return this.ContainsController(ControllerType.Joystick, controllerId);
				}
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Keyboard)))
				{
					return this.GzuXLZfWiihhSKVRcgEudfJMIlzp;
				}
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Mouse)))
				{
					return this.jkeULTpYOHLrCdgMUFJOhObJGXjbA;
				}
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(CustomController)))
				{
					return this.ContainsController(ControllerType.Custom, controllerId);
				}
				throw new NotImplementedException();
			}

			// Token: 0x06000EF9 RID: 3833 RVA: 0x000620C0 File Offset: 0x000602C0
			public bool ContainsController(ControllerType controllerType, int controllerId)
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return false;
				}
				switch (controllerType)
				{
				case ControllerType.Keyboard:
					return this.GzuXLZfWiihhSKVRcgEudfJMIlzp;
				case ControllerType.Mouse:
					return this.jkeULTpYOHLrCdgMUFJOhObJGXjbA;
				case ControllerType.Joystick:
					return this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Joystick).oirkpidGrGGBVBwILhlOiBoRmAJx(controllerId);
				default:
					if (controllerType != ControllerType.Custom)
					{
						throw new NotImplementedException();
					}
					return this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Custom).oirkpidGrGGBVBwILhlOiBoRmAJx(controllerId);
				}
			}

			// Token: 0x06000EFA RID: 3834 RVA: 0x0001C4A8 File Offset: 0x0001A6A8
			public bool ContainsController(Controller controller)
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return false;
				}
				return controller != null && this.ContainsController(controller.type, controller.id);
			}

			// Token: 0x06000EFB RID: 3835 RVA: 0x0006213C File Offset: 0x0006033C
			public void ClearControllersOfType<T>() where T : Controller
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				Type typeFromHandle = typeof(T);
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Joystick)))
				{
					this.vrpSDpgcEjaYygaQXtttQpffxRDd();
					return;
				}
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Keyboard)))
				{
					this.hasKeyboard = false;
					return;
				}
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Mouse)))
				{
					this.hasMouse = false;
					return;
				}
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(CustomController)))
				{
					this.EhgXCZnjDfInuKutMyHpcbkvMPPw();
					return;
				}
				if (typeFromHandle == typeof(Controller))
				{
					this.ClearAllControllers();
					return;
				}
				throw new NotImplementedException();
			}

			// Token: 0x06000EFC RID: 3836 RVA: 0x000621F0 File Offset: 0x000603F0
			public void ClearControllersOfType(ControllerType controllerType)
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				switch (controllerType)
				{
				case ControllerType.Keyboard:
					this.hasKeyboard = false;
					return;
				case ControllerType.Mouse:
					this.hasMouse = false;
					return;
				case ControllerType.Joystick:
					this.vrpSDpgcEjaYygaQXtttQpffxRDd();
					return;
				default:
					if (controllerType != ControllerType.Custom)
					{
						throw new NotImplementedException();
					}
					this.EhgXCZnjDfInuKutMyHpcbkvMPPw();
					return;
				}
			}

			// Token: 0x06000EFD RID: 3837 RVA: 0x0001C4DC File Offset: 0x0001A6DC
			public void ClearAllControllers()
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				this.vrpSDpgcEjaYygaQXtttQpffxRDd();
				this.EhgXCZnjDfInuKutMyHpcbkvMPPw();
				this.hasMouse = false;
				this.hasKeyboard = false;
			}

			// Token: 0x06000EFE RID: 3838 RVA: 0x00062254 File Offset: 0x00060454
			public Controller GetLastActiveController()
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				Controller controller = null;
				double num = 0.0;
				this.ieKXjBsXjfIgkhPGoeoQGWovDqzU(ControllerType.Joystick, ref controller, ref num);
				if (this.jkeULTpYOHLrCdgMUFJOhObJGXjbA && this.PDtIXBNbEiYhpxvybnWJAWRjDcnH > num)
				{
					controller = this.Mouse;
					num = this.PDtIXBNbEiYhpxvybnWJAWRjDcnH;
				}
				if (this.GzuXLZfWiihhSKVRcgEudfJMIlzp && this.THHvMtYbYJMLByansckvAuUGbSXSA > num)
				{
					controller = this.Keyboard;
					num = this.THHvMtYbYJMLByansckvAuUGbSXSA;
				}
				this.ieKXjBsXjfIgkhPGoeoQGWovDqzU(ControllerType.Custom, ref controller, ref num);
				return controller;
			}

			// Token: 0x06000EFF RID: 3839 RVA: 0x000622E0 File Offset: 0x000604E0
			public Controller GetLastActiveController(ControllerType controllerType)
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				Controller controller = null;
				double num = 0.0;
				switch (controllerType)
				{
				case ControllerType.Keyboard:
					if (this.GzuXLZfWiihhSKVRcgEudfJMIlzp && this.THHvMtYbYJMLByansckvAuUGbSXSA > 0.0)
					{
						return this.Keyboard;
					}
					return controller;
				case ControllerType.Mouse:
					if (this.jkeULTpYOHLrCdgMUFJOhObJGXjbA && this.PDtIXBNbEiYhpxvybnWJAWRjDcnH > 0.0)
					{
						return this.Mouse;
					}
					return controller;
				case ControllerType.Joystick:
					break;
				default:
					if (controllerType != ControllerType.Custom)
					{
						throw new NotImplementedException();
					}
					break;
				}
				this.ieKXjBsXjfIgkhPGoeoQGWovDqzU(controllerType, ref controller, ref num);
				return controller;
			}

			// Token: 0x06000F00 RID: 3840 RVA: 0x00062384 File Offset: 0x00060584
			private void ieKXjBsXjfIgkhPGoeoQGWovDqzU(ControllerType A_1, ref Controller A_2, ref double A_3)
			{
				Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
				int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
				for (int i = 0; i < num; i++)
				{
					double num2 = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).uorfYguwDDLEyYqscGyPQXbZMNzm;
					if (num2 > A_3)
					{
						A_2 = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA;
						A_3 = num2;
					}
				}
			}

			// Token: 0x06000F01 RID: 3841 RVA: 0x0001C512 File Offset: 0x0001A712
			public Controller GetLastActiveController<T>() where T : Controller
			{
				return this.GetLastActiveController(HlJJhrOCNRZFbalBBztYxXocpltn.SAIzpTvsQdYzteoYEwKwiqZujIEA<T>());
			}

			// Token: 0x06000F02 RID: 3842 RVA: 0x0001C51F File Offset: 0x0001A71F
			public void AddLastActiveControllerChangedDelegate(PlayerActiveControllerChangedDelegate callback)
			{
				if (!ReInput.isReady)
				{
					return;
				}
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.iFDPSaVVHLvQoHkzYcSBiwchugxOA.yqPlEUJmqHJxdCajCGPHBjPfqiVN(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc, callback);
			}

			// Token: 0x06000F03 RID: 3843 RVA: 0x000623D4 File Offset: 0x000605D4
			public void AddLastActiveControllerChangedDelegate(PlayerActiveControllerChangedDelegate callback, ControllerType controllerType)
			{
				if (!ReInput.isReady)
				{
					return;
				}
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.iFDPSaVVHLvQoHkzYcSBiwchugxOA.yqPlEUJmqHJxdCajCGPHBjPfqiVN(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc, callback, controllerType);
			}

			// Token: 0x06000F04 RID: 3844 RVA: 0x0001C55F File Offset: 0x0001A75F
			public void RemoveLastActiveControllerChangedDelegate(PlayerActiveControllerChangedDelegate callback)
			{
				if (!ReInput.isReady)
				{
					return;
				}
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.iFDPSaVVHLvQoHkzYcSBiwchugxOA.wsoQuPtgcJyYWbLiKiRMPNnQiaio(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc, callback);
			}

			// Token: 0x06000F05 RID: 3845 RVA: 0x00062420 File Offset: 0x00060620
			public void RemoveLastActiveControllerChangedDelegate(PlayerActiveControllerChangedDelegate callback, ControllerType controllerType)
			{
				if (!ReInput.isReady)
				{
					return;
				}
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.iFDPSaVVHLvQoHkzYcSBiwchugxOA.wsoQuPtgcJyYWbLiKiRMPNnQiaio(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc, callback, controllerType);
			}

			// Token: 0x06000F06 RID: 3846 RVA: 0x0001C59F File Offset: 0x0001A79F
			public void ClearLastActiveControllerChangedDelegates()
			{
				if (!ReInput.isReady)
				{
					return;
				}
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.iFDPSaVVHLvQoHkzYcSBiwchugxOA.HysGtQfXXsaUdojGCZdmfUgtcFJT(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc);
			}

			// Token: 0x06000F07 RID: 3847 RVA: 0x0006246C File Offset: 0x0006066C
			public Controller GetFirstControllerWithTemplate(Guid templateTypeGuid)
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
				for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
				{
					Controller controller = this.RxvvSVwLXxfrEXLIlMjzgKvKFUGaA<Guid>(this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i).qObjmOgjslXFJfPpZEpfkQcUwLBr, Controller.hndrZWxCrbzENUfKohzZwAAWrPzs, templateTypeGuid);
					if (controller != null)
					{
						return controller;
					}
				}
				return null;
			}

			// Token: 0x06000F08 RID: 3848 RVA: 0x000624D0 File Offset: 0x000606D0
			public Controller GetFirstControllerWithTemplate(Type templateType)
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
				for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
				{
					Controller controller = this.RxvvSVwLXxfrEXLIlMjzgKvKFUGaA<Type>(this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i).qObjmOgjslXFJfPpZEpfkQcUwLBr, Controller.NGmnGdqNKzVwoKJwTYAQXCOvsIYb, templateType);
					if (controller != null)
					{
						return controller;
					}
				}
				return null;
			}

			// Token: 0x06000F09 RID: 3849 RVA: 0x0001C5DE File Offset: 0x0001A7DE
			public Controller GetFirstControllerWithTemplate<T>() where T : class
			{
				return this.GetFirstControllerWithTemplate(typeof(T));
			}

			// Token: 0x06000F0A RID: 3850 RVA: 0x0001C5F0 File Offset: 0x0001A7F0
			public IList<TInterface> GetControllerTemplates<TInterface>() where TInterface : IControllerTemplate
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return EmptyObjects<TInterface>.EmptyReadOnlyIListT;
				}
				return this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.xeaaMXRduwbNwHwykabZMzHxfShH<TInterface>();
			}

			// Token: 0x06000F0B RID: 3851 RVA: 0x00062534 File Offset: 0x00060734
			private Controller RxvvSVwLXxfrEXLIlMjzgKvKFUGaA<\u0001>(ControllerType A_1, Func<Controller, \u0001, bool> A_2, \u0001 A_3)
			{
				switch (A_1)
				{
				case ControllerType.Keyboard:
					if (this.GzuXLZfWiihhSKVRcgEudfJMIlzp && A_2.Invoke(this.Keyboard, A_3))
					{
						return this.Keyboard;
					}
					return null;
				case ControllerType.Mouse:
					if (this.jkeULTpYOHLrCdgMUFJOhObJGXjbA && A_2.Invoke(this.Mouse, A_3))
					{
						return this.Mouse;
					}
					return null;
				case ControllerType.Joystick:
				{
					int joystickCount = this.joystickCount;
					IList<Joystick> joysticks = this.Joysticks;
					for (int i = 0; i < joystickCount; i++)
					{
						if (A_2.Invoke(joysticks[i], A_3))
						{
							return joysticks[i];
						}
					}
					return null;
				}
				default:
				{
					if (A_1 != ControllerType.Custom)
					{
						throw new NotImplementedException();
					}
					int customControllerCount = this.customControllerCount;
					IList<CustomController> customControllers = this.CustomControllers;
					for (int j = 0; j < customControllerCount; j++)
					{
						if (A_2.Invoke(customControllers[j], A_3))
						{
							return customControllers[j];
						}
					}
					return null;
				}
				}
			}

			// Token: 0x06000F0C RID: 3852 RVA: 0x00062614 File Offset: 0x00060814
			internal void ghcFXaeluEzFoqotslqiBdlfTausB()
			{
				for (int i = 0; i < this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
				{
					this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i).XAirnyQMgVEOfKycQSuOAyFtPbzG();
				}
				this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Keyboard).CPLqnglmlXPpwqAEdgAzOUMPrHtj(new Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<Keyboard, KeyboardMap>.LFLdlCfArBbkZJmAhmaIuUGJcANV(ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.JHZZMWLFCfcovoLyOlyeqMGjZxfE, new kydvEFJhKrjRITsJqSgaMLhYJyHh<KeyboardMap>(0)));
				this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Mouse).CPLqnglmlXPpwqAEdgAzOUMPrHtj(new Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<Mouse, MouseMap>.LFLdlCfArBbkZJmAhmaIuUGJcANV(ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.yQBdwufzHtAbKxVlCqkxHvqBTfpA, new kydvEFJhKrjRITsJqSgaMLhYJyHh<MouseMap>(0)));
				this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.XAirnyQMgVEOfKycQSuOAyFtPbzG();
				this.THHvMtYbYJMLByansckvAuUGbSXSA = 0.0;
				this.PDtIXBNbEiYhpxvybnWJAWRjDcnH = 0.0;
				this.maps.ghcFXaeluEzFoqotslqiBdlfTausB();
			}

			// Token: 0x06000F0D RID: 3853 RVA: 0x000626C8 File Offset: 0x000608C8
			internal double vbFgOtuwGHIwPBYTscXHquvtgEvtA(int A_1)
			{
				Player.ControllerHelper.NutFsIdRyYnFNOWdSgsxvfamhKpt.xckuOdsaXSTuTcdhxIryqKXtbzYv xckuOdsaXSTuTcdhxIryqKXtbzYv = this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.goZSKTlqNMpceFYwZgATMyxYugrQ(A_1);
				if (xckuOdsaXSTuTcdhxIryqKXtbzYv == null)
				{
					return -1.0;
				}
				return xckuOdsaXSTuTcdhxIryqKXtbzYv.FUQDFCeuLLDUZRyjVGqQBPzUoRiWA;
			}

			// Token: 0x06000F0E RID: 3854 RVA: 0x000626F8 File Offset: 0x000608F8
			internal void fnEpSvDpKrBfshGjfmavVeTzJKAt(Joystick A_1, bool A_2)
			{
				if (A_1 == null)
				{
					return;
				}
				Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Joystick);
				if (iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oirkpidGrGGBVBwILhlOiBoRmAJx(A_1.id))
				{
					return;
				}
				if (A_2)
				{
					ReInput.controllers.RemoveJoystickFromAllPlayers(A_1, true);
				}
				Player.ControllerHelper.NutFsIdRyYnFNOWdSgsxvfamhKpt.xckuOdsaXSTuTcdhxIryqKXtbzYv xckuOdsaXSTuTcdhxIryqKXtbzYv = this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.goZSKTlqNMpceFYwZgATMyxYugrQ(A_1.id);
				Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<Joystick, JoystickMap>.LFLdlCfArBbkZJmAhmaIuUGJcANV lfldlCfArBbkZJmAhmaIuUGJcANV;
				if (xckuOdsaXSTuTcdhxIryqKXtbzYv != null && xckuOdsaXSTuTcdhxIryqKXtbzYv.ZbipOggctlfwHxEWpCkGjWzOEMLo != null)
				{
					lfldlCfArBbkZJmAhmaIuUGJcANV = new Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<Joystick, JoystickMap>.LFLdlCfArBbkZJmAhmaIuUGJcANV(A_1, xckuOdsaXSTuTcdhxIryqKXtbzYv.ZbipOggctlfwHxEWpCkGjWzOEMLo);
				}
				else
				{
					kydvEFJhKrjRITsJqSgaMLhYJyHh<JoystickMap> kydvEFJhKrjRITsJqSgaMLhYJyHh = this.maps.aLkWRCJevWCTKPruKFXivuuwVBf(A_1, true);
					if (kydvEFJhKrjRITsJqSgaMLhYJyHh == null)
					{
						kydvEFJhKrjRITsJqSgaMLhYJyHh = new kydvEFJhKrjRITsJqSgaMLhYJyHh<JoystickMap>(A_1.id);
					}
					lfldlCfArBbkZJmAhmaIuUGJcANV = new Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<Joystick, JoystickMap>.LFLdlCfArBbkZJmAhmaIuUGJcANV(A_1, kydvEFJhKrjRITsJqSgaMLhYJyHh);
				}
				iqfmSQKbOBNeSBsHzBDKnbOzxlFB.CPLqnglmlXPpwqAEdgAzOUMPrHtj(lfldlCfArBbkZJmAhmaIuUGJcANV);
				this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.XDkWtdIRpYmqsRLMnYYZFeZOYzGh(lfldlCfArBbkZJmAhmaIuUGJcANV);
				this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.xFktdDKxyAvLPKkcFFjasedljYGB(A_1);
				this.maps.layoutManager.Apply();
				if (this.PSiPFOpnNMTXwAckCQylyxGrfDlU.Count > 0)
				{
					this.PSiPFOpnNMTXwAckCQylyxGrfDlU.Invoke(new ControllerAssignmentChangedEventArgs(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.id, A_1.id, ControllerType.Joystick, true));
				}
			}

			// Token: 0x06000F0F RID: 3855 RVA: 0x000627E8 File Offset: 0x000609E8
			internal void fnEpSvDpKrBfshGjfmavVeTzJKAt(int A_1, bool A_2)
			{
				Joystick joystick = ReInput.controllers.GetJoystick(A_1);
				if (joystick == null)
				{
					return;
				}
				this.fnEpSvDpKrBfshGjfmavVeTzJKAt(joystick, A_2);
			}

			// Token: 0x06000F10 RID: 3856 RVA: 0x00062810 File Offset: 0x00060A10
			internal void BtjfavjwnYkWdEtcQwJmQcxaozGN(int A_1)
			{
				Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Joystick);
				if (!iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oirkpidGrGGBVBwILhlOiBoRmAJx(A_1))
				{
					return;
				}
				Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<Joystick, JoystickMap>.LFLdlCfArBbkZJmAhmaIuUGJcANV lfldlCfArBbkZJmAhmaIuUGJcANV = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.GLZwhBvxtSPdPZNMQYPcpByWaHpC(A_1) as Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<Joystick, JoystickMap>.LFLdlCfArBbkZJmAhmaIuUGJcANV;
				if (lfldlCfArBbkZJmAhmaIuUGJcANV != null)
				{
					this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.XDkWtdIRpYmqsRLMnYYZFeZOYzGh(lfldlCfArBbkZJmAhmaIuUGJcANV);
				}
				iqfmSQKbOBNeSBsHzBDKnbOzxlFB.vbAIBnhNPBBbpmleeRMDbxTDnRKeA(A_1);
				Joystick joystick = ReInput.controllers.GetJoystick(A_1);
				this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.OPMxMSwYLOJSYSrrSqsyllVdkTHr(joystick);
				if (this.ADQBMBSREaonBANIxceovENEjaABA.Count > 0)
				{
					this.ADQBMBSREaonBANIxceovENEjaABA.Invoke(new ControllerAssignmentChangedEventArgs(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.id, joystick.id, ControllerType.Joystick, false));
				}
			}

			// Token: 0x06000F11 RID: 3857 RVA: 0x0001C61C File Offset: 0x0001A81C
			internal void BtjfavjwnYkWdEtcQwJmQcxaozGN(Joystick A_1)
			{
				if (A_1 == null)
				{
					return;
				}
				this.BtjfavjwnYkWdEtcQwJmQcxaozGN(A_1.id);
			}

			// Token: 0x06000F12 RID: 3858 RVA: 0x000628A0 File Offset: 0x00060AA0
			internal void vrpSDpgcEjaYygaQXtttQpffxRDd()
			{
				Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Joystick);
				for (int i = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL - 1; i >= 0; i--)
				{
					this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.XDkWtdIRpYmqsRLMnYYZFeZOYzGh(iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i) as Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<Joystick, JoystickMap>.LFLdlCfArBbkZJmAhmaIuUGJcANV);
					this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.OPMxMSwYLOJSYSrrSqsyllVdkTHr(iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA);
					int id = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id;
					iqfmSQKbOBNeSBsHzBDKnbOzxlFB.MidOEmnvnVXRyPPsmsoZOdVQHIuk(i);
					if (this.ADQBMBSREaonBANIxceovENEjaABA.Count > 0)
					{
						this.ADQBMBSREaonBANIxceovENEjaABA.Invoke(new ControllerAssignmentChangedEventArgs(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.id, id, ControllerType.Joystick, false));
					}
				}
				iqfmSQKbOBNeSBsHzBDKnbOzxlFB.XAirnyQMgVEOfKycQSuOAyFtPbzG();
			}

			// Token: 0x06000F13 RID: 3859 RVA: 0x00062948 File Offset: 0x00060B48
			internal void hOMczTHDZDbLGUnXKQZBIzUngiIvA(CustomController A_1, bool A_2)
			{
				if (A_1 == null)
				{
					return;
				}
				Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Custom);
				if (iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oirkpidGrGGBVBwILhlOiBoRmAJx(A_1.id))
				{
					return;
				}
				if (A_2)
				{
					ReInput.controllers.RemoveCustomControllerFromAllPlayers(A_1, true);
				}
				kydvEFJhKrjRITsJqSgaMLhYJyHh<CustomControllerMap> kydvEFJhKrjRITsJqSgaMLhYJyHh = this.maps.jfMWjGkSaPQXgeHdGVumDLRQqStI(A_1, true);
				if (kydvEFJhKrjRITsJqSgaMLhYJyHh == null)
				{
					kydvEFJhKrjRITsJqSgaMLhYJyHh = new kydvEFJhKrjRITsJqSgaMLhYJyHh<CustomControllerMap>(A_1.id);
				}
				Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<CustomController, CustomControllerMap>.LFLdlCfArBbkZJmAhmaIuUGJcANV lfldlCfArBbkZJmAhmaIuUGJcANV = new Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<CustomController, CustomControllerMap>.LFLdlCfArBbkZJmAhmaIuUGJcANV(A_1, kydvEFJhKrjRITsJqSgaMLhYJyHh);
				iqfmSQKbOBNeSBsHzBDKnbOzxlFB.CPLqnglmlXPpwqAEdgAzOUMPrHtj(lfldlCfArBbkZJmAhmaIuUGJcANV);
				this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.xFktdDKxyAvLPKkcFFjasedljYGB(A_1);
				this.maps.layoutManager.Apply();
				if (this.PSiPFOpnNMTXwAckCQylyxGrfDlU.Count > 0)
				{
					this.PSiPFOpnNMTXwAckCQylyxGrfDlU.Invoke(new ControllerAssignmentChangedEventArgs(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.id, A_1.id, ControllerType.Custom, true));
				}
			}

			// Token: 0x06000F14 RID: 3860 RVA: 0x00062A00 File Offset: 0x00060C00
			internal void hOMczTHDZDbLGUnXKQZBIzUngiIvA(int A_1, bool A_2)
			{
				CustomController customController = ReInput.controllers.GetCustomController(A_1);
				if (customController == null)
				{
					return;
				}
				this.hOMczTHDZDbLGUnXKQZBIzUngiIvA(customController, A_2);
			}

			// Token: 0x06000F15 RID: 3861 RVA: 0x00062A28 File Offset: 0x00060C28
			internal void zgUCnjxSJFTGmPWWGrCwitvxtgad(int A_1)
			{
				Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Custom);
				if (!iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oirkpidGrGGBVBwILhlOiBoRmAJx(A_1))
				{
					return;
				}
				iqfmSQKbOBNeSBsHzBDKnbOzxlFB.GLZwhBvxtSPdPZNMQYPcpByWaHpC(A_1);
				iqfmSQKbOBNeSBsHzBDKnbOzxlFB.vbAIBnhNPBBbpmleeRMDbxTDnRKeA(A_1);
				CustomController customController = ReInput.controllers.GetCustomController(A_1);
				this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.OPMxMSwYLOJSYSrrSqsyllVdkTHr(customController);
				if (this.ADQBMBSREaonBANIxceovENEjaABA.Count > 0)
				{
					this.ADQBMBSREaonBANIxceovENEjaABA.Invoke(new ControllerAssignmentChangedEventArgs(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.id, customController.id, ControllerType.Custom, false));
				}
			}

			// Token: 0x06000F16 RID: 3862 RVA: 0x0001C62E File Offset: 0x0001A82E
			internal void zgUCnjxSJFTGmPWWGrCwitvxtgad(CustomController A_1)
			{
				if (A_1 == null)
				{
					return;
				}
				this.zgUCnjxSJFTGmPWWGrCwitvxtgad(A_1.id);
			}

			// Token: 0x06000F17 RID: 3863 RVA: 0x00062AA8 File Offset: 0x00060CA8
			internal void EhgXCZnjDfInuKutMyHpcbkvMPPw()
			{
				Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Custom);
				for (int i = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL - 1; i >= 0; i--)
				{
					this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.OPMxMSwYLOJSYSrrSqsyllVdkTHr(iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA);
					int id = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id;
					iqfmSQKbOBNeSBsHzBDKnbOzxlFB.MidOEmnvnVXRyPPsmsoZOdVQHIuk(i);
					if (this.ADQBMBSREaonBANIxceovENEjaABA.Count > 0)
					{
						this.ADQBMBSREaonBANIxceovENEjaABA.Invoke(new ControllerAssignmentChangedEventArgs(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.id, id, ControllerType.Custom, false));
					}
				}
				iqfmSQKbOBNeSBsHzBDKnbOzxlFB.XAirnyQMgVEOfKycQSuOAyFtPbzG();
			}

			// Token: 0x06000F18 RID: 3864 RVA: 0x00062B3C File Offset: 0x00060D3C
			internal CustomController iVWctTldefefEyMgfQbAFrzOguLn(int A_1)
			{
				CustomController customController = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.iFDPSaVVHLvQoHkzYcSBiwchugxOA.iVWctTldefefEyMgfQbAFrzOguLn(A_1);
				if (customController == null)
				{
					return null;
				}
				this.hOMczTHDZDbLGUnXKQZBIzUngiIvA(customController, false);
				return customController;
			}

			// Token: 0x06000F19 RID: 3865 RVA: 0x0001C640 File Offset: 0x0001A840
			internal void LXYblxgxQVnogcZcZsIKVXDycyeW(Action<bool, int, int> A_1)
			{
				this.AHocCJxFYLhJMRjOYXKbQIioVdxs<Joystick, JoystickMap>(ControllerType.Joystick, A_1);
			}

			// Token: 0x06000F1A RID: 3866 RVA: 0x00062B6C File Offset: 0x00060D6C
			internal void uVtoRNzIwkoFXINGbsjpeluDfmWAA(Keyboard A_1, NkTDOhsgLEZTrfKweAKBwpHoqAJ A_2, Action<bool, int, int> A_3)
			{
				if (!this.GzuXLZfWiihhSKVRcgEudfJMIlzp || !A_1.enabled)
				{
					return;
				}
				qHJVPOhKZcBxaZeivjQaaDvOEwWK ejsoVHsHILlBWcFckViIXeCAffre = HHUgoGscljksMCrhxeFKtowFweVp.EjsoVHsHILlBWcFckViIXeCAffre;
				bool flag = false;
				KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Keyboard).GLZwhBvxtSPdPZNMQYPcpByWaHpC(0).ZbipOggctlfwHxEWpCkGjWzOEMLo;
				int num = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
				for (int i = 0; i < num; i++)
				{
					KeyboardMap keyboardMap = (KeyboardMap)kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
					if (keyboardMap.enabled)
					{
						AList<ActionElementMap> alist = keyboardMap.lTilxJeikQpexWaOkiMyZsCwvQsv;
						int count = alist._count;
						for (int j = 0; j < count; j++)
						{
							ActionElementMap actionElementMap = alist._items[j];
							if (actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg)
							{
								int actionId = actionElementMap._actionId;
								bool flag2 = actionElementMap._modifierKey1 != ModifierKey.None || actionElementMap._modifierKey2 != ModifierKey.None || actionElementMap._modifierKey3 > ModifierKey.None;
								KeyboardKeyCode keyboardKeyCode = actionElementMap._keyboardKeyCode;
								bool flag3 = false;
								ModifierKeyFlags modifierKeyFlags;
								ButtonStateFlags buttonStateFlags;
								if (flag2)
								{
									modifierKeyFlags = actionElementMap.modifierKeyFlags;
									hPCMdqNysxGmTqHnhsoweeYEmpIv hPCMdqNysxGmTqHnhsoweeYEmpIv;
									if (A_1.kgfYlqQHkOqgWYnFFpXBQKTQqZNA(keyboardKeyCode, modifierKeyFlags))
									{
										if (A_2.tvJGSAtWiWgKfKMEfvUQHWQFjZCX(keyboardKeyCode, modifierKeyFlags))
										{
											goto IL_0170;
										}
										hPCMdqNysxGmTqHnhsoweeYEmpIv = hPCMdqNysxGmTqHnhsoweeYEmpIv.zGwDmtaXxZbcLfHBruumaeCulPbnA(actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc);
										hPCMdqNysxGmTqHnhsoweeYEmpIv.AcWgrJtVEVncSrEyixHVPKhekuHN(ReInput.currentUpdateLoop, true);
										flag3 = true;
									}
									else
									{
										hPCMdqNysxGmTqHnhsoweeYEmpIv = hPCMdqNysxGmTqHnhsoweeYEmpIv.oNHNubInoGitzwOlOULiTvgmhrEQ(actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc);
										if (hPCMdqNysxGmTqHnhsoweeYEmpIv == null)
										{
											goto IL_0170;
										}
									}
									buttonStateFlags = hPCMdqNysxGmTqHnhsoweeYEmpIv.OczBVPkJRIGnrtlUKHPAzbqVGkKJ(true);
								}
								else
								{
									modifierKeyFlags = ModifierKeyFlags.None;
									buttonStateFlags = A_1.EhOIcvjPKJgeWFWNEAJRQEmrcEdgA(actionElementMap.KqwXGEWavZsSiXfNxwxbVwhwPtzs);
								}
								if (buttonStateFlags != ButtonStateFlags.Off && (flag3 || !A_2.tvJGSAtWiWgKfKMEfvUQHWQFjZCX(keyboardKeyCode, modifierKeyFlags)))
								{
									Player.ControllerHelper.pJZBWWGrTtHPZsKTQJIXjexFWEYIA(A_1, keyboardMap, actionElementMap, ejsoVHsHILlBWcFckViIXeCAffre, buttonStateFlags);
									A_3.Invoke(true, this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId);
									flag = true;
									goto IL_01AB;
								}
								IL_0170:
								if (ejsoVHsHILlBWcFckViIXeCAffre.tkanFLmeRPeexFzEtxjzudHDkIbNA != 0f)
								{
									ejsoVHsHILlBWcFckViIXeCAffre.tkanFLmeRPeexFzEtxjzudHDkIbNA = 0f;
								}
								if (ejsoVHsHILlBWcFckViIXeCAffre.PXvQIySLtXCgpdsIucWYmFbzaRueA != ButtonStateFlags.Off)
								{
									ejsoVHsHILlBWcFckViIXeCAffre.PXvQIySLtXCgpdsIucWYmFbzaRueA = ButtonStateFlags.Off;
								}
								A_3.Invoke(false, this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId);
							}
							IL_01AB:;
						}
					}
				}
				if (flag)
				{
					this.THHvMtYbYJMLByansckvAuUGbSXSA = ReInput.unscaledTime;
				}
			}

			// Token: 0x06000F1B RID: 3867 RVA: 0x00062D50 File Offset: 0x00060F50
			private static void pJZBWWGrTtHPZsKTQJIXjexFWEYIA(Keyboard A_0, ControllerMap A_1, ActionElementMap A_2, qHJVPOhKZcBxaZeivjQaaDvOEwWK A_3, ButtonStateFlags A_4)
			{
				float num = (((A_4 & ButtonStateFlags.On) != ButtonStateFlags.Off) ? 1f : 0f);
				if (num != 0f && A_2._axisContribution == Pole.Negative)
				{
					num *= -1f;
				}
				A_3.tkanFLmeRPeexFzEtxjzudHDkIbNA = num;
				A_3.PXvQIySLtXCgpdsIucWYmFbzaRueA = A_4;
				A_3.RSWmlfbhZHOlNoAFouVXPmljbOsJA = A_0;
				A_3.qObjmOgjslXFJfPpZEpfkQcUwLBr = ControllerType.Keyboard;
				A_3.DPFNZeHgCAdhNLpdBOojEJNdIkGcA = ControllerElementType.Button;
				A_3.JCAEHmepPZPUPNoSSDwPfUThWOuB = A_2;
				A_3.hOlhIBolmMmsCcowOfkkCMsEhYxH = A_1;
				if (A_3.MhAgKoPhwMgSWsQWLotuRQRmMPwP)
				{
					A_3.MhAgKoPhwMgSWsQWLotuRQRmMPwP = false;
				}
				if (A_3.fhCPoXpeZpYyQyNVMCzRXrbzIcKy)
				{
					A_3.fhCPoXpeZpYyQyNVMCzRXrbzIcKy = false;
				}
			}

			// Token: 0x06000F1C RID: 3868 RVA: 0x00062DDC File Offset: 0x00060FDC
			internal void xBJUqSdmMYGJvFhGWNtvAbYLinIDb(Mouse A_1, Action<bool, int, int> A_2)
			{
				if (!this.jkeULTpYOHLrCdgMUFJOhObJGXjbA || !A_1.enabled)
				{
					return;
				}
				KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Mouse).GLZwhBvxtSPdPZNMQYPcpByWaHpC(0).ZbipOggctlfwHxEWpCkGjWzOEMLo;
				qHJVPOhKZcBxaZeivjQaaDvOEwWK ejsoVHsHILlBWcFckViIXeCAffre = HHUgoGscljksMCrhxeFKtowFweVp.EjsoVHsHILlBWcFckViIXeCAffre;
				bool flag = false;
				int num = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
				for (int i = 0; i < num; i++)
				{
					MouseMap mouseMap = (MouseMap)kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
					if (mouseMap.enabled)
					{
						AList<ActionElementMap> alist = mouseMap.UWwYbLncqUyvftDOAICeceHqNGFrA;
						if (alist != null)
						{
							int count = alist._count;
							for (int j = 0; j < count; j++)
							{
								ActionElementMap actionElementMap = alist._items[j];
								if (actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg && actionElementMap._elementType == ControllerElementType.Axis)
								{
									int actionId = actionElementMap._actionId;
									float num2;
									if (A_1.tKdnOZdtlHvpRvXMdGlykwGzzcsd(actionElementMap, actionId, true, false, out num2))
									{
										if (num2 == 0f)
										{
											float num3;
											A_1.tKdnOZdtlHvpRvXMdGlykwGzzcsd(actionElementMap, actionId, true, true, out num3);
											if (num3 == 0f)
											{
												A_2.Invoke(false, this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId);
												goto IL_0155;
											}
										}
										ejsoVHsHILlBWcFckViIXeCAffre.tkanFLmeRPeexFzEtxjzudHDkIbNA = num2;
										ejsoVHsHILlBWcFckViIXeCAffre.RSWmlfbhZHOlNoAFouVXPmljbOsJA = A_1;
										ejsoVHsHILlBWcFckViIXeCAffre.qObjmOgjslXFJfPpZEpfkQcUwLBr = ControllerType.Mouse;
										ejsoVHsHILlBWcFckViIXeCAffre.DPFNZeHgCAdhNLpdBOojEJNdIkGcA = ControllerElementType.Axis;
										ejsoVHsHILlBWcFckViIXeCAffre.JCAEHmepPZPUPNoSSDwPfUThWOuB = actionElementMap;
										ejsoVHsHILlBWcFckViIXeCAffre.hOlhIBolmMmsCcowOfkkCMsEhYxH = mouseMap;
										if (ejsoVHsHILlBWcFckViIXeCAffre.fhCPoXpeZpYyQyNVMCzRXrbzIcKy)
										{
											ejsoVHsHILlBWcFckViIXeCAffre.fhCPoXpeZpYyQyNVMCzRXrbzIcKy = false;
										}
										if (ejsoVHsHILlBWcFckViIXeCAffre.VUAURzgYItUJxhbjSfthpVWNwKbC != AxisCoordinateMode.Relative)
										{
											ejsoVHsHILlBWcFckViIXeCAffre.VUAURzgYItUJxhbjSfthpVWNwKbC = AxisCoordinateMode.Relative;
										}
										A_2.Invoke(true, this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId);
										flag = true;
									}
								}
								IL_0155:;
							}
						}
						AList<ActionElementMap> alist2 = mouseMap.lTilxJeikQpexWaOkiMyZsCwvQsv;
						if (alist2 != null)
						{
							int count2 = alist2._count;
							for (int k = 0; k < count2; k++)
							{
								ActionElementMap actionElementMap2 = alist2._items[k];
								if (actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg && actionElementMap2._elementType == ControllerElementType.Button)
								{
									int actionId2 = actionElementMap2._actionId;
									float num4;
									if (A_1.RltKHyChtsftmkkpzbPNflXyNFnL(actionElementMap2, actionId2, out num4, out ejsoVHsHILlBWcFckViIXeCAffre.MhAgKoPhwMgSWsQWLotuRQRmMPwP))
									{
										ButtonStateFlags buttonStateFlags = A_1.EhOIcvjPKJgeWFWNEAJRQEmrcEdgA(actionElementMap2.KqwXGEWavZsSiXfNxwxbVwhwPtzs);
										if (buttonStateFlags == ButtonStateFlags.Off)
										{
											A_2.Invoke(false, this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId2);
										}
										else
										{
											ejsoVHsHILlBWcFckViIXeCAffre.tkanFLmeRPeexFzEtxjzudHDkIbNA = num4;
											ejsoVHsHILlBWcFckViIXeCAffre.PXvQIySLtXCgpdsIucWYmFbzaRueA = buttonStateFlags;
											ejsoVHsHILlBWcFckViIXeCAffre.RSWmlfbhZHOlNoAFouVXPmljbOsJA = A_1;
											ejsoVHsHILlBWcFckViIXeCAffre.qObjmOgjslXFJfPpZEpfkQcUwLBr = ControllerType.Mouse;
											ejsoVHsHILlBWcFckViIXeCAffre.DPFNZeHgCAdhNLpdBOojEJNdIkGcA = ControllerElementType.Button;
											ejsoVHsHILlBWcFckViIXeCAffre.JCAEHmepPZPUPNoSSDwPfUThWOuB = actionElementMap2;
											ejsoVHsHILlBWcFckViIXeCAffre.hOlhIBolmMmsCcowOfkkCMsEhYxH = mouseMap;
											if (ejsoVHsHILlBWcFckViIXeCAffre.MhAgKoPhwMgSWsQWLotuRQRmMPwP)
											{
												ejsoVHsHILlBWcFckViIXeCAffre.MhAgKoPhwMgSWsQWLotuRQRmMPwP = false;
											}
											if (ejsoVHsHILlBWcFckViIXeCAffre.fhCPoXpeZpYyQyNVMCzRXrbzIcKy)
											{
												ejsoVHsHILlBWcFckViIXeCAffre.fhCPoXpeZpYyQyNVMCzRXrbzIcKy = false;
											}
											A_2.Invoke(true, this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId2);
											flag = true;
										}
									}
								}
							}
						}
					}
				}
				if (flag)
				{
					this.PDtIXBNbEiYhpxvybnWJAWRjDcnH = ReInput.unscaledTime;
				}
			}

			// Token: 0x06000F1D RID: 3869 RVA: 0x0001C64A File Offset: 0x0001A84A
			internal void JVZFuZpXFwlRmPWZfsVQIATcNgRV(Action<bool, int, int> A_1)
			{
				this.AHocCJxFYLhJMRjOYXKbQIioVdxs<CustomController, CustomControllerMap>(ControllerType.Custom, A_1);
			}

			// Token: 0x06000F1E RID: 3870 RVA: 0x00063070 File Offset: 0x00061270
			private void AHocCJxFYLhJMRjOYXKbQIioVdxs<\u0001, \u0002>(ControllerType A_1, Action<bool, int, int> A_2) where \u0001 : ControllerWithAxes where \u0002 : ControllerMapWithAxes
			{
				Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<\u0001, \u0002> mysiARxhzFlOtreEkGtydQxVelwyA = (Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<\u0001, \u0002>)this.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
				qHJVPOhKZcBxaZeivjQaaDvOEwWK ejsoVHsHILlBWcFckViIXeCAffre = HHUgoGscljksMCrhxeFKtowFweVp.EjsoVHsHILlBWcFckViIXeCAffre;
				int num = mysiARxhzFlOtreEkGtydQxVelwyA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
				for (int i = 0; i < num; i++)
				{
					Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<\u0001, \u0002>.LFLdlCfArBbkZJmAhmaIuUGJcANV lfldlCfArBbkZJmAhmaIuUGJcANV = mysiARxhzFlOtreEkGtydQxVelwyA.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
					\u0001 rswmlfbhZHOlNoAFouVXPmljbOsJA = lfldlCfArBbkZJmAhmaIuUGJcANV.RSWmlfbhZHOlNoAFouVXPmljbOsJA;
					if (rswmlfbhZHOlNoAFouVXPmljbOsJA.enabled)
					{
						kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0002> zbipOggctlfwHxEWpCkGjWzOEMLo = lfldlCfArBbkZJmAhmaIuUGJcANV.ZbipOggctlfwHxEWpCkGjWzOEMLo;
						bool flag = false;
						int num2 = zbipOggctlfwHxEWpCkGjWzOEMLo.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < num2; j++)
						{
							\u0002 u = zbipOggctlfwHxEWpCkGjWzOEMLo.kjhvcpGBufIWOTrGucVztSzKqpxp(j);
							if (u.enabled)
							{
								AList<ActionElementMap> alist = u.UWwYbLncqUyvftDOAICeceHqNGFrA;
								if (alist != null)
								{
									int count = alist._count;
									for (int k = 0; k < count; k++)
									{
										ActionElementMap actionElementMap = alist._items[k];
										if (actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg && actionElementMap._elementType == ControllerElementType.Axis)
										{
											int actionId = actionElementMap._actionId;
											float num3;
											if (rswmlfbhZHOlNoAFouVXPmljbOsJA.tKdnOZdtlHvpRvXMdGlykwGzzcsd(actionElementMap, actionId, false, false, out num3))
											{
												if (num3 == 0f)
												{
													float num4;
													rswmlfbhZHOlNoAFouVXPmljbOsJA.tKdnOZdtlHvpRvXMdGlykwGzzcsd(actionElementMap, actionId, false, true, out num4);
													if (num4 == 0f)
													{
														A_2.Invoke(false, this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId);
														goto IL_01D8;
													}
												}
												ejsoVHsHILlBWcFckViIXeCAffre.tkanFLmeRPeexFzEtxjzudHDkIbNA = num3;
												ejsoVHsHILlBWcFckViIXeCAffre.RSWmlfbhZHOlNoAFouVXPmljbOsJA = rswmlfbhZHOlNoAFouVXPmljbOsJA;
												ejsoVHsHILlBWcFckViIXeCAffre.qObjmOgjslXFJfPpZEpfkQcUwLBr = A_1;
												ejsoVHsHILlBWcFckViIXeCAffre.DPFNZeHgCAdhNLpdBOojEJNdIkGcA = ControllerElementType.Axis;
												ejsoVHsHILlBWcFckViIXeCAffre.JCAEHmepPZPUPNoSSDwPfUThWOuB = actionElementMap;
												ejsoVHsHILlBWcFckViIXeCAffre.hOlhIBolmMmsCcowOfkkCMsEhYxH = u;
												ejsoVHsHILlBWcFckViIXeCAffre.fhCPoXpeZpYyQyNVMCzRXrbzIcKy = rswmlfbhZHOlNoAFouVXPmljbOsJA.calibrationMap.Axes[actionElementMap.KqwXGEWavZsSiXfNxwxbVwhwPtzs].applyRangeCalibration;
												HardwareAxisInfo lvfJqOLIbTPMOoCLtuLbRVmWCilB = rswmlfbhZHOlNoAFouVXPmljbOsJA.Axes[actionElementMap.elementIndex].LvfJqOLIbTPMOoCLtuLbRVmWCilB;
												ejsoVHsHILlBWcFckViIXeCAffre.VUAURzgYItUJxhbjSfthpVWNwKbC = ((lvfJqOLIbTPMOoCLtuLbRVmWCilB != null) ? lvfJqOLIbTPMOoCLtuLbRVmWCilB._dataFormat : AxisCoordinateMode.Absolute);
												A_2.Invoke(true, this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId);
												flag = true;
											}
										}
										IL_01D8:;
									}
								}
								AList<ActionElementMap> alist2 = u.lTilxJeikQpexWaOkiMyZsCwvQsv;
								if (alist2 != null)
								{
									int count2 = alist2._count;
									for (int l = 0; l < count2; l++)
									{
										ActionElementMap actionElementMap2 = alist2._items[l];
										if (actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg && actionElementMap2._elementType == ControllerElementType.Button)
										{
											int actionId2 = actionElementMap2._actionId;
											float num5 = 0f;
											int kqwXGEWavZsSiXfNxwxbVwhwPtzs = actionElementMap2.KqwXGEWavZsSiXfNxwxbVwhwPtzs;
											if (this.vDimbegvAtpMmNoJvoQAgATTFVmeA<\u0002>(rswmlfbhZHOlNoAFouVXPmljbOsJA, i, kqwXGEWavZsSiXfNxwxbVwhwPtzs, actionElementMap2, zbipOggctlfwHxEWpCkGjWzOEMLo, actionId2, ref num5) || rswmlfbhZHOlNoAFouVXPmljbOsJA.RltKHyChtsftmkkpzbPNflXyNFnL(actionElementMap2, actionId2, out num5, out ejsoVHsHILlBWcFckViIXeCAffre.MhAgKoPhwMgSWsQWLotuRQRmMPwP))
											{
												ButtonStateFlags buttonStateFlags = rswmlfbhZHOlNoAFouVXPmljbOsJA.EhOIcvjPKJgeWFWNEAJRQEmrcEdgA(actionElementMap2.KqwXGEWavZsSiXfNxwxbVwhwPtzs);
												if (buttonStateFlags == ButtonStateFlags.Off)
												{
													A_2.Invoke(false, this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId2);
												}
												else
												{
													ejsoVHsHILlBWcFckViIXeCAffre.tkanFLmeRPeexFzEtxjzudHDkIbNA = num5;
													ejsoVHsHILlBWcFckViIXeCAffre.PXvQIySLtXCgpdsIucWYmFbzaRueA = buttonStateFlags;
													ejsoVHsHILlBWcFckViIXeCAffre.RSWmlfbhZHOlNoAFouVXPmljbOsJA = rswmlfbhZHOlNoAFouVXPmljbOsJA;
													ejsoVHsHILlBWcFckViIXeCAffre.qObjmOgjslXFJfPpZEpfkQcUwLBr = A_1;
													ejsoVHsHILlBWcFckViIXeCAffre.DPFNZeHgCAdhNLpdBOojEJNdIkGcA = ControllerElementType.Button;
													ejsoVHsHILlBWcFckViIXeCAffre.JCAEHmepPZPUPNoSSDwPfUThWOuB = actionElementMap2;
													ejsoVHsHILlBWcFckViIXeCAffre.hOlhIBolmMmsCcowOfkkCMsEhYxH = u;
													if (ejsoVHsHILlBWcFckViIXeCAffre.fhCPoXpeZpYyQyNVMCzRXrbzIcKy)
													{
														ejsoVHsHILlBWcFckViIXeCAffre.fhCPoXpeZpYyQyNVMCzRXrbzIcKy = false;
													}
													A_2.Invoke(true, this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionId2);
													flag = true;
												}
											}
										}
									}
								}
								if (flag)
								{
									lfldlCfArBbkZJmAhmaIuUGJcANV.xMDutPRarjSykMyhDsCwGeTEIhSW();
								}
							}
						}
					}
				}
			}

			// Token: 0x06000F1F RID: 3871 RVA: 0x000633C8 File Offset: 0x000615C8
			private bool vDimbegvAtpMmNoJvoQAgATTFVmeA<\u0001>(ControllerWithAxes A_1, int A_2, int A_3, ActionElementMap A_4, kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0001> A_5, int A_6, ref float A_7) where \u0001 : ControllerMapWithAxes
			{
				if (!A_1.SXmuuKnphwDgBhAKwmqzFkxqMfpib.IsUnknownHatCardinal(A_3))
				{
					return false;
				}
				UnknownControllerHat.HatButtons unknownHatButtons = A_1.SXmuuKnphwDgBhAKwmqzFkxqMfpib.GetUnknownHatButtons(A_3);
				if (this.fRMvuBtriLEPKllNjobPwKTzsYaK<\u0001>(unknownHatButtons, A_2, A_5))
				{
					int num;
					int num2;
					unknownHatButtons.GetNeighbors(A_3, out num, out num2);
					if (A_1.GetButton(num) || A_1.GetButton(num2))
					{
						return A_1.RltKHyChtsftmkkpzbPNflXyNFnL(A_4, A_6, true, out A_7);
					}
				}
				return false;
			}

			// Token: 0x06000F20 RID: 3872 RVA: 0x0001C655 File Offset: 0x0001A855
			private bool fRMvuBtriLEPKllNjobPwKTzsYaK<\u0001>(UnknownControllerHat.HatButtons A_1, int A_2, kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0001> A_3) where \u0001 : ControllerMapWithAxes
			{
				return A_1 != null && (ReInput.configVars.force4WayHats || !this.zFYOjAEaAIMUovbBHWLXXcehqidc<\u0001>(A_1, A_2, A_3));
			}

			// Token: 0x06000F21 RID: 3873 RVA: 0x00063430 File Offset: 0x00061630
			private bool zFYOjAEaAIMUovbBHWLXXcehqidc<\u0001>(UnknownControllerHat.HatButtons A_1, int A_2, kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0001> A_3) where \u0001 : ControllerMapWithAxes
			{
				if (A_3 == null)
				{
					return false;
				}
				int num = A_3.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
				for (int i = 0; i < num; i++)
				{
					IList<ActionElementMap> buttonMaps = A_3.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ButtonMaps;
					if (buttonMaps != null)
					{
						int count = buttonMaps.Count;
						for (int j = 0; j < count; j++)
						{
							int kqwXGEWavZsSiXfNxwxbVwhwPtzs = buttonMaps[j].KqwXGEWavZsSiXfNxwxbVwhwPtzs;
							if (buttonMaps[j]._actionId >= 0 && A_1.IsCorner(kqwXGEWavZsSiXfNxwxbVwhwPtzs))
							{
								return true;
							}
						}
					}
				}
				return false;
			}

			// Token: 0x040008DD RID: 2269
			private readonly Player.ControllerHelper.MLWjRzFkxqKwAmHzllUBgaxWiSDF MjbgZKWTpUnBzKVcKKoUIAIhAITbA;

			// Token: 0x040008DE RID: 2270
			private bool jkeULTpYOHLrCdgMUFJOhObJGXjbA;

			// Token: 0x040008DF RID: 2271
			private bool GzuXLZfWiihhSKVRcgEudfJMIlzp;

			// Token: 0x040008E0 RID: 2272
			private bool bqfITAwsMTOvwvpxLmTCADZClSpu;

			// Token: 0x040008E1 RID: 2273
			private double PDtIXBNbEiYhpxvybnWJAWRjDcnH;

			// Token: 0x040008E2 RID: 2274
			private double THHvMtYbYJMLByansckvAuUGbSXSA;

			// Token: 0x040008E3 RID: 2275
			private SafeAction<ControllerAssignmentChangedEventArgs> PSiPFOpnNMTXwAckCQylyxGrfDlU = new SafeAction<ControllerAssignmentChangedEventArgs>(new Action<Exception>(Player.ControllerHelper.VdZnmdUcuVAIiDPHChjwWejaqyAn.<>9.NgPfdAEMzspmWTEXKUfQekzjXvun));

			// Token: 0x040008E4 RID: 2276
			private SafeAction<ControllerAssignmentChangedEventArgs> ADQBMBSREaonBANIxceovENEjaABA = new SafeAction<ControllerAssignmentChangedEventArgs>(new Action<Exception>(Player.ControllerHelper.VdZnmdUcuVAIiDPHChjwWejaqyAn.<>9.fGMvFZUEjSsmGImHRAPTMGSrxfag));

			// Token: 0x040008E5 RID: 2277
			private readonly Player.ControllerHelper.NutFsIdRyYnFNOWdSgsxvfamhKpt fBGufrXFKkbPovkbWTiJhyOVUpxJ;

			// Token: 0x040008E6 RID: 2278
			private readonly Player QoPzDigcAwRaeDvSAhRZwZAfJjYR;

			// Token: 0x040008E7 RID: 2279
			private readonly kLQfphIbxIBSaSqoaiVCURcwkqlsA lAKlPKkcRxYxHIQmHWKnSzujuKkj;

			// Token: 0x040008E8 RID: 2280
			private readonly int TJBlqEMqdAobgIXGnGqmmgxkkdye;

			// Token: 0x040008E9 RID: 2281
			public readonly Player.ControllerHelper.MapHelper maps;

			// Token: 0x040008EA RID: 2282
			public readonly Player.ControllerHelper.ConflictCheckingHelper conflictChecking;

			// Token: 0x040008EB RID: 2283
			public readonly Player.ControllerHelper.PollingHelper polling;

			// Token: 0x02000157 RID: 343
			[Browsable(false)]
			[EditorBrowsable(1)]
			public sealed class ConflictCheckingHelper : CodeHelper
			{
				// Token: 0x06000F22 RID: 3874 RVA: 0x0001C678 File Offset: 0x0001A878
				internal ConflictCheckingHelper(Player A_1, Player.ControllerHelper A_2)
				{
					this.TJBlqEMqdAobgIXGnGqmmgxkkdye = ReInput.id;
					this.QoPzDigcAwRaeDvSAhRZwZAfJjYR = A_1;
					this.qaphobdakVIaivvjFduTdrrmNmbFb = A_2;
				}

				// Token: 0x06000F23 RID: 3875 RVA: 0x0001C699 File Offset: 0x0001A899
				public bool DoesElementAssignmentConflict(ControllerType controllerType, int controllerId, ControllerMap controllerMap)
				{
					return this.DoesElementAssignmentConflict(controllerType, controllerId, controllerMap, false, false);
				}

				// Token: 0x06000F24 RID: 3876 RVA: 0x0001C6A6 File Offset: 0x0001A8A6
				public bool DoesElementAssignmentConflict(ControllerType controllerType, int controllerId, ControllerMap controllerMap, bool skipDisabledMaps)
				{
					return this.DoesElementAssignmentConflict(controllerType, controllerId, controllerMap, skipDisabledMaps, false);
				}

				// Token: 0x06000F25 RID: 3877 RVA: 0x000634B0 File Offset: 0x000616B0
				public bool DoesElementAssignmentConflict(ControllerType controllerType, int controllerId, ControllerMap controllerMap, bool skipDisabledMaps, bool forceCheckAllCategories)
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
					if (controllerType == ControllerType.Joystick)
					{
						return this.lBFYjjLAKoqaefMlWtTuRQMIUwUQ(controllerId, controllerMap as JoystickMap, skipDisabledMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Keyboard)
					{
						return this.CajvHlRlVBuaThkWxHItkxiqgzKh(controllerMap as KeyboardMap, skipDisabledMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Mouse)
					{
						return this.YvQGqlFSSxgQdxlOnqZKdnHAWshZB(controllerMap as MouseMap, skipDisabledMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Custom)
					{
						return this.dByiSvFZjDNKFFuvEFJYhKVIDmhP(controllerId, controllerMap as CustomControllerMap, skipDisabledMaps, forceCheckAllCategories);
					}
					throw new NotImplementedException();
				}

				// Token: 0x06000F26 RID: 3878 RVA: 0x0001C6B4 File Offset: 0x0001A8B4
				public bool DoesElementAssignmentConflict(ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap)
				{
					return this.DoesElementAssignmentConflict(controllerType, controllerId, controllerMap, elementMap, false, false);
				}

				// Token: 0x06000F27 RID: 3879 RVA: 0x0001C6C3 File Offset: 0x0001A8C3
				public bool DoesElementAssignmentConflict(ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps)
				{
					return this.DoesElementAssignmentConflict(controllerType, controllerId, controllerMap, elementMap, skipDisabledMaps, false);
				}

				// Token: 0x06000F28 RID: 3880 RVA: 0x00063538 File Offset: 0x00061738
				public bool DoesElementAssignmentConflict(ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps, bool forceCheckAllCategories)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					if (controllerMap == null || elementMap == null)
					{
						return false;
					}
					if (controllerType == ControllerType.Joystick)
					{
						return this.lBFYjjLAKoqaefMlWtTuRQMIUwUQ(controllerId, controllerMap as JoystickMap, elementMap, skipDisabledMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Keyboard)
					{
						return this.CajvHlRlVBuaThkWxHItkxiqgzKh(controllerMap as KeyboardMap, elementMap, skipDisabledMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Mouse)
					{
						return this.YvQGqlFSSxgQdxlOnqZKdnHAWshZB(controllerMap as MouseMap, elementMap, skipDisabledMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Custom)
					{
						return this.dByiSvFZjDNKFFuvEFJYhKVIDmhP(controllerId, controllerMap as CustomControllerMap, elementMap, skipDisabledMaps, forceCheckAllCategories);
					}
					throw new NotImplementedException();
				}

				// Token: 0x06000F29 RID: 3881 RVA: 0x0001C6D3 File Offset: 0x0001A8D3
				public bool DoesElementAssignmentConflict(ElementAssignmentConflictCheck conflictCheck)
				{
					return this.DoesElementAssignmentConflict(conflictCheck, false, false);
				}

				// Token: 0x06000F2A RID: 3882 RVA: 0x0001C6DE File Offset: 0x0001A8DE
				public bool DoesElementAssignmentConflict(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps)
				{
					return this.DoesElementAssignmentConflict(conflictCheck, skipDisabledMaps, false);
				}

				// Token: 0x06000F2B RID: 3883 RVA: 0x000635CC File Offset: 0x000617CC
				public bool DoesElementAssignmentConflict(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps, bool forceCheckAllCategories)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					if (conflictCheck.controllerType == ControllerType.Joystick)
					{
						return this.lBFYjjLAKoqaefMlWtTuRQMIUwUQ(conflictCheck, skipDisabledMaps, forceCheckAllCategories);
					}
					if (conflictCheck.controllerType == ControllerType.Keyboard)
					{
						return this.CajvHlRlVBuaThkWxHItkxiqgzKh(conflictCheck, skipDisabledMaps, forceCheckAllCategories);
					}
					if (conflictCheck.controllerType == ControllerType.Mouse)
					{
						return this.YvQGqlFSSxgQdxlOnqZKdnHAWshZB(conflictCheck, skipDisabledMaps, forceCheckAllCategories);
					}
					if (conflictCheck.controllerType == ControllerType.Custom)
					{
						return this.dByiSvFZjDNKFFuvEFJYhKVIDmhP(conflictCheck, skipDisabledMaps, forceCheckAllCategories);
					}
					throw new NotImplementedException();
				}

				// Token: 0x06000F2C RID: 3884 RVA: 0x0001C6E9 File Offset: 0x0001A8E9
				public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap)
				{
					return this.ElementAssignmentConflicts(controllerType, controllerId, controllerMap, false, false);
				}

				// Token: 0x06000F2D RID: 3885 RVA: 0x0001C6F6 File Offset: 0x0001A8F6
				public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap, bool skipDisabledMaps)
				{
					return this.ElementAssignmentConflicts(controllerType, controllerId, controllerMap, skipDisabledMaps, false);
				}

				// Token: 0x06000F2E RID: 3886 RVA: 0x0006364C File Offset: 0x0006184C
				public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap, bool skipDisabledMaps, bool forceCheckAllCategories)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ElementAssignmentConflictInfo>.EmptyReadOnlyIListT;
					}
					if (controllerMap == null)
					{
						return new List<ElementAssignmentConflictInfo>();
					}
					if (controllerType == ControllerType.Joystick)
					{
						return this.mypEMICooSoRiNzbgbabyHAguLhf(controllerId, controllerMap as JoystickMap, skipDisabledMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Keyboard)
					{
						return this.LyAfquVGZmBaFQwatIWjIWBcGeuS(controllerMap as KeyboardMap, skipDisabledMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Mouse)
					{
						return this.iUqwrnwnEtccbRewzqhQLPLfENiJA(controllerMap as MouseMap, skipDisabledMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Custom)
					{
						return this.ZwiSMjIwvpIXKjnRffUPwPpFIGWN(controllerId, controllerMap as CustomControllerMap, skipDisabledMaps, forceCheckAllCategories);
					}
					throw new NotImplementedException();
				}

				// Token: 0x06000F2F RID: 3887 RVA: 0x0001C704 File Offset: 0x0001A904
				public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap)
				{
					return this.ElementAssignmentConflicts(controllerType, controllerId, controllerMap, elementMap, false, false);
				}

				// Token: 0x06000F30 RID: 3888 RVA: 0x0001C713 File Offset: 0x0001A913
				public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps)
				{
					return this.ElementAssignmentConflicts(controllerType, controllerId, controllerMap, elementMap, skipDisabledMaps, false);
				}

				// Token: 0x06000F31 RID: 3889 RVA: 0x000636DC File Offset: 0x000618DC
				public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps, bool forceCheckAllCategories)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ElementAssignmentConflictInfo>.EmptyReadOnlyIListT;
					}
					if (controllerMap == null || elementMap == null)
					{
						return new List<ElementAssignmentConflictInfo>();
					}
					if (controllerType == ControllerType.Joystick)
					{
						return this.mypEMICooSoRiNzbgbabyHAguLhf(controllerId, controllerMap as JoystickMap, elementMap, skipDisabledMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Keyboard)
					{
						return this.LyAfquVGZmBaFQwatIWjIWBcGeuS(controllerMap as KeyboardMap, elementMap, skipDisabledMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Mouse)
					{
						return this.iUqwrnwnEtccbRewzqhQLPLfENiJA(controllerMap as MouseMap, elementMap, skipDisabledMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Custom)
					{
						return this.ZwiSMjIwvpIXKjnRffUPwPpFIGWN(controllerId, controllerMap as CustomControllerMap, elementMap, skipDisabledMaps, forceCheckAllCategories);
					}
					throw new NotImplementedException();
				}

				// Token: 0x06000F32 RID: 3890 RVA: 0x0001C723 File Offset: 0x0001A923
				public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck)
				{
					return this.ElementAssignmentConflicts(conflictCheck, false, false);
				}

				// Token: 0x06000F33 RID: 3891 RVA: 0x0001C72E File Offset: 0x0001A92E
				public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps)
				{
					return this.ElementAssignmentConflicts(conflictCheck, skipDisabledMaps, false);
				}

				// Token: 0x06000F34 RID: 3892 RVA: 0x00063778 File Offset: 0x00061978
				public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps, bool forceCheckAllCategories)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ElementAssignmentConflictInfo>.EmptyReadOnlyIListT;
					}
					if (conflictCheck.controllerType == ControllerType.Joystick)
					{
						return this.mypEMICooSoRiNzbgbabyHAguLhf(conflictCheck, skipDisabledMaps, forceCheckAllCategories);
					}
					if (conflictCheck.controllerType == ControllerType.Keyboard)
					{
						return this.LyAfquVGZmBaFQwatIWjIWBcGeuS(conflictCheck, skipDisabledMaps, forceCheckAllCategories);
					}
					if (conflictCheck.controllerType == ControllerType.Mouse)
					{
						return this.iUqwrnwnEtccbRewzqhQLPLfENiJA(conflictCheck, skipDisabledMaps, forceCheckAllCategories);
					}
					if (conflictCheck.controllerType == ControllerType.Custom)
					{
						return this.ZwiSMjIwvpIXKjnRffUPwPpFIGWN(conflictCheck, skipDisabledMaps, forceCheckAllCategories);
					}
					throw new NotImplementedException();
				}

				// Token: 0x06000F35 RID: 3893 RVA: 0x0001C739 File Offset: 0x0001A939
				public int RemoveElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap)
				{
					return this.RemoveElementAssignmentConflicts(controllerType, controllerId, controllerMap, false, false);
				}

				// Token: 0x06000F36 RID: 3894 RVA: 0x0001C746 File Offset: 0x0001A946
				public int RemoveElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap, bool skipRemovedMaps)
				{
					return this.RemoveElementAssignmentConflicts(controllerType, controllerId, controllerMap, skipRemovedMaps, false);
				}

				// Token: 0x06000F37 RID: 3895 RVA: 0x000637FC File Offset: 0x000619FC
				public int RemoveElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap, bool skipRemovedMaps, bool forceCheckAllCategories)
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
					if (controllerType == ControllerType.Joystick)
					{
						return this.VwnCLhDqvFNyCDBNIGesUsWEbXQs(controllerId, controllerMap as JoystickMap, skipRemovedMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Keyboard)
					{
						return this.sQqCUSWNbvTVmuacGTXoMwnZOAcr(controllerMap as KeyboardMap, skipRemovedMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Mouse)
					{
						return this.KfAaqvlbqHczioXwWAAHcBIqjAWiA(controllerMap as MouseMap, skipRemovedMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Custom)
					{
						return this.QivPLeCcMWvgUEjRLQwRNHIeqdci(controllerId, controllerMap as CustomControllerMap, skipRemovedMaps, forceCheckAllCategories);
					}
					throw new NotImplementedException();
				}

				// Token: 0x06000F38 RID: 3896 RVA: 0x0001C754 File Offset: 0x0001A954
				public int RemoveElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap)
				{
					return this.RemoveElementAssignmentConflicts(controllerType, controllerId, controllerMap, elementMap, false, false);
				}

				// Token: 0x06000F39 RID: 3897 RVA: 0x0001C763 File Offset: 0x0001A963
				public int RemoveElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipRemovedMaps)
				{
					return this.RemoveElementAssignmentConflicts(controllerType, controllerId, controllerMap, elementMap, skipRemovedMaps, false);
				}

				// Token: 0x06000F3A RID: 3898 RVA: 0x00063884 File Offset: 0x00061A84
				public int RemoveElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipRemovedMaps, bool forceCheckAllCategories)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (controllerMap == null || elementMap == null)
					{
						return 0;
					}
					if (controllerType == ControllerType.Joystick)
					{
						return this.VwnCLhDqvFNyCDBNIGesUsWEbXQs(controllerId, controllerMap as JoystickMap, elementMap, skipRemovedMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Keyboard)
					{
						return this.sQqCUSWNbvTVmuacGTXoMwnZOAcr(controllerMap as KeyboardMap, elementMap, skipRemovedMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Mouse)
					{
						return this.KfAaqvlbqHczioXwWAAHcBIqjAWiA(controllerMap as MouseMap, elementMap, skipRemovedMaps, forceCheckAllCategories);
					}
					if (controllerType == ControllerType.Custom)
					{
						return this.QivPLeCcMWvgUEjRLQwRNHIeqdci(controllerId, controllerMap as CustomControllerMap, elementMap, skipRemovedMaps, forceCheckAllCategories);
					}
					throw new NotImplementedException();
				}

				// Token: 0x06000F3B RID: 3899 RVA: 0x0001C773 File Offset: 0x0001A973
				public int RemoveElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck)
				{
					return this.RemoveElementAssignmentConflicts(conflictCheck, false, false);
				}

				// Token: 0x06000F3C RID: 3900 RVA: 0x0001C77E File Offset: 0x0001A97E
				public int RemoveElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipRemovedMaps)
				{
					return this.RemoveElementAssignmentConflicts(conflictCheck, skipRemovedMaps, false);
				}

				// Token: 0x06000F3D RID: 3901 RVA: 0x00063918 File Offset: 0x00061B18
				public int RemoveElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipRemovedMaps, bool forceCheckAllCategories)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (conflictCheck.controllerType == ControllerType.Joystick)
					{
						return this.VwnCLhDqvFNyCDBNIGesUsWEbXQs(conflictCheck, skipRemovedMaps, forceCheckAllCategories);
					}
					if (conflictCheck.controllerType == ControllerType.Keyboard)
					{
						return this.sQqCUSWNbvTVmuacGTXoMwnZOAcr(conflictCheck, skipRemovedMaps, forceCheckAllCategories);
					}
					if (conflictCheck.controllerType == ControllerType.Mouse)
					{
						return this.KfAaqvlbqHczioXwWAAHcBIqjAWiA(conflictCheck, skipRemovedMaps, forceCheckAllCategories);
					}
					if (conflictCheck.controllerType == ControllerType.Custom)
					{
						return this.QivPLeCcMWvgUEjRLQwRNHIeqdci(conflictCheck, skipRemovedMaps, forceCheckAllCategories);
					}
					throw new NotImplementedException();
				}

				// Token: 0x06000F3E RID: 3902 RVA: 0x0001C789 File Offset: 0x0001A989
				public int DisableElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap)
				{
					return this.DisableElementAssignmentConflicts(controllerType, controllerId, controllerMap, false, false);
				}

				// Token: 0x06000F3F RID: 3903 RVA: 0x0001C796 File Offset: 0x0001A996
				public int DisableElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap, bool skipDisabledMaps)
				{
					return this.DisableElementAssignmentConflicts(controllerType, controllerId, controllerMap, skipDisabledMaps, false);
				}

				// Token: 0x06000F40 RID: 3904 RVA: 0x00063998 File Offset: 0x00061B98
				public int DisableElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap, bool skipDisabledMaps, bool forceCheckAllCategories)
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
					if (controllerType == ControllerType.Joystick)
					{
						return this.vNsEJaCjXQpAyNXhgTrBxwpiGpEY(controllerId, controllerMap as JoystickMap, skipDisabledMaps, forceCheckAllCategories, null);
					}
					if (controllerType == ControllerType.Keyboard)
					{
						return this.wDuWmDxAezyjTrbpAzLxeaHcmUzK(controllerMap as KeyboardMap, skipDisabledMaps, forceCheckAllCategories, null);
					}
					if (controllerType == ControllerType.Mouse)
					{
						return this.JbmsubSjYmUUOBWmFvNFmgvJxQKV(controllerMap as MouseMap, skipDisabledMaps, forceCheckAllCategories, null);
					}
					if (controllerType == ControllerType.Custom)
					{
						return this.YSGHIkvqsxBPFHowxuwuGqDIqadj(controllerId, controllerMap as CustomControllerMap, skipDisabledMaps, forceCheckAllCategories, null);
					}
					throw new NotImplementedException();
				}

				// Token: 0x06000F41 RID: 3905 RVA: 0x0001C7A4 File Offset: 0x0001A9A4
				public int DisableElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap)
				{
					return this.DisableElementAssignmentConflicts(controllerType, controllerId, controllerMap, elementMap, false, false);
				}

				// Token: 0x06000F42 RID: 3906 RVA: 0x0001C7B3 File Offset: 0x0001A9B3
				public int DisableElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps)
				{
					return this.DisableElementAssignmentConflicts(controllerType, controllerId, controllerMap, elementMap, skipDisabledMaps, false);
				}

				// Token: 0x06000F43 RID: 3907 RVA: 0x00063A24 File Offset: 0x00061C24
				public int DisableElementAssignmentConflicts(ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps, bool forceCheckAllCategories)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (controllerMap == null || elementMap == null)
					{
						return 0;
					}
					if (controllerType == ControllerType.Joystick)
					{
						return this.vNsEJaCjXQpAyNXhgTrBxwpiGpEY(controllerId, controllerMap as JoystickMap, elementMap, skipDisabledMaps, forceCheckAllCategories, null);
					}
					if (controllerType == ControllerType.Keyboard)
					{
						return this.wDuWmDxAezyjTrbpAzLxeaHcmUzK(controllerMap as KeyboardMap, elementMap, skipDisabledMaps, forceCheckAllCategories, null);
					}
					if (controllerType == ControllerType.Mouse)
					{
						return this.JbmsubSjYmUUOBWmFvNFmgvJxQKV(controllerMap as MouseMap, elementMap, skipDisabledMaps, forceCheckAllCategories, null);
					}
					if (controllerType == ControllerType.Custom)
					{
						return this.YSGHIkvqsxBPFHowxuwuGqDIqadj(controllerId, controllerMap as CustomControllerMap, elementMap, skipDisabledMaps, forceCheckAllCategories, null);
					}
					throw new NotImplementedException();
				}

				// Token: 0x06000F44 RID: 3908 RVA: 0x0001C7C3 File Offset: 0x0001A9C3
				public int DisableElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck)
				{
					return this.DisableElementAssignmentConflicts(conflictCheck, false, false);
				}

				// Token: 0x06000F45 RID: 3909 RVA: 0x0001C7CE File Offset: 0x0001A9CE
				public int DisableElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps)
				{
					return this.DisableElementAssignmentConflicts(conflictCheck, skipDisabledMaps, false);
				}

				// Token: 0x06000F46 RID: 3910 RVA: 0x00063ABC File Offset: 0x00061CBC
				public int DisableElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps, bool forceCheckAllCategories)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (conflictCheck.controllerType == ControllerType.Joystick)
					{
						return this.vNsEJaCjXQpAyNXhgTrBxwpiGpEY(conflictCheck, skipDisabledMaps, forceCheckAllCategories, null);
					}
					if (conflictCheck.controllerType == ControllerType.Keyboard)
					{
						return this.wDuWmDxAezyjTrbpAzLxeaHcmUzK(conflictCheck, skipDisabledMaps, forceCheckAllCategories, null);
					}
					if (conflictCheck.controllerType == ControllerType.Mouse)
					{
						return this.JbmsubSjYmUUOBWmFvNFmgvJxQKV(conflictCheck, skipDisabledMaps, forceCheckAllCategories, null);
					}
					if (conflictCheck.controllerType == ControllerType.Custom)
					{
						return this.YSGHIkvqsxBPFHowxuwuGqDIqadj(conflictCheck, skipDisabledMaps, forceCheckAllCategories, null);
					}
					throw new NotImplementedException();
				}

				// Token: 0x06000F47 RID: 3911 RVA: 0x00063B40 File Offset: 0x00061D40
				private bool lBFYjjLAKoqaefMlWtTuRQMIUwUQ(int A_1, JoystickMap A_2, bool A_3 = false, bool A_4 = false)
				{
					if (A_1 < 0 || A_2 == null)
					{
						return false;
					}
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1 && this.TSTiYOBAzvFqlVlESlIbqLMtjAiKA<JoystickMap>(ControllerType.Joystick, A_1, A_2, A_3, A_4, this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06000F48 RID: 3912 RVA: 0x00063BB8 File Offset: 0x00061DB8
				private bool lBFYjjLAKoqaefMlWtTuRQMIUwUQ(int A_1, JoystickMap A_2, ActionElementMap A_3, bool A_4 = false, bool A_5 = false)
				{
					if (A_1 < 0 || A_3 == null)
					{
						return false;
					}
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1 && this.TSTiYOBAzvFqlVlESlIbqLMtjAiKA<JoystickMap>(ControllerType.Joystick, A_1, A_2, A_3, A_4, A_5, this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06000F49 RID: 3913 RVA: 0x00063C30 File Offset: 0x00061E30
				private bool lBFYjjLAKoqaefMlWtTuRQMIUwUQ(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false)
				{
					if (A_1.controllerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return false;
					}
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1.controllerId && this.TSTiYOBAzvFqlVlESlIbqLMtjAiKA<JoystickMap>(A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06000F4A RID: 3914 RVA: 0x0001C7D9 File Offset: 0x0001A9D9
				private bool CajvHlRlVBuaThkWxHItkxiqgzKh(KeyboardMap A_1, bool A_2 = false, bool A_3 = false)
				{
					return this.TSTiYOBAzvFqlVlESlIbqLMtjAiKA<KeyboardMap>(ControllerType.Keyboard, 0, A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.hrqetSOogktVIilwaCmJZiqEpkVb);
				}

				// Token: 0x06000F4B RID: 3915 RVA: 0x0001C7F1 File Offset: 0x0001A9F1
				private bool CajvHlRlVBuaThkWxHItkxiqgzKh(KeyboardMap A_1, ActionElementMap A_2, bool A_3 = false, bool A_4 = false)
				{
					return this.TSTiYOBAzvFqlVlESlIbqLMtjAiKA<KeyboardMap>(ControllerType.Keyboard, 0, A_1, A_2, A_3, A_4, this.qaphobdakVIaivvjFduTdrrmNmbFb.hrqetSOogktVIilwaCmJZiqEpkVb);
				}

				// Token: 0x06000F4C RID: 3916 RVA: 0x0001C80B File Offset: 0x0001AA0B
				private bool CajvHlRlVBuaThkWxHItkxiqgzKh(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false)
				{
					return A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey && this.TSTiYOBAzvFqlVlESlIbqLMtjAiKA<KeyboardMap>(A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.hrqetSOogktVIilwaCmJZiqEpkVb);
				}

				// Token: 0x06000F4D RID: 3917 RVA: 0x0001C82D File Offset: 0x0001AA2D
				private bool YvQGqlFSSxgQdxlOnqZKdnHAWshZB(MouseMap A_1, bool A_2 = false, bool A_3 = false)
				{
					return this.TSTiYOBAzvFqlVlESlIbqLMtjAiKA<MouseMap>(ControllerType.Mouse, 0, A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.cLuMKNxlVYYKkRfHVxNXTtIlLpKr);
				}

				// Token: 0x06000F4E RID: 3918 RVA: 0x0001C845 File Offset: 0x0001AA45
				private bool YvQGqlFSSxgQdxlOnqZKdnHAWshZB(MouseMap A_1, ActionElementMap A_2, bool A_3 = false, bool A_4 = false)
				{
					return this.TSTiYOBAzvFqlVlESlIbqLMtjAiKA<MouseMap>(ControllerType.Mouse, 0, A_1, A_2, A_3, A_4, this.qaphobdakVIaivvjFduTdrrmNmbFb.cLuMKNxlVYYKkRfHVxNXTtIlLpKr);
				}

				// Token: 0x06000F4F RID: 3919 RVA: 0x0001C85F File Offset: 0x0001AA5F
				private bool YvQGqlFSSxgQdxlOnqZKdnHAWshZB(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false)
				{
					return A_1.elementAssignmentType != ElementAssignmentType.KeyboardKey && this.TSTiYOBAzvFqlVlESlIbqLMtjAiKA<MouseMap>(A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.cLuMKNxlVYYKkRfHVxNXTtIlLpKr);
				}

				// Token: 0x06000F50 RID: 3920 RVA: 0x00063CB8 File Offset: 0x00061EB8
				private bool dByiSvFZjDNKFFuvEFJYhKVIDmhP(int A_1, CustomControllerMap A_2, bool A_3 = false, bool A_4 = false)
				{
					if (A_1 < 0 || A_2 == null)
					{
						return false;
					}
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1 && this.TSTiYOBAzvFqlVlESlIbqLMtjAiKA<CustomControllerMap>(ControllerType.Custom, A_1, A_2, A_3, A_4, this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06000F51 RID: 3921 RVA: 0x00063D30 File Offset: 0x00061F30
				private bool dByiSvFZjDNKFFuvEFJYhKVIDmhP(int A_1, CustomControllerMap A_2, ActionElementMap A_3, bool A_4 = false, bool A_5 = false)
				{
					if (A_1 < 0 || A_3 == null)
					{
						return false;
					}
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1 && this.TSTiYOBAzvFqlVlESlIbqLMtjAiKA<CustomControllerMap>(ControllerType.Custom, A_1, A_2, A_3, A_4, A_5, this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06000F52 RID: 3922 RVA: 0x00063DAC File Offset: 0x00061FAC
				private bool dByiSvFZjDNKFFuvEFJYhKVIDmhP(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false)
				{
					if (A_1.controllerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return false;
					}
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1.controllerId && this.TSTiYOBAzvFqlVlESlIbqLMtjAiKA<CustomControllerMap>(A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06000F53 RID: 3923 RVA: 0x0001C881 File Offset: 0x0001AA81
				private IEnumerable<ElementAssignmentConflictInfo> mypEMICooSoRiNzbgbabyHAguLhf(int A_1, JoystickMap A_2, bool A_3 = false, bool A_4 = false)
				{
					if (A_1 < 0 || A_2 == null)
					{
						yield break;
					}
					int num;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i = num + 1)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1)
						{
							foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in this.rsTpGGXkWYwySvJXSLTQRDKtjLCY<JoystickMap>(ControllerType.Joystick, A_1, A_2, A_3, A_4, this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo))
							{
								yield return elementAssignmentConflictInfo;
							}
							IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
						}
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06000F54 RID: 3924 RVA: 0x0001C8AE File Offset: 0x0001AAAE
				private IEnumerable<ElementAssignmentConflictInfo> mypEMICooSoRiNzbgbabyHAguLhf(int A_1, JoystickMap A_2, ActionElementMap A_3, bool A_4 = false, bool A_5 = false)
				{
					if (A_1 < 0 || A_3 == null)
					{
						yield break;
					}
					int num;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i = num + 1)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1)
						{
							foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in this.rsTpGGXkWYwySvJXSLTQRDKtjLCY<JoystickMap>(ControllerType.Joystick, A_1, A_2, A_3, A_4, A_5, this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo))
							{
								yield return elementAssignmentConflictInfo;
							}
							IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
						}
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06000F55 RID: 3925 RVA: 0x0001C8E3 File Offset: 0x0001AAE3
				private IEnumerable<ElementAssignmentConflictInfo> mypEMICooSoRiNzbgbabyHAguLhf(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false)
				{
					if (A_1.controllerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						yield break;
					}
					int num;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i = num + 1)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1.controllerId)
						{
							foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in this.rsTpGGXkWYwySvJXSLTQRDKtjLCY<JoystickMap>(A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo))
							{
								yield return elementAssignmentConflictInfo;
							}
							IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
						}
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06000F56 RID: 3926 RVA: 0x0001C908 File Offset: 0x0001AB08
				private IEnumerable<ElementAssignmentConflictInfo> LyAfquVGZmBaFQwatIWjIWBcGeuS(KeyboardMap A_1, bool A_2 = false, bool A_3 = false)
				{
					return this.rsTpGGXkWYwySvJXSLTQRDKtjLCY<KeyboardMap>(ControllerType.Keyboard, 0, A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.hrqetSOogktVIilwaCmJZiqEpkVb);
				}

				// Token: 0x06000F57 RID: 3927 RVA: 0x0001C920 File Offset: 0x0001AB20
				private IEnumerable<ElementAssignmentConflictInfo> LyAfquVGZmBaFQwatIWjIWBcGeuS(KeyboardMap A_1, ActionElementMap A_2, bool A_3 = false, bool A_4 = false)
				{
					return this.rsTpGGXkWYwySvJXSLTQRDKtjLCY<KeyboardMap>(ControllerType.Keyboard, 0, A_1, A_2, A_3, A_4, this.qaphobdakVIaivvjFduTdrrmNmbFb.hrqetSOogktVIilwaCmJZiqEpkVb);
				}

				// Token: 0x06000F58 RID: 3928 RVA: 0x0001C93A File Offset: 0x0001AB3A
				private IEnumerable<ElementAssignmentConflictInfo> LyAfquVGZmBaFQwatIWjIWBcGeuS(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false)
				{
					if (A_1.elementAssignmentType != ElementAssignmentType.KeyboardKey)
					{
						return new List<ElementAssignmentConflictInfo>();
					}
					return this.rsTpGGXkWYwySvJXSLTQRDKtjLCY<KeyboardMap>(A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.hrqetSOogktVIilwaCmJZiqEpkVb);
				}

				// Token: 0x06000F59 RID: 3929 RVA: 0x0001C960 File Offset: 0x0001AB60
				private IEnumerable<ElementAssignmentConflictInfo> iUqwrnwnEtccbRewzqhQLPLfENiJA(MouseMap A_1, bool A_2 = false, bool A_3 = false)
				{
					return this.rsTpGGXkWYwySvJXSLTQRDKtjLCY<MouseMap>(ControllerType.Mouse, 0, A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.cLuMKNxlVYYKkRfHVxNXTtIlLpKr);
				}

				// Token: 0x06000F5A RID: 3930 RVA: 0x0001C978 File Offset: 0x0001AB78
				private IEnumerable<ElementAssignmentConflictInfo> iUqwrnwnEtccbRewzqhQLPLfENiJA(MouseMap A_1, ActionElementMap A_2, bool A_3 = false, bool A_4 = false)
				{
					return this.rsTpGGXkWYwySvJXSLTQRDKtjLCY<MouseMap>(ControllerType.Mouse, 0, A_1, A_2, A_3, A_4, this.qaphobdakVIaivvjFduTdrrmNmbFb.cLuMKNxlVYYKkRfHVxNXTtIlLpKr);
				}

				// Token: 0x06000F5B RID: 3931 RVA: 0x0001C992 File Offset: 0x0001AB92
				private IEnumerable<ElementAssignmentConflictInfo> iUqwrnwnEtccbRewzqhQLPLfENiJA(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false)
				{
					if (A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return new List<ElementAssignmentConflictInfo>();
					}
					return this.rsTpGGXkWYwySvJXSLTQRDKtjLCY<MouseMap>(A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.cLuMKNxlVYYKkRfHVxNXTtIlLpKr);
				}

				// Token: 0x06000F5C RID: 3932 RVA: 0x0001C9B8 File Offset: 0x0001ABB8
				private IEnumerable<ElementAssignmentConflictInfo> ZwiSMjIwvpIXKjnRffUPwPpFIGWN(int A_1, CustomControllerMap A_2, bool A_3 = false, bool A_4 = false)
				{
					if (A_1 < 0 || A_2 == null)
					{
						yield break;
					}
					int num;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i = num + 1)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1)
						{
							foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in this.rsTpGGXkWYwySvJXSLTQRDKtjLCY<CustomControllerMap>(ControllerType.Custom, A_1, A_2, A_3, A_4, this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo))
							{
								yield return elementAssignmentConflictInfo;
							}
							IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
						}
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06000F5D RID: 3933 RVA: 0x0001C9E5 File Offset: 0x0001ABE5
				private IEnumerable<ElementAssignmentConflictInfo> ZwiSMjIwvpIXKjnRffUPwPpFIGWN(int A_1, CustomControllerMap A_2, ActionElementMap A_3, bool A_4 = false, bool A_5 = false)
				{
					if (A_1 < 0 || A_3 == null)
					{
						yield break;
					}
					int num;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i = num + 1)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1)
						{
							foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in this.rsTpGGXkWYwySvJXSLTQRDKtjLCY<CustomControllerMap>(ControllerType.Custom, A_1, A_2, A_3, A_4, A_5, this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo))
							{
								yield return elementAssignmentConflictInfo;
							}
							IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
						}
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06000F5E RID: 3934 RVA: 0x0001CA1A File Offset: 0x0001AC1A
				private IEnumerable<ElementAssignmentConflictInfo> ZwiSMjIwvpIXKjnRffUPwPpFIGWN(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false)
				{
					if (A_1.controllerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						yield break;
					}
					int num;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i = num + 1)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1.controllerId)
						{
							foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in this.rsTpGGXkWYwySvJXSLTQRDKtjLCY<CustomControllerMap>(A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo))
							{
								yield return elementAssignmentConflictInfo;
							}
							IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
						}
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06000F5F RID: 3935 RVA: 0x00063E34 File Offset: 0x00062034
				private int VwnCLhDqvFNyCDBNIGesUsWEbXQs(int A_1, JoystickMap A_2, bool A_3 = false, bool A_4 = false)
				{
					if (A_1 < 0 || A_2 == null)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1)
						{
							num += this.sMXxTYUgUyOQkcQbqabIIlpPYrelA<JoystickMap>(ControllerType.Joystick, A_1, A_2, A_3, A_4, this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo);
						}
					}
					return num;
				}

				// Token: 0x06000F60 RID: 3936 RVA: 0x00063EAC File Offset: 0x000620AC
				private int VwnCLhDqvFNyCDBNIGesUsWEbXQs(int A_1, JoystickMap A_2, ActionElementMap A_3, bool A_4 = false, bool A_5 = false)
				{
					if (A_1 < 0 || A_3 == null)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1)
						{
							num += this.sMXxTYUgUyOQkcQbqabIIlpPYrelA<JoystickMap>(ControllerType.Joystick, A_1, A_2, A_3, A_4, A_5, this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo);
						}
					}
					return num;
				}

				// Token: 0x06000F61 RID: 3937 RVA: 0x00063F28 File Offset: 0x00062128
				private int VwnCLhDqvFNyCDBNIGesUsWEbXQs(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false)
				{
					if (A_1.controllerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1.controllerId)
						{
							num += this.sMXxTYUgUyOQkcQbqabIIlpPYrelA<JoystickMap>(A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo);
						}
					}
					return num;
				}

				// Token: 0x06000F62 RID: 3938 RVA: 0x0001CA3F File Offset: 0x0001AC3F
				private int sQqCUSWNbvTVmuacGTXoMwnZOAcr(KeyboardMap A_1, bool A_2 = false, bool A_3 = false)
				{
					return this.sMXxTYUgUyOQkcQbqabIIlpPYrelA<KeyboardMap>(ControllerType.Keyboard, 0, A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.hrqetSOogktVIilwaCmJZiqEpkVb);
				}

				// Token: 0x06000F63 RID: 3939 RVA: 0x0001CA57 File Offset: 0x0001AC57
				private int sQqCUSWNbvTVmuacGTXoMwnZOAcr(KeyboardMap A_1, ActionElementMap A_2, bool A_3 = false, bool A_4 = false)
				{
					return this.sMXxTYUgUyOQkcQbqabIIlpPYrelA<KeyboardMap>(ControllerType.Keyboard, 0, A_1, A_2, A_3, A_4, this.qaphobdakVIaivvjFduTdrrmNmbFb.hrqetSOogktVIilwaCmJZiqEpkVb);
				}

				// Token: 0x06000F64 RID: 3940 RVA: 0x0001CA71 File Offset: 0x0001AC71
				private int sQqCUSWNbvTVmuacGTXoMwnZOAcr(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false)
				{
					if (A_1.elementAssignmentType != ElementAssignmentType.KeyboardKey)
					{
						return 0;
					}
					return this.sMXxTYUgUyOQkcQbqabIIlpPYrelA<KeyboardMap>(A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.hrqetSOogktVIilwaCmJZiqEpkVb);
				}

				// Token: 0x06000F65 RID: 3941 RVA: 0x0001CA93 File Offset: 0x0001AC93
				private int KfAaqvlbqHczioXwWAAHcBIqjAWiA(MouseMap A_1, bool A_2 = false, bool A_3 = false)
				{
					return this.sMXxTYUgUyOQkcQbqabIIlpPYrelA<MouseMap>(ControllerType.Mouse, 0, A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.cLuMKNxlVYYKkRfHVxNXTtIlLpKr);
				}

				// Token: 0x06000F66 RID: 3942 RVA: 0x0001CAAB File Offset: 0x0001ACAB
				private int KfAaqvlbqHczioXwWAAHcBIqjAWiA(MouseMap A_1, ActionElementMap A_2, bool A_3 = false, bool A_4 = false)
				{
					return this.sMXxTYUgUyOQkcQbqabIIlpPYrelA<MouseMap>(ControllerType.Mouse, 0, A_1, A_2, A_3, A_4, this.qaphobdakVIaivvjFduTdrrmNmbFb.cLuMKNxlVYYKkRfHVxNXTtIlLpKr);
				}

				// Token: 0x06000F67 RID: 3943 RVA: 0x0001CAC5 File Offset: 0x0001ACC5
				private int KfAaqvlbqHczioXwWAAHcBIqjAWiA(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false)
				{
					if (A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return 0;
					}
					return this.sMXxTYUgUyOQkcQbqabIIlpPYrelA<MouseMap>(A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.cLuMKNxlVYYKkRfHVxNXTtIlLpKr);
				}

				// Token: 0x06000F68 RID: 3944 RVA: 0x00063FB0 File Offset: 0x000621B0
				private int QivPLeCcMWvgUEjRLQwRNHIeqdci(int A_1, CustomControllerMap A_2, bool A_3 = false, bool A_4 = false)
				{
					if (A_1 < 0 || A_2 == null)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1)
						{
							num += this.sMXxTYUgUyOQkcQbqabIIlpPYrelA<CustomControllerMap>(ControllerType.Custom, A_1, A_2, A_3, A_4, this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo);
						}
					}
					return num;
				}

				// Token: 0x06000F69 RID: 3945 RVA: 0x00064028 File Offset: 0x00062228
				private int QivPLeCcMWvgUEjRLQwRNHIeqdci(int A_1, CustomControllerMap A_2, ActionElementMap A_3, bool A_4 = false, bool A_5 = false)
				{
					if (A_1 < 0 || A_3 == null)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1)
						{
							num += this.sMXxTYUgUyOQkcQbqabIIlpPYrelA<CustomControllerMap>(ControllerType.Custom, A_1, A_2, A_3, A_4, A_5, this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo);
						}
					}
					return num;
				}

				// Token: 0x06000F6A RID: 3946 RVA: 0x000640A4 File Offset: 0x000622A4
				private int QivPLeCcMWvgUEjRLQwRNHIeqdci(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false)
				{
					if (A_1.controllerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1.controllerId)
						{
							num += this.sMXxTYUgUyOQkcQbqabIIlpPYrelA<CustomControllerMap>(A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo);
						}
					}
					return num;
				}

				// Token: 0x06000F6B RID: 3947 RVA: 0x0006412C File Offset: 0x0006232C
				private int vNsEJaCjXQpAyNXhgTrBxwpiGpEY(int A_1, JoystickMap A_2, bool A_3 = false, bool A_4 = false, List<ActionElementMap> A_5 = null)
				{
					if (A_1 < 0 || A_2 == null)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1)
						{
							num += this.gevypJiMULcqIcrLjEOYLkLusqcbA<JoystickMap>(ControllerType.Joystick, A_1, A_2, A_3, A_4, this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo, A_5);
						}
					}
					return num;
				}

				// Token: 0x06000F6C RID: 3948 RVA: 0x000641A8 File Offset: 0x000623A8
				private int vNsEJaCjXQpAyNXhgTrBxwpiGpEY(int A_1, JoystickMap A_2, ActionElementMap A_3, bool A_4 = false, bool A_5 = false, List<ActionElementMap> A_6 = null)
				{
					if (A_1 < 0 || A_3 == null)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1)
						{
							num += this.gevypJiMULcqIcrLjEOYLkLusqcbA<JoystickMap>(ControllerType.Joystick, A_1, A_2, A_3, A_4, A_5, this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo, A_6);
						}
					}
					return num;
				}

				// Token: 0x06000F6D RID: 3949 RVA: 0x00064224 File Offset: 0x00062424
				private int vNsEJaCjXQpAyNXhgTrBxwpiGpEY(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, List<ActionElementMap> A_4 = null)
				{
					if (A_1.controllerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1.controllerId)
						{
							num += this.gevypJiMULcqIcrLjEOYLkLusqcbA<JoystickMap>(A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo, A_4);
						}
					}
					return num;
				}

				// Token: 0x06000F6E RID: 3950 RVA: 0x0001CAE7 File Offset: 0x0001ACE7
				private int wDuWmDxAezyjTrbpAzLxeaHcmUzK(KeyboardMap A_1, bool A_2 = false, bool A_3 = false, List<ActionElementMap> A_4 = null)
				{
					return this.gevypJiMULcqIcrLjEOYLkLusqcbA<KeyboardMap>(ControllerType.Keyboard, 0, A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.hrqetSOogktVIilwaCmJZiqEpkVb, A_4);
				}

				// Token: 0x06000F6F RID: 3951 RVA: 0x000642B0 File Offset: 0x000624B0
				private int wDuWmDxAezyjTrbpAzLxeaHcmUzK(KeyboardMap A_1, ActionElementMap A_2, bool A_3 = false, bool A_4 = false, List<ActionElementMap> A_5 = null)
				{
					return this.gevypJiMULcqIcrLjEOYLkLusqcbA<KeyboardMap>(ControllerType.Keyboard, 0, A_1, A_2, A_3, A_4, this.qaphobdakVIaivvjFduTdrrmNmbFb.hrqetSOogktVIilwaCmJZiqEpkVb, A_5);
				}

				// Token: 0x06000F70 RID: 3952 RVA: 0x0001CB01 File Offset: 0x0001AD01
				private int wDuWmDxAezyjTrbpAzLxeaHcmUzK(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, List<ActionElementMap> A_4 = null)
				{
					if (A_1.elementAssignmentType != ElementAssignmentType.KeyboardKey)
					{
						return 0;
					}
					return this.gevypJiMULcqIcrLjEOYLkLusqcbA<KeyboardMap>(A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.hrqetSOogktVIilwaCmJZiqEpkVb, A_4);
				}

				// Token: 0x06000F71 RID: 3953 RVA: 0x0001CB25 File Offset: 0x0001AD25
				private int JbmsubSjYmUUOBWmFvNFmgvJxQKV(MouseMap A_1, bool A_2 = false, bool A_3 = false, List<ActionElementMap> A_4 = null)
				{
					return this.gevypJiMULcqIcrLjEOYLkLusqcbA<MouseMap>(ControllerType.Mouse, 0, A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.cLuMKNxlVYYKkRfHVxNXTtIlLpKr, A_4);
				}

				// Token: 0x06000F72 RID: 3954 RVA: 0x000642D8 File Offset: 0x000624D8
				private int JbmsubSjYmUUOBWmFvNFmgvJxQKV(MouseMap A_1, ActionElementMap A_2, bool A_3 = false, bool A_4 = false, List<ActionElementMap> A_5 = null)
				{
					return this.gevypJiMULcqIcrLjEOYLkLusqcbA<MouseMap>(ControllerType.Mouse, 0, A_1, A_2, A_3, A_4, this.qaphobdakVIaivvjFduTdrrmNmbFb.cLuMKNxlVYYKkRfHVxNXTtIlLpKr, A_5);
				}

				// Token: 0x06000F73 RID: 3955 RVA: 0x0001CB3F File Offset: 0x0001AD3F
				private int JbmsubSjYmUUOBWmFvNFmgvJxQKV(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, List<ActionElementMap> A_4 = null)
				{
					if (A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return 0;
					}
					return this.gevypJiMULcqIcrLjEOYLkLusqcbA<MouseMap>(A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.cLuMKNxlVYYKkRfHVxNXTtIlLpKr, A_4);
				}

				// Token: 0x06000F74 RID: 3956 RVA: 0x00064300 File Offset: 0x00062500
				private int YSGHIkvqsxBPFHowxuwuGqDIqadj(int A_1, CustomControllerMap A_2, bool A_3 = false, bool A_4 = false, List<ActionElementMap> A_5 = null)
				{
					if (A_1 < 0 || A_2 == null)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1)
						{
							num += this.gevypJiMULcqIcrLjEOYLkLusqcbA<CustomControllerMap>(ControllerType.Custom, A_1, A_2, A_3, A_4, this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo, A_5);
						}
					}
					return num;
				}

				// Token: 0x06000F75 RID: 3957 RVA: 0x0006437C File Offset: 0x0006257C
				private int YSGHIkvqsxBPFHowxuwuGqDIqadj(int A_1, CustomControllerMap A_2, ActionElementMap A_3, bool A_4 = false, bool A_5 = false, List<ActionElementMap> A_6 = null)
				{
					if (A_1 < 0 || A_3 == null)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1)
						{
							num += this.gevypJiMULcqIcrLjEOYLkLusqcbA<CustomControllerMap>(ControllerType.Custom, A_1, A_2, A_3, A_4, A_5, this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo, A_6);
						}
					}
					return num;
				}

				// Token: 0x06000F76 RID: 3958 RVA: 0x000643F8 File Offset: 0x000625F8
				private int YSGHIkvqsxBPFHowxuwuGqDIqadj(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, List<ActionElementMap> A_4 = null)
				{
					if (A_1.controllerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1.controllerId)
						{
							num += this.gevypJiMULcqIcrLjEOYLkLusqcbA<CustomControllerMap>(A_1, A_2, A_3, this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo, A_4);
						}
					}
					return num;
				}

				// Token: 0x06000F77 RID: 3959 RVA: 0x00064484 File Offset: 0x00062684
				private bool TSTiYOBAzvFqlVlESlIbqLMtjAiKA<\u0001>(ControllerType A_1, int A_2, \u0001 A_3, bool A_4, bool A_5, kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0001> A_6) where \u0001 : ControllerMap
				{
					if (A_6 == null || A_3 == null)
					{
						return false;
					}
					InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(A_3.categoryId);
					if (mapCategory == null)
					{
						return false;
					}
					for (int i = 0; i < A_6.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						ControllerMap controllerMap = A_6.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
						if ((!A_4 || controllerMap.enabled) && (A_5 || !this.kqGvDtEKLWaPKGGObgfXbqYGEeVP(mapCategory, controllerMap)) && controllerMap.DoesElementAssignmentConflict(A_3, A_4))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06000F78 RID: 3960 RVA: 0x00064508 File Offset: 0x00062708
				private bool TSTiYOBAzvFqlVlESlIbqLMtjAiKA<\u0001>(ControllerType A_1, int A_2, \u0001 A_3, ActionElementMap A_4, bool A_5, bool A_6, kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0001> A_7) where \u0001 : ControllerMap
				{
					if (A_7 == null || A_4 == null)
					{
						return false;
					}
					InputMapCategory inputMapCategory = ((A_3 != null) ? ReInput.mapping.GetMapCategory(A_3.categoryId) : null);
					for (int i = 0; i < A_7.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						ControllerMap controllerMap = A_7.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
						if ((!A_5 || controllerMap.enabled) && (A_6 || !this.kqGvDtEKLWaPKGGObgfXbqYGEeVP(inputMapCategory, controllerMap)) && controllerMap.DoesElementAssignmentConflict(A_4, A_5))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06000F79 RID: 3961 RVA: 0x0006458C File Offset: 0x0006278C
				private bool TSTiYOBAzvFqlVlESlIbqLMtjAiKA<\u0001>(ElementAssignmentConflictCheck A_1, bool A_2, bool A_3, kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0001> A_4) where \u0001 : ControllerMap
				{
					if (A_4 == null)
					{
						return false;
					}
					Player player = ReInput.players.GetPlayer(A_1.playerId);
					if (player == null)
					{
						return false;
					}
					ControllerMap map = player.controllers.maps.GetMap(A_1.controllerType, A_1.controllerId, A_1.controllerMapId);
					InputMapCategory inputMapCategory = ((map != null) ? ReInput.mapping.GetMapCategory(map.categoryId) : ReInput.mapping.GetMapCategory(A_1.controllerMapCategoryId));
					if (inputMapCategory == null)
					{
						return false;
					}
					for (int i = 0; i < A_4.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						ControllerMap controllerMap = A_4.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
						if ((!A_2 || controllerMap.enabled) && (A_3 || !this.kqGvDtEKLWaPKGGObgfXbqYGEeVP(inputMapCategory, controllerMap)) && controllerMap.DoesElementAssignmentConflict(A_1, A_2))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06000F7A RID: 3962 RVA: 0x0001CB63 File Offset: 0x0001AD63
				private IEnumerable<ElementAssignmentConflictInfo> rsTpGGXkWYwySvJXSLTQRDKtjLCY<\u0001>(ControllerType A_1, int A_2, \u0001 A_3, bool A_4, bool A_5, kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0001> A_6) where \u0001 : ControllerMap
				{
					if (A_6 == null || A_3 == null)
					{
						yield break;
					}
					InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(A_3.categoryId);
					if (mapCategory == null)
					{
						yield break;
					}
					int num;
					for (int i = 0; i < A_6.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i = num + 1)
					{
						ControllerMap controllerMap = A_6.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
						if ((!A_4 || controllerMap.enabled) && (A_5 || !this.kqGvDtEKLWaPKGGObgfXbqYGEeVP(mapCategory, controllerMap)))
						{
							foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in controllerMap.ElementAssignmentConflicts(A_3, A_4))
							{
								yield return new ElementAssignmentConflictInfo(elementAssignmentConflictInfo)
								{
									playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc,
									controllerType = A_1,
									controllerId = A_2
								};
							}
							IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
						}
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06000F7B RID: 3963 RVA: 0x00064654 File Offset: 0x00062854
				private IEnumerable<ElementAssignmentConflictInfo> rsTpGGXkWYwySvJXSLTQRDKtjLCY<\u0001>(ControllerType A_1, int A_2, \u0001 A_3, ActionElementMap A_4, bool A_5, bool A_6, kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0001> A_7) where \u0001 : ControllerMap
				{
					if (A_7 == null || A_4 == null)
					{
						yield break;
					}
					InputMapCategory inputMapCategory = ((A_3 != null) ? ReInput.mapping.GetMapCategory(A_3.categoryId) : null);
					int num;
					for (int i = 0; i < A_7.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i = num + 1)
					{
						ControllerMap controllerMap = A_7.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
						if ((!A_5 || controllerMap.enabled) && (A_6 || !this.kqGvDtEKLWaPKGGObgfXbqYGEeVP(inputMapCategory, controllerMap)))
						{
							foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in controllerMap.ElementAssignmentConflicts(A_4, A_5))
							{
								yield return new ElementAssignmentConflictInfo(elementAssignmentConflictInfo)
								{
									playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc,
									controllerType = A_1,
									controllerId = A_2
								};
							}
							IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
						}
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06000F7C RID: 3964 RVA: 0x0001CBA0 File Offset: 0x0001ADA0
				private IEnumerable<ElementAssignmentConflictInfo> rsTpGGXkWYwySvJXSLTQRDKtjLCY<\u0001>(ElementAssignmentConflictCheck A_1, bool A_2, bool A_3, kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0001> A_4) where \u0001 : ControllerMap
				{
					if (A_4 == null)
					{
						yield break;
					}
					Player player = ReInput.players.GetPlayer(A_1.playerId);
					if (player == null)
					{
						yield break;
					}
					ControllerMap map = player.controllers.maps.GetMap(A_1.controllerType, A_1.controllerId, A_1.controllerMapId);
					InputMapCategory inputMapCategory = ((map != null) ? ReInput.mapping.GetMapCategory(map.categoryId) : ReInput.mapping.GetMapCategory(A_1.controllerMapCategoryId));
					if (inputMapCategory == null)
					{
						yield break;
					}
					int num;
					for (int i = 0; i < A_4.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i = num + 1)
					{
						ControllerMap controllerMap = A_4.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
						if ((!A_2 || controllerMap.enabled) && (A_3 || !this.kqGvDtEKLWaPKGGObgfXbqYGEeVP(inputMapCategory, controllerMap)))
						{
							foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in controllerMap.ElementAssignmentConflicts(A_1, A_2))
							{
								yield return new ElementAssignmentConflictInfo(elementAssignmentConflictInfo)
								{
									playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc,
									controllerType = A_1.controllerType,
									controllerId = A_1.controllerId
								};
							}
							IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
						}
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06000F7D RID: 3965 RVA: 0x000646A4 File Offset: 0x000628A4
				private int sMXxTYUgUyOQkcQbqabIIlpPYrelA<\u0001>(ControllerType A_1, int A_2, \u0001 A_3, bool A_4, bool A_5, kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0001> A_6) where \u0001 : ControllerMap
				{
					if (A_6 == null || A_3 == null)
					{
						return 0;
					}
					InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(A_3.categoryId);
					if (mapCategory == null)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < A_6.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						ControllerMap controllerMap = A_6.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
						if ((!A_4 || controllerMap.enabled) && (A_5 || !this.kqGvDtEKLWaPKGGObgfXbqYGEeVP(mapCategory, controllerMap)))
						{
							num += controllerMap.RemoveElementAssignmentConflicts(A_3, A_4);
						}
					}
					return num;
				}

				// Token: 0x06000F7E RID: 3966 RVA: 0x00064728 File Offset: 0x00062928
				private int sMXxTYUgUyOQkcQbqabIIlpPYrelA<\u0001>(ControllerType A_1, int A_2, \u0001 A_3, ActionElementMap A_4, bool A_5, bool A_6, kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0001> A_7) where \u0001 : ControllerMap
				{
					if (A_7 == null || A_4 == null)
					{
						return 0;
					}
					InputMapCategory inputMapCategory = ((A_3 != null) ? ReInput.mapping.GetMapCategory(A_3.categoryId) : null);
					int num = 0;
					for (int i = 0; i < A_7.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						ControllerMap controllerMap = A_7.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
						if ((!A_5 || controllerMap.enabled) && (A_6 || !this.kqGvDtEKLWaPKGGObgfXbqYGEeVP(inputMapCategory, controllerMap)))
						{
							num += controllerMap.RemoveElementAssignmentConflicts(A_4, A_5);
						}
					}
					return num;
				}

				// Token: 0x06000F7F RID: 3967 RVA: 0x000647AC File Offset: 0x000629AC
				private int sMXxTYUgUyOQkcQbqabIIlpPYrelA<\u0001>(ElementAssignmentConflictCheck A_1, bool A_2, bool A_3, kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0001> A_4) where \u0001 : ControllerMap
				{
					if (A_4 == null)
					{
						return 0;
					}
					Player player = ReInput.players.GetPlayer(A_1.playerId);
					if (player == null)
					{
						return 0;
					}
					ControllerMap map = player.controllers.maps.GetMap(A_1.controllerType, A_1.controllerId, A_1.controllerMapId);
					InputMapCategory inputMapCategory = ((map != null) ? ReInput.mapping.GetMapCategory(map.categoryId) : ReInput.mapping.GetMapCategory(A_1.controllerMapCategoryId));
					if (inputMapCategory == null)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < A_4.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						ControllerMap controllerMap = A_4.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
						if ((!A_2 || controllerMap.enabled) && (A_3 || !this.kqGvDtEKLWaPKGGObgfXbqYGEeVP(inputMapCategory, controllerMap)))
						{
							num += controllerMap.RemoveElementAssignmentConflicts(A_1, A_2);
						}
					}
					return num;
				}

				// Token: 0x06000F80 RID: 3968 RVA: 0x00064878 File Offset: 0x00062A78
				private int gevypJiMULcqIcrLjEOYLkLusqcbA<\u0001>(ControllerType A_1, int A_2, \u0001 A_3, bool A_4, bool A_5, kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0001> A_6, List<ActionElementMap> A_7 = null) where \u0001 : ControllerMap
				{
					if (A_7 != null)
					{
						A_7.Clear();
					}
					if (A_6 == null || A_3 == null)
					{
						return 0;
					}
					InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(A_3.categoryId);
					if (mapCategory == null)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < A_6.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						ControllerMap controllerMap = A_6.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
						if ((!A_4 || controllerMap.enabled) && (A_5 || !this.kqGvDtEKLWaPKGGObgfXbqYGEeVP(mapCategory, controllerMap)))
						{
							num += controllerMap.gevypJiMULcqIcrLjEOYLkLusqcbA(A_3, A_4, A_7, true);
						}
					}
					return num;
				}

				// Token: 0x06000F81 RID: 3969 RVA: 0x0006490C File Offset: 0x00062B0C
				private int gevypJiMULcqIcrLjEOYLkLusqcbA<\u0001>(ControllerType A_1, int A_2, \u0001 A_3, ActionElementMap A_4, bool A_5, bool A_6, kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0001> A_7, List<ActionElementMap> A_8 = null) where \u0001 : ControllerMap
				{
					if (A_8 != null)
					{
						A_8.Clear();
					}
					if (A_7 == null || A_4 == null)
					{
						return 0;
					}
					InputMapCategory inputMapCategory = ((A_3 != null) ? ReInput.mapping.GetMapCategory(A_3.categoryId) : null);
					int num = 0;
					for (int i = 0; i < A_7.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						ControllerMap controllerMap = A_7.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
						if ((!A_5 || controllerMap.enabled) && (A_6 || !this.kqGvDtEKLWaPKGGObgfXbqYGEeVP(inputMapCategory, controllerMap)))
						{
							num += controllerMap.gevypJiMULcqIcrLjEOYLkLusqcbA(A_4, A_5, A_8, true);
						}
					}
					return num;
				}

				// Token: 0x06000F82 RID: 3970 RVA: 0x0006499C File Offset: 0x00062B9C
				private int gevypJiMULcqIcrLjEOYLkLusqcbA<\u0001>(ElementAssignmentConflictCheck A_1, bool A_2, bool A_3, kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0001> A_4, List<ActionElementMap> A_5 = null) where \u0001 : ControllerMap
				{
					if (A_5 != null)
					{
						A_5.Clear();
					}
					if (A_4 == null)
					{
						return 0;
					}
					Player player = ReInput.players.GetPlayer(A_1.playerId);
					if (player == null)
					{
						return 0;
					}
					ControllerMap map = player.controllers.maps.GetMap(A_1.controllerType, A_1.controllerId, A_1.controllerMapId);
					InputMapCategory inputMapCategory = ((map != null) ? ReInput.mapping.GetMapCategory(map.categoryId) : ReInput.mapping.GetMapCategory(A_1.controllerMapCategoryId));
					if (inputMapCategory == null)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < A_4.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						ControllerMap controllerMap = A_4.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
						if ((!A_2 || controllerMap.enabled) && (A_3 || !this.kqGvDtEKLWaPKGGObgfXbqYGEeVP(inputMapCategory, controllerMap)))
						{
							num += controllerMap.gevypJiMULcqIcrLjEOYLkLusqcbA(A_1, A_2, A_5, true);
						}
					}
					return num;
				}

				// Token: 0x06000F83 RID: 3971 RVA: 0x00064A78 File Offset: 0x00062C78
				private bool kqGvDtEKLWaPKGGObgfXbqYGEeVP(InputMapCategory A_1, ControllerMap A_2)
				{
					if (A_1 == null || A_2 == null)
					{
						return false;
					}
					if (A_1.checkConflictsWithAllCategories)
					{
						return false;
					}
					IList<int> checkConflictsCategoryIds = A_1.checkConflictsCategoryIds;
					if (checkConflictsCategoryIds == null)
					{
						return true;
					}
					for (int i = 0; i < checkConflictsCategoryIds.Count; i++)
					{
						if (checkConflictsCategoryIds[i] == A_2.categoryId)
						{
							return false;
						}
					}
					return true;
				}

				// Token: 0x040008EC RID: 2284
				private readonly Player QoPzDigcAwRaeDvSAhRZwZAfJjYR;

				// Token: 0x040008ED RID: 2285
				private readonly Player.ControllerHelper qaphobdakVIaivvjFduTdrrmNmbFb;

				// Token: 0x040008EE RID: 2286
				private readonly int TJBlqEMqdAobgIXGnGqmmgxkkdye;
			}

			// Token: 0x02000161 RID: 353
			[DefaultMember("Item")]
			internal interface IQFmSQKbOBNeSBsHzBDKnbOzxlFB
			{
				// Token: 0x170003EC RID: 1004
				// (get) Token: 0x06000FD5 RID: 4053
				Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB ayfqrNCqXSxHiObArMAqAekDfwDfA { get; }

				// Token: 0x170003ED RID: 1005
				// (get) Token: 0x06000FD6 RID: 4054
				ControllerType qObjmOgjslXFJfPpZEpfkQcUwLBr { get; }

				// Token: 0x170003EE RID: 1006
				// (get) Token: 0x06000FD7 RID: 4055
				int wgnAONpkIEXkoTKPvuHuqNIPoOEL { get; }

				// Token: 0x06000FD8 RID: 4056
				bool oirkpidGrGGBVBwILhlOiBoRmAJx(Controller);

				// Token: 0x06000FD9 RID: 4057
				bool oirkpidGrGGBVBwILhlOiBoRmAJx(int);

				// Token: 0x06000FDA RID: 4058
				void vbAIBnhNPBBbpmleeRMDbxTDnRKeA(int);

				// Token: 0x06000FDB RID: 4059
				void vbAIBnhNPBBbpmleeRMDbxTDnRKeA(Controller);

				// Token: 0x06000FDC RID: 4060
				void MidOEmnvnVXRyPPsmsoZOdVQHIuk(int);

				// Token: 0x06000FDD RID: 4061
				Controller RlEkxOznXejsVEaEPDBrHSAOjDAV(int);

				// Token: 0x06000FDE RID: 4062
				Controller jhfUXOlURRfzFPpZQJGwvGgDcSXQ(string);

				// Token: 0x06000FDF RID: 4063
				int oduEuuzBeozCZJTpbQBXwPaWLmhB(Controller);

				// Token: 0x06000FE0 RID: 4064
				int oduEuuzBeozCZJTpbQBXwPaWLmhB(int);

				// Token: 0x06000FE1 RID: 4065
				int mCXadBNnZjVacnLaagATgxvKRqqu(string);

				// Token: 0x06000FE2 RID: 4066
				void XAirnyQMgVEOfKycQSuOAyFtPbzG();

				// Token: 0x06000FE3 RID: 4067
				Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB GLZwhBvxtSPdPZNMQYPcpByWaHpC(int);

				// Token: 0x06000FE4 RID: 4068
				Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB GLZwhBvxtSPdPZNMQYPcpByWaHpC(Controller);

				// Token: 0x06000FE5 RID: 4069
				void CPLqnglmlXPpwqAEdgAzOUMPrHtj(Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB);
			}

			// Token: 0x02000162 RID: 354
			internal interface DZfjMYxWohrqInvcBMFFRVMUWgFB
			{
				// Token: 0x170003EF RID: 1007
				// (get) Token: 0x06000FE6 RID: 4070
				KbwfhSEpYUYUWYJwQsSuhowhVJae ZbipOggctlfwHxEWpCkGjWzOEMLo { get; }

				// Token: 0x170003F0 RID: 1008
				// (get) Token: 0x06000FE7 RID: 4071
				Controller RSWmlfbhZHOlNoAFouVXPmljbOsJA { get; }

				// Token: 0x170003F1 RID: 1009
				// (get) Token: 0x06000FE8 RID: 4072
				double uorfYguwDDLEyYqscGyPQXbZMNzm { get; }
			}

			// Token: 0x02000163 RID: 355
			[DefaultMember("Item")]
			internal sealed class MYsiARxhzFlOtreEkGtydQxVelwyA<\u0001, \u0002> : Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB where \u0001 : Controller where \u0002 : ControllerMap
			{
				// Token: 0x170003F2 RID: 1010
				// (get) Token: 0x06000FE9 RID: 4073 RVA: 0x0001CEE5 File Offset: 0x0001B0E5
				public int wgnAONpkIEXkoTKPvuHuqNIPoOEL
				{
					get
					{
						return this.vYjHnCQVbkvuRaWxMeLGuWEpchOV.Count;
					}
				}

				// Token: 0x170003F3 RID: 1011
				// (get) Token: 0x06000FEA RID: 4074 RVA: 0x0001CEF2 File Offset: 0x0001B0F2
				public IList<\u0001> RTfeXhWFTRbWRGnydjYCEjaPcnfB
				{
					get
					{
						return this.tvUDdpxhSvFIViMclqAJdlEzOWKl;
					}
				}

				// Token: 0x170003F4 RID: 1012
				// (get) Token: 0x06000FEB RID: 4075 RVA: 0x0001CEFA File Offset: 0x0001B0FA
				public Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<\u0001, \u0002>.LFLdlCfArBbkZJmAhmaIuUGJcANV ayfqrNCqXSxHiObArMAqAekDfwDfA
				{
					get
					{
						return this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[A_1];
					}
				}

				// Token: 0x170003F5 RID: 1013
				// (get) Token: 0x06000FEC RID: 4076 RVA: 0x0001CF08 File Offset: 0x0001B108
				public ControllerType qObjmOgjslXFJfPpZEpfkQcUwLBr
				{
					get
					{
						return this.VvKMhqlCmZMKieqmrpvBkjjVjVkf;
					}
				}

				// Token: 0x06000FED RID: 4077 RVA: 0x00065F60 File Offset: 0x00064160
				public MYsiARxhzFlOtreEkGtydQxVelwyA()
				{
					if (HlJJhrOCNRZFbalBBztYxXocpltn.aYUsjZWvqrLJYFCLQJDUJDDLrZKm<\u0001>() != typeof(\u0002))
					{
						throw new Exception(typeof(\u0001).Name + " cannot be used with a map of type " + typeof(\u0002).Name);
					}
					this.VvKMhqlCmZMKieqmrpvBkjjVjVkf = HlJJhrOCNRZFbalBBztYxXocpltn.SAIzpTvsQdYzteoYEwKwiqZujIEA(typeof(\u0001));
					this.vYjHnCQVbkvuRaWxMeLGuWEpchOV = new List<Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<\u0001, \u0002>.LFLdlCfArBbkZJmAhmaIuUGJcANV>();
					this.SbLsfmeGanQtAZQlpcJWdrdpqztvA = new List<\u0001>();
					this.tvUDdpxhSvFIViMclqAJdlEzOWKl = new ReadOnlyCollection<\u0001>(this.SbLsfmeGanQtAZQlpcJWdrdpqztvA);
				}

				// Token: 0x06000FEE RID: 4078 RVA: 0x00065FF0 File Offset: 0x000641F0
				public Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<\u0001, \u0002>.LFLdlCfArBbkZJmAhmaIuUGJcANV GLZwhBvxtSPdPZNMQYPcpByWaHpC(int A_1)
				{
					if (this.VvKMhqlCmZMKieqmrpvBkjjVjVkf == ControllerType.Keyboard || this.VvKMhqlCmZMKieqmrpvBkjjVjVkf == ControllerType.Mouse)
					{
						A_1 = 0;
					}
					int num = this.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_1);
					if (num < 0)
					{
						return null;
					}
					return this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[num];
				}

				// Token: 0x06000FEF RID: 4079 RVA: 0x0001CF10 File Offset: 0x0001B110
				public Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<\u0001, \u0002>.LFLdlCfArBbkZJmAhmaIuUGJcANV GLZwhBvxtSPdPZNMQYPcpByWaHpC(\u0001 A_1)
				{
					if (A_1 == null)
					{
						return null;
					}
					return this.GLZwhBvxtSPdPZNMQYPcpByWaHpC(A_1.id);
				}

				// Token: 0x06000FF0 RID: 4080 RVA: 0x0001CF2D File Offset: 0x0001B12D
				public void CPLqnglmlXPpwqAEdgAzOUMPrHtj(Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<\u0001, \u0002>.LFLdlCfArBbkZJmAhmaIuUGJcANV A_1)
				{
					if (A_1 == null)
					{
						return;
					}
					this.vYjHnCQVbkvuRaWxMeLGuWEpchOV.Add(A_1);
					this.SbLsfmeGanQtAZQlpcJWdrdpqztvA.Add(A_1.RSWmlfbhZHOlNoAFouVXPmljbOsJA);
				}

				// Token: 0x06000FF1 RID: 4081 RVA: 0x0006602C File Offset: 0x0006422C
				public void vbAIBnhNPBBbpmleeRMDbxTDnRKeA(int A_1)
				{
					if (this.VvKMhqlCmZMKieqmrpvBkjjVjVkf == ControllerType.Keyboard || this.VvKMhqlCmZMKieqmrpvBkjjVjVkf == ControllerType.Mouse)
					{
						A_1 = 0;
					}
					if (this.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_1) < 0)
					{
						return;
					}
					for (int i = 0; i < this.vYjHnCQVbkvuRaWxMeLGuWEpchOV.Count; i++)
					{
						if (this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[i].RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1)
						{
							this.MidOEmnvnVXRyPPsmsoZOdVQHIuk(i);
							return;
						}
					}
				}

				// Token: 0x06000FF2 RID: 4082 RVA: 0x0001CF50 File Offset: 0x0001B150
				public void vbAIBnhNPBBbpmleeRMDbxTDnRKeA(\u0001 A_1)
				{
					if (A_1 == null)
					{
						return;
					}
					if (A_1.type != this.VvKMhqlCmZMKieqmrpvBkjjVjVkf)
					{
						return;
					}
					this.vbAIBnhNPBBbpmleeRMDbxTDnRKeA(A_1.id);
				}

				// Token: 0x06000FF3 RID: 4083 RVA: 0x0001CF80 File Offset: 0x0001B180
				public void MidOEmnvnVXRyPPsmsoZOdVQHIuk(int A_1)
				{
					if (A_1 < 0 || A_1 >= this.vYjHnCQVbkvuRaWxMeLGuWEpchOV.Count)
					{
						return;
					}
					this.vYjHnCQVbkvuRaWxMeLGuWEpchOV.RemoveAt(A_1);
					this.SbLsfmeGanQtAZQlpcJWdrdpqztvA.RemoveAt(A_1);
				}

				// Token: 0x06000FF4 RID: 4084 RVA: 0x00066094 File Offset: 0x00064294
				public \u0001 RlEkxOznXejsVEaEPDBrHSAOjDAV(int A_1)
				{
					if (this.VvKMhqlCmZMKieqmrpvBkjjVjVkf == ControllerType.Keyboard || this.VvKMhqlCmZMKieqmrpvBkjjVjVkf == ControllerType.Mouse)
					{
						A_1 = 0;
					}
					int num = this.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_1);
					if (num < 0)
					{
						return default(\u0001);
					}
					return this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[num].RSWmlfbhZHOlNoAFouVXPmljbOsJA;
				}

				// Token: 0x06000FF5 RID: 4085 RVA: 0x000660DC File Offset: 0x000642DC
				public bool oirkpidGrGGBVBwILhlOiBoRmAJx(int A_1)
				{
					if (this.VvKMhqlCmZMKieqmrpvBkjjVjVkf == ControllerType.Keyboard || this.VvKMhqlCmZMKieqmrpvBkjjVjVkf == ControllerType.Mouse)
					{
						A_1 = 0;
					}
					if (A_1 < 0)
					{
						return false;
					}
					for (int i = 0; i < this.vYjHnCQVbkvuRaWxMeLGuWEpchOV.Count; i++)
					{
						if (this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[i].RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1)
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06000FF6 RID: 4086 RVA: 0x0001CFAD File Offset: 0x0001B1AD
				public bool oirkpidGrGGBVBwILhlOiBoRmAJx(\u0001 A_1)
				{
					return A_1 != null && A_1.type == this.VvKMhqlCmZMKieqmrpvBkjjVjVkf && this.oirkpidGrGGBVBwILhlOiBoRmAJx(A_1.id);
				}

				// Token: 0x06000FF7 RID: 4087 RVA: 0x0006613C File Offset: 0x0006433C
				public int oduEuuzBeozCZJTpbQBXwPaWLmhB(int A_1)
				{
					if (this.VvKMhqlCmZMKieqmrpvBkjjVjVkf == ControllerType.Keyboard || this.VvKMhqlCmZMKieqmrpvBkjjVjVkf == ControllerType.Mouse)
					{
						A_1 = 0;
					}
					if (A_1 < 0)
					{
						return -1;
					}
					for (int i = 0; i < this.vYjHnCQVbkvuRaWxMeLGuWEpchOV.Count; i++)
					{
						if (this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[i].RSWmlfbhZHOlNoAFouVXPmljbOsJA.id == A_1)
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06000FF8 RID: 4088 RVA: 0x0001CFDF File Offset: 0x0001B1DF
				public int oduEuuzBeozCZJTpbQBXwPaWLmhB(\u0001 A_1)
				{
					if (A_1 == null)
					{
						return -1;
					}
					if (A_1.type != this.VvKMhqlCmZMKieqmrpvBkjjVjVkf)
					{
						return -1;
					}
					return this.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_1.id);
				}

				// Token: 0x06000FF9 RID: 4089 RVA: 0x0006619C File Offset: 0x0006439C
				public int mCXadBNnZjVacnLaagATgxvKRqqu(string A_1)
				{
					if (A_1 == null || A_1 == string.Empty)
					{
						return -1;
					}
					for (int i = 0; i < this.vYjHnCQVbkvuRaWxMeLGuWEpchOV.Count; i++)
					{
						if (this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[i].RSWmlfbhZHOlNoAFouVXPmljbOsJA.tag.Equals(A_1, 5))
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06000FFA RID: 4090 RVA: 0x0001D011 File Offset: 0x0001B211
				public void XAirnyQMgVEOfKycQSuOAyFtPbzG()
				{
					this.vYjHnCQVbkvuRaWxMeLGuWEpchOV.Clear();
					this.SbLsfmeGanQtAZQlpcJWdrdpqztvA.Clear();
				}

				// Token: 0x170003F6 RID: 1014
				// (get) Token: 0x06000FFB RID: 4091 RVA: 0x0001CEFA File Offset: 0x0001B0FA
				Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB.bBwiljdSjkEvkDbhItOXJKEBdwicC
				{
					get
					{
						return this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[A_1];
					}
				}

				// Token: 0x06000FFC RID: 4092 RVA: 0x0001D029 File Offset: 0x0001B229
				Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB.QNpDjytMzeySRSTdkCXFzSOidRDn(int A_1)
				{
					return this.GLZwhBvxtSPdPZNMQYPcpByWaHpC(A_1);
				}

				// Token: 0x06000FFD RID: 4093 RVA: 0x0001D032 File Offset: 0x0001B232
				Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB.QNpDjytMzeySRSTdkCXFzSOidRDn(Controller A_1)
				{
					if (!(A_1 is \u0001))
					{
						return null;
					}
					return this.GLZwhBvxtSPdPZNMQYPcpByWaHpC(A_1 as \u0001);
				}

				// Token: 0x06000FFE RID: 4094 RVA: 0x0001D059 File Offset: 0x0001B259
				void Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB.SKfEFqtduNstmNjdrhuNbrIvtyZC(Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB A_1)
				{
					this.CPLqnglmlXPpwqAEdgAzOUMPrHtj((Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<\u0001, \u0002>.LFLdlCfArBbkZJmAhmaIuUGJcANV)A_1);
				}

				// Token: 0x06000FFF RID: 4095 RVA: 0x0001D067 File Offset: 0x0001B267
				void Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB.zqYzXaxNdBWbuBUwxOuQXWSraKip(Controller A_1)
				{
					this.vbAIBnhNPBBbpmleeRMDbxTDnRKeA(A_1 as \u0001);
				}

				// Token: 0x06001000 RID: 4096 RVA: 0x0001D07A File Offset: 0x0001B27A
				Controller Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB.gVIevJzIPUCPXfeLgUShlkPUIdSz(int A_1)
				{
					return this.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
				}

				// Token: 0x06001001 RID: 4097 RVA: 0x0001D088 File Offset: 0x0001B288
				bool Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB.KcjASJiQvljbvfoPFARiSlDIVvHic(Controller A_1)
				{
					return this.oirkpidGrGGBVBwILhlOiBoRmAJx(A_1 as \u0001);
				}

				// Token: 0x06001002 RID: 4098 RVA: 0x0001D09B File Offset: 0x0001B29B
				int Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB.sRynNXCJkZdxQDdxJKqhlBsOhplGA(Controller A_1)
				{
					return this.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_1 as \u0001);
				}

				// Token: 0x06001003 RID: 4099 RVA: 0x000661F8 File Offset: 0x000643F8
				Controller Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB.hEeUEzmpFTcxbFFCZZXAsCaUUWLAA(string A_1)
				{
					int num = this.mCXadBNnZjVacnLaagATgxvKRqqu(A_1);
					if (num < 0)
					{
						return null;
					}
					return this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[num].RSWmlfbhZHOlNoAFouVXPmljbOsJA;
				}

				// Token: 0x0400097A RID: 2426
				private List<Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<\u0001, \u0002>.LFLdlCfArBbkZJmAhmaIuUGJcANV> vYjHnCQVbkvuRaWxMeLGuWEpchOV;

				// Token: 0x0400097B RID: 2427
				private List<\u0001> SbLsfmeGanQtAZQlpcJWdrdpqztvA;

				// Token: 0x0400097C RID: 2428
				private ReadOnlyCollection<\u0001> tvUDdpxhSvFIViMclqAJdlEzOWKl;

				// Token: 0x0400097D RID: 2429
				private readonly ControllerType VvKMhqlCmZMKieqmrpvBkjjVjVkf;

				// Token: 0x02000164 RID: 356
				public class LFLdlCfArBbkZJmAhmaIuUGJcANV : Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB
				{
					// Token: 0x170003F7 RID: 1015
					// (get) Token: 0x06001004 RID: 4100 RVA: 0x0001D0AE File Offset: 0x0001B2AE
					Controller Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB.lKGoaXFzPjgIHJjbRrkLCkpsvVgt
					{
						get
						{
							return this.RSWmlfbhZHOlNoAFouVXPmljbOsJA;
						}
					}

					// Token: 0x170003F8 RID: 1016
					// (get) Token: 0x06001005 RID: 4101 RVA: 0x0001D0BB File Offset: 0x0001B2BB
					KbwfhSEpYUYUWYJwQsSuhowhVJae Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB.MdadoxJgPFjwCtVlLWsniFbCEuPMA
					{
						get
						{
							return this.ZbipOggctlfwHxEWpCkGjWzOEMLo;
						}
					}

					// Token: 0x170003F9 RID: 1017
					// (get) Token: 0x06001006 RID: 4102 RVA: 0x0001D0C3 File Offset: 0x0001B2C3
					double Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB.gQVyIqxmKfhsewJxyplYKWVyMWZJ
					{
						get
						{
							return this.uorfYguwDDLEyYqscGyPQXbZMNzm;
						}
					}

					// Token: 0x06001007 RID: 4103 RVA: 0x0001D0CB File Offset: 0x0001B2CB
					public LFLdlCfArBbkZJmAhmaIuUGJcANV(\u0001 A_1, kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0002> A_2)
					{
						this.RSWmlfbhZHOlNoAFouVXPmljbOsJA = A_1;
						this.ZbipOggctlfwHxEWpCkGjWzOEMLo = A_2;
					}

					// Token: 0x06001008 RID: 4104 RVA: 0x0001D0E1 File Offset: 0x0001B2E1
					public void xMDutPRarjSykMyhDsCwGeTEIhSW()
					{
						this.uorfYguwDDLEyYqscGyPQXbZMNzm = ReInput.unscaledTime;
					}

					// Token: 0x0400097E RID: 2430
					public \u0001 RSWmlfbhZHOlNoAFouVXPmljbOsJA;

					// Token: 0x0400097F RID: 2431
					public kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0002> ZbipOggctlfwHxEWpCkGjWzOEMLo;

					// Token: 0x04000980 RID: 2432
					public double uorfYguwDDLEyYqscGyPQXbZMNzm;
				}
			}

			// Token: 0x02000165 RID: 357
			internal class MLWjRzFkxqKwAmHzllUBgaxWiSDF
			{
				// Token: 0x06001009 RID: 4105 RVA: 0x0001D0EE File Offset: 0x0001B2EE
				public Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB tPGZiZUoqFVehDVjwvSVKPCJRKGo(int A_1)
				{
					return this.pbVABimeyPfeNYMEkmROqskXcHUW[A_1];
				}

				// Token: 0x0600100A RID: 4106 RVA: 0x0001D0F8 File Offset: 0x0001B2F8
				public ControllerType XTHWpbJIAmOoRnsBgUCJiAgOjelC(int A_1)
				{
					return this.GAcCoAHFcvoagAdGQZsixRsPwoSB[A_1];
				}

				// Token: 0x0600100B RID: 4107 RVA: 0x0001D102 File Offset: 0x0001B302
				public MLWjRzFkxqKwAmHzllUBgaxWiSDF(int A_1)
				{
					this.wgnAONpkIEXkoTKPvuHuqNIPoOEL = MathTools.Max(0, A_1);
					this.GAcCoAHFcvoagAdGQZsixRsPwoSB = new ControllerType[A_1];
					this.pbVABimeyPfeNYMEkmROqskXcHUW = new Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB[A_1];
				}

				// Token: 0x0600100C RID: 4108 RVA: 0x0006622C File Offset: 0x0006442C
				public Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType A_1)
				{
					for (int i = 0; i < this.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						if (A_1 == this.GAcCoAHFcvoagAdGQZsixRsPwoSB[i])
						{
							return this.pbVABimeyPfeNYMEkmROqskXcHUW[i];
						}
					}
					throw new Exception("Value is not in the set.");
				}

				// Token: 0x0600100D RID: 4109 RVA: 0x0001D12F File Offset: 0x0001B32F
				public void McXfGBWgKYGFyfZoqOdLuGQFgEun(int A_1, ControllerType A_2, Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB A_3)
				{
					this.GAcCoAHFcvoagAdGQZsixRsPwoSB[A_1] = A_2;
					this.pbVABimeyPfeNYMEkmROqskXcHUW[A_1] = A_3;
				}

				// Token: 0x04000981 RID: 2433
				public readonly int wgnAONpkIEXkoTKPvuHuqNIPoOEL;

				// Token: 0x04000982 RID: 2434
				private ControllerType[] GAcCoAHFcvoagAdGQZsixRsPwoSB;

				// Token: 0x04000983 RID: 2435
				private Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB[] pbVABimeyPfeNYMEkmROqskXcHUW;
			}

			// Token: 0x02000166 RID: 358
			private class NutFsIdRyYnFNOWdSgsxvfamhKpt
			{
				// Token: 0x0600100E RID: 4110 RVA: 0x0001D143 File Offset: 0x0001B343
				public NutFsIdRyYnFNOWdSgsxvfamhKpt(Player A_1)
				{
					this.QoPzDigcAwRaeDvSAhRZwZAfJjYR = A_1;
					this.HLqYFnrOrcGyIqtNUbujVtjuCbbY = new List<Player.ControllerHelper.NutFsIdRyYnFNOWdSgsxvfamhKpt.xckuOdsaXSTuTcdhxIryqKXtbzYv>();
				}

				// Token: 0x0600100F RID: 4111 RVA: 0x00066268 File Offset: 0x00064468
				public void XDkWtdIRpYmqsRLMnYYZFeZOYzGh(Joystick A_1, kydvEFJhKrjRITsJqSgaMLhYJyHh<JoystickMap> A_2)
				{
					for (int i = 0; i < this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count; i++)
					{
						Player.ControllerHelper.NutFsIdRyYnFNOWdSgsxvfamhKpt.xckuOdsaXSTuTcdhxIryqKXtbzYv xckuOdsaXSTuTcdhxIryqKXtbzYv = this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i];
						if (xckuOdsaXSTuTcdhxIryqKXtbzYv.ghpOrUdHulVFvxJzRJbtvBjJgwGHA == A_1.id)
						{
							xckuOdsaXSTuTcdhxIryqKXtbzYv.ZbipOggctlfwHxEWpCkGjWzOEMLo = A_2;
							xckuOdsaXSTuTcdhxIryqKXtbzYv.FUQDFCeuLLDUZRyjVGqQBPzUoRiWA = ReInput.realTime;
							return;
						}
					}
					Player.ControllerHelper.NutFsIdRyYnFNOWdSgsxvfamhKpt.xckuOdsaXSTuTcdhxIryqKXtbzYv xckuOdsaXSTuTcdhxIryqKXtbzYv2 = new Player.ControllerHelper.NutFsIdRyYnFNOWdSgsxvfamhKpt.xckuOdsaXSTuTcdhxIryqKXtbzYv(A_1.id, A_2, ReInput.realTime);
					this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Add(xckuOdsaXSTuTcdhxIryqKXtbzYv2);
				}

				// Token: 0x06001010 RID: 4112 RVA: 0x0001D15D File Offset: 0x0001B35D
				public void XDkWtdIRpYmqsRLMnYYZFeZOYzGh(Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<Joystick, JoystickMap>.LFLdlCfArBbkZJmAhmaIuUGJcANV A_1)
				{
					this.XDkWtdIRpYmqsRLMnYYZFeZOYzGh(A_1.RSWmlfbhZHOlNoAFouVXPmljbOsJA, A_1.ZbipOggctlfwHxEWpCkGjWzOEMLo);
				}

				// Token: 0x06001011 RID: 4113 RVA: 0x000662D8 File Offset: 0x000644D8
				public void HNCnkRVtIVcRtaoUCpsdukAzDzyr()
				{
					for (int i = 0; i < this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count; i++)
					{
						if (!this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.controllers.ContainsController(ControllerType.Joystick, this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].ghpOrUdHulVFvxJzRJbtvBjJgwGHA))
						{
							this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].ZbipOggctlfwHxEWpCkGjWzOEMLo = null;
						}
					}
				}

				// Token: 0x06001012 RID: 4114 RVA: 0x00066334 File Offset: 0x00064534
				public Player.ControllerHelper.NutFsIdRyYnFNOWdSgsxvfamhKpt.xckuOdsaXSTuTcdhxIryqKXtbzYv goZSKTlqNMpceFYwZgATMyxYugrQ(int A_1)
				{
					int num = this.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_1);
					if (num < 0)
					{
						return null;
					}
					return this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[num];
				}

				// Token: 0x06001013 RID: 4115 RVA: 0x0006635C File Offset: 0x0006455C
				public bool oirkpidGrGGBVBwILhlOiBoRmAJx(int A_1)
				{
					for (int i = 0; i < this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count; i++)
					{
						if (this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].ghpOrUdHulVFvxJzRJbtvBjJgwGHA == A_1)
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06001014 RID: 4116 RVA: 0x00066398 File Offset: 0x00064598
				public int oduEuuzBeozCZJTpbQBXwPaWLmhB(int A_1)
				{
					for (int i = 0; i < this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count; i++)
					{
						if (this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].ghpOrUdHulVFvxJzRJbtvBjJgwGHA == A_1)
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001015 RID: 4117 RVA: 0x0001D171 File Offset: 0x0001B371
				public void XAirnyQMgVEOfKycQSuOAyFtPbzG()
				{
					this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Clear();
				}

				// Token: 0x04000984 RID: 2436
				private readonly List<Player.ControllerHelper.NutFsIdRyYnFNOWdSgsxvfamhKpt.xckuOdsaXSTuTcdhxIryqKXtbzYv> HLqYFnrOrcGyIqtNUbujVtjuCbbY;

				// Token: 0x04000985 RID: 2437
				private readonly Player QoPzDigcAwRaeDvSAhRZwZAfJjYR;

				// Token: 0x02000167 RID: 359
				public class xckuOdsaXSTuTcdhxIryqKXtbzYv
				{
					// Token: 0x06001016 RID: 4118 RVA: 0x0001D17E File Offset: 0x0001B37E
					public xckuOdsaXSTuTcdhxIryqKXtbzYv(int A_1, kydvEFJhKrjRITsJqSgaMLhYJyHh<JoystickMap> A_2, double A_3)
					{
						this.ghpOrUdHulVFvxJzRJbtvBjJgwGHA = A_1;
						this.ZbipOggctlfwHxEWpCkGjWzOEMLo = A_2;
						this.FUQDFCeuLLDUZRyjVGqQBPzUoRiWA = A_3;
					}

					// Token: 0x04000986 RID: 2438
					public int ghpOrUdHulVFvxJzRJbtvBjJgwGHA;

					// Token: 0x04000987 RID: 2439
					public kydvEFJhKrjRITsJqSgaMLhYJyHh<JoystickMap> ZbipOggctlfwHxEWpCkGjWzOEMLo;

					// Token: 0x04000988 RID: 2440
					public double FUQDFCeuLLDUZRyjVGqQBPzUoRiWA;
				}
			}

			// Token: 0x02000168 RID: 360
			[Browsable(false)]
			[EditorBrowsable(1)]
			public sealed class MapHelper : CodeHelper
			{
				// Token: 0x06001017 RID: 4119 RVA: 0x000663D4 File Offset: 0x000645D4
				internal MapHelper(Player A_1, Player.ControllerHelper A_2, bbMuRPYWjKCvjepVeNbEOzLQMFvp A_3, ControllerMapLayoutManager.nOtansuTQNETpiIAFLyWZtWaFGBxA A_4, ControllerMapEnabler.lrBwLqLFedzNwAsPkFqzHmQVXoDp A_5)
				{
					this.TJBlqEMqdAobgIXGnGqmmgxkkdye = ReInput.id;
					this.QoPzDigcAwRaeDvSAhRZwZAfJjYR = A_1;
					this.qaphobdakVIaivvjFduTdrrmNmbFb = A_2;
					this.InBXiqwlGsJFOjgFjPAZKjdKiUWG = A_3;
					this.CLKGcVNAYgkoZScFBUOeHxjFVEJk = new ControllerMapEnabler(A_1, A_5);
					this.gjJcUCmrjXDSprVSMYdFlfczKLUP = new ControllerMapLayoutManager(A_1, A_4);
					this.gjJcUCmrjXDSprVSMYdFlfczKLUP.TcoLiMZlgfcAtdwCXLyXKLFteufs += new Action(this.CLKGcVNAYgkoZScFBUOeHxjFVEJk.Apply);
				}

				// Token: 0x170003FA RID: 1018
				// (get) Token: 0x06001018 RID: 4120 RVA: 0x0001D19B File Offset: 0x0001B39B
				public ControllerMapLayoutManager layoutManager
				{
					get
					{
						return this.gjJcUCmrjXDSprVSMYdFlfczKLUP;
					}
				}

				// Token: 0x170003FB RID: 1019
				// (get) Token: 0x06001019 RID: 4121 RVA: 0x0001D1A3 File Offset: 0x0001B3A3
				public ControllerMapEnabler mapEnabler
				{
					get
					{
						return this.CLKGcVNAYgkoZScFBUOeHxjFVEJk;
					}
				}

				// Token: 0x0600101A RID: 4122 RVA: 0x0001D1AB File Offset: 0x0001B3AB
				public void LoadMap<T>(int controllerId, int categoryId, int layoutId) where T : ControllerMap
				{
					this.XUUcpSLyfnUCKKrRjNbmjidNlFau<T>(controllerId, categoryId, layoutId, BoolOption.Default);
				}

				// Token: 0x0600101B RID: 4123 RVA: 0x0001D1B7 File Offset: 0x0001B3B7
				public void LoadMap<T>(int controllerId, string categoryName, string layoutName) where T : ControllerMap
				{
					this.XUUcpSLyfnUCKKrRjNbmjidNlFau<T>(controllerId, categoryName, layoutName, BoolOption.Default);
				}

				// Token: 0x0600101C RID: 4124 RVA: 0x0001D1C3 File Offset: 0x0001B3C3
				public void LoadMap(ControllerType controllerType, int controllerId, int categoryId, int layoutId)
				{
					this.XUUcpSLyfnUCKKrRjNbmjidNlFau(controllerType, controllerId, categoryId, layoutId, BoolOption.Default);
				}

				// Token: 0x0600101D RID: 4125 RVA: 0x0001D1D1 File Offset: 0x0001B3D1
				public void LoadMap(ControllerType controllerType, int controllerId, string categoryName, string layoutName)
				{
					this.XUUcpSLyfnUCKKrRjNbmjidNlFau(controllerType, controllerId, categoryName, layoutName, BoolOption.Default);
				}

				// Token: 0x0600101E RID: 4126 RVA: 0x0001D1DF File Offset: 0x0001B3DF
				public void LoadMap<T>(int controllerId, int categoryId, int layoutId, bool startEnabled) where T : ControllerMap
				{
					this.XUUcpSLyfnUCKKrRjNbmjidNlFau<T>(controllerId, categoryId, layoutId, startEnabled ? BoolOption.True : BoolOption.False);
				}

				// Token: 0x0600101F RID: 4127 RVA: 0x0001D1F2 File Offset: 0x0001B3F2
				public void LoadMap<T>(int controllerId, string categoryName, string layoutName, bool startEnabled) where T : ControllerMap
				{
					this.XUUcpSLyfnUCKKrRjNbmjidNlFau<T>(controllerId, categoryName, layoutName, startEnabled ? BoolOption.True : BoolOption.False);
				}

				// Token: 0x06001020 RID: 4128 RVA: 0x0001D205 File Offset: 0x0001B405
				public void LoadMap(ControllerType controllerType, int controllerId, int categoryId, int layoutId, bool startEnabled)
				{
					this.XUUcpSLyfnUCKKrRjNbmjidNlFau(controllerType, controllerId, categoryId, layoutId, startEnabled ? BoolOption.True : BoolOption.False);
				}

				// Token: 0x06001021 RID: 4129 RVA: 0x0001D21A File Offset: 0x0001B41A
				public void LoadMap(ControllerType controllerType, int controllerId, string categoryName, string layoutName, bool startEnabled)
				{
					this.XUUcpSLyfnUCKKrRjNbmjidNlFau(controllerType, controllerId, categoryName, layoutName, startEnabled ? BoolOption.True : BoolOption.False);
				}

				// Token: 0x06001022 RID: 4130 RVA: 0x0001D22F File Offset: 0x0001B42F
				private void XUUcpSLyfnUCKKrRjNbmjidNlFau<\u0001>(int A_1, int A_2, int A_3, BoolOption A_4) where \u0001 : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.ASIDeQTpixwLdNAhmDTZEAxEqwWS(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<\u0001>(), A_1, A_2, A_3, A_4);
				}

				// Token: 0x06001023 RID: 4131 RVA: 0x0001D25B File Offset: 0x0001B45B
				private void XUUcpSLyfnUCKKrRjNbmjidNlFau<\u0001>(int A_1, string A_2, string A_3, BoolOption A_4) where \u0001 : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.ASIDeQTpixwLdNAhmDTZEAxEqwWS(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<\u0001>(), A_1, A_2, A_3, A_4);
				}

				// Token: 0x06001024 RID: 4132 RVA: 0x0001D287 File Offset: 0x0001B487
				private void XUUcpSLyfnUCKKrRjNbmjidNlFau(ControllerType A_1, int A_2, int A_3, int A_4, BoolOption A_5)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.ASIDeQTpixwLdNAhmDTZEAxEqwWS(A_1, A_2, A_3, A_4, A_5);
				}

				// Token: 0x06001025 RID: 4133 RVA: 0x0001D2B0 File Offset: 0x0001B4B0
				private void XUUcpSLyfnUCKKrRjNbmjidNlFau(ControllerType A_1, int A_2, string A_3, string A_4, BoolOption A_5)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.ASIDeQTpixwLdNAhmDTZEAxEqwWS(A_1, A_2, A_3, A_4, A_5);
				}

				// Token: 0x06001026 RID: 4134 RVA: 0x0001D2D9 File Offset: 0x0001B4D9
				public IEnumerable<ControllerMap> GetAllMaps()
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						yield break;
					}
					int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					int num3;
					for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i = num3 + 1)
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i);
						int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < num; j = num3 + 1)
						{
							KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo;
							int num2 = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
							for (int k = 0; k < num2; k = num3 + 1)
							{
								yield return kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(k);
								num3 = k;
							}
							kbwfhSEpYUYUWYJwQsSuhowhVJae = null;
							num3 = j;
						}
						iqfmSQKbOBNeSBsHzBDKnbOzxlFB = null;
						num3 = i;
					}
					yield break;
				}

				// Token: 0x06001027 RID: 4135 RVA: 0x00066440 File Offset: 0x00064640
				public int GetAllMaps(List<ControllerMap> results)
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
					int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i);
						int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < num; j++)
						{
							iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo.wacEQJUJVIVQryyOPOoBuIxoJNnW(results, true);
						}
					}
					return results.Count;
				}

				// Token: 0x06001028 RID: 4136 RVA: 0x0001D2E9 File Offset: 0x0001B4E9
				public IEnumerable<T> GetAllMaps<T>() where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						yield break;
					}
					ControllerType controllerType;
					if (HlJJhrOCNRZFbalBBztYxXocpltn.wrlmJxNhzqfohJfSPdvxSiihxDuf<\u0001>(out controllerType))
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
						int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						int num3;
						for (int i = 0; i < num; i = num3 + 1)
						{
							KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo;
							int num2 = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
							for (int j = 0; j < num2; j = num3 + 1)
							{
								yield return (\u0001)((object)kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(j));
								num3 = j;
							}
							kbwfhSEpYUYUWYJwQsSuhowhVJae = null;
							num3 = i;
						}
						iqfmSQKbOBNeSBsHzBDKnbOzxlFB = null;
					}
					else
					{
						int num = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						int num3;
						for (int i = 0; i < num; i = num3 + 1)
						{
							Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i);
							int num2 = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
							for (int j = 0; j < num2; j = num3 + 1)
							{
								KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo;
								int num4 = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
								for (int k = 0; k < num4; k = num3 + 1)
								{
									\u0001 u = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(k) as \u0001;
									if (u != null)
									{
										yield return u;
									}
									num3 = k;
								}
								kbwfhSEpYUYUWYJwQsSuhowhVJae = null;
								num3 = j;
							}
							iqfmSQKbOBNeSBsHzBDKnbOzxlFB = null;
							num3 = i;
						}
					}
					yield break;
				}

				// Token: 0x06001029 RID: 4137 RVA: 0x000664E0 File Offset: 0x000646E0
				public int GetAllMaps<T>(List<T> results) where T : ControllerMap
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
					ControllerType controllerType;
					if (HlJJhrOCNRZFbalBBztYxXocpltn.wrlmJxNhzqfohJfSPdvxSiihxDuf<T>(out controllerType))
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
						int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int i = 0; i < num; i++)
						{
							iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.wacEQJUJVIVQryyOPOoBuIxoJNnW<T>(results, true);
						}
					}
					else
					{
						int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < wgnAONpkIEXkoTKPvuHuqNIPoOEL; j++)
						{
							Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB2 = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(j);
							int num2 = iqfmSQKbOBNeSBsHzBDKnbOzxlFB2.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
							for (int k = 0; k < num2; k++)
							{
								iqfmSQKbOBNeSBsHzBDKnbOzxlFB2.kjhvcpGBufIWOTrGucVztSzKqpxp(k).ZbipOggctlfwHxEWpCkGjWzOEMLo.wacEQJUJVIVQryyOPOoBuIxoJNnW<T>(results, true);
							}
						}
					}
					return results.Count;
				}

				// Token: 0x0600102A RID: 4138 RVA: 0x0001D2F9 File Offset: 0x0001B4F9
				public IEnumerable<ControllerMap> GetAllMaps(ControllerType controllerType)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						yield break;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					int num3;
					for (int i = 0; i < num; i = num3 + 1)
					{
						KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo;
						int num2 = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < num2; j = num3 + 1)
						{
							yield return kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(j);
							num3 = j;
						}
						kbwfhSEpYUYUWYJwQsSuhowhVJae = null;
						num3 = i;
					}
					yield break;
				}

				// Token: 0x0600102B RID: 4139 RVA: 0x000665D0 File Offset: 0x000647D0
				public int GetAllMaps(ControllerType controllerType, List<ControllerMap> results)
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
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < num; i++)
					{
						iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.wacEQJUJVIVQryyOPOoBuIxoJNnW(results, true);
					}
					return results.Count;
				}

				// Token: 0x0600102C RID: 4140 RVA: 0x0006664C File Offset: 0x0006484C
				public IEnumerable<ControllerMap> GetAllMapsInCategory(string categoryName)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerMap>.EmptyReadOnlyIListT;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return new List<ControllerMap>();
					}
					return this.GetAllMapsInCategory(mapCategoryId);
				}

				// Token: 0x0600102D RID: 4141 RVA: 0x0001D310 File Offset: 0x0001B510
				public IEnumerable<ControllerMap> GetAllMapsInCategory(int categoryId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						yield break;
					}
					int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					int num3;
					for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i = num3 + 1)
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i);
						int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < num; j = num3 + 1)
						{
							KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo;
							int num2 = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
							for (int k = 0; k < num2; k = num3 + 1)
							{
								ControllerMap controllerMap = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(k);
								if (controllerMap.categoryId == categoryId)
								{
									yield return controllerMap;
								}
								num3 = k;
							}
							kbwfhSEpYUYUWYJwQsSuhowhVJae = null;
							num3 = j;
						}
						iqfmSQKbOBNeSBsHzBDKnbOzxlFB = null;
						num3 = i;
					}
					yield break;
				}

				// Token: 0x0600102E RID: 4142 RVA: 0x00066698 File Offset: 0x00064898
				public IEnumerable<T> GetAllMapsInCategory<T>(string categoryName) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<T>.EmptyReadOnlyIListT;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return EmptyObjects<T>.EmptyReadOnlyIListT;
					}
					return this.GetAllMapsInCategory<T>(mapCategoryId);
				}

				// Token: 0x0600102F RID: 4143 RVA: 0x0001D327 File Offset: 0x0001B527
				public IEnumerable<T> GetAllMapsInCategory<T>(int categoryId) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						yield break;
					}
					ControllerType controllerType;
					if (HlJJhrOCNRZFbalBBztYxXocpltn.wrlmJxNhzqfohJfSPdvxSiihxDuf<\u0001>(out controllerType))
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.RxZPMoYxTLEtxFBMFKssuZVAuyym<\u0001>();
						int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						int num3;
						for (int i = 0; i < num; i = num3 + 1)
						{
							KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo;
							int num2 = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
							for (int j = 0; j < num2; j = num3 + 1)
							{
								ControllerMap controllerMap = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(j);
								if (controllerMap.categoryId == categoryId)
								{
									yield return (\u0001)((object)controllerMap);
								}
								num3 = j;
							}
							kbwfhSEpYUYUWYJwQsSuhowhVJae = null;
							num3 = i;
						}
						iqfmSQKbOBNeSBsHzBDKnbOzxlFB = null;
					}
					else
					{
						int num = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						int num3;
						for (int i = 0; i < num; i = num3 + 1)
						{
							Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i);
							int num2 = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
							for (int j = 0; j < num2; j = num3 + 1)
							{
								KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo;
								int num4 = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
								for (int k = 0; k < num4; k = num3 + 1)
								{
									\u0001 u = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(k) as \u0001;
									if (u != null && u.categoryId == categoryId)
									{
										yield return u;
									}
									num3 = k;
								}
								kbwfhSEpYUYUWYJwQsSuhowhVJae = null;
								num3 = j;
							}
							iqfmSQKbOBNeSBsHzBDKnbOzxlFB = null;
							num3 = i;
						}
					}
					yield break;
				}

				// Token: 0x06001030 RID: 4144 RVA: 0x000666E4 File Offset: 0x000648E4
				public IEnumerable<ControllerMap> GetAllMapsInCategory(string categoryName, ControllerType controllerType)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerMap>.EmptyReadOnlyIListT;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return new List<ControllerMap>();
					}
					return this.GetAllMapsInCategory(mapCategoryId, controllerType);
				}

				// Token: 0x06001031 RID: 4145 RVA: 0x0001D33E File Offset: 0x0001B53E
				public IEnumerable<ControllerMap> GetAllMapsInCategory(int categoryId, ControllerType controllerType)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						yield break;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					int num3;
					for (int i = 0; i < num; i = num3 + 1)
					{
						KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo;
						int num2 = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < num2; j = num3 + 1)
						{
							ControllerMap controllerMap = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(j);
							if (controllerMap.categoryId == categoryId)
							{
								yield return controllerMap;
							}
							num3 = j;
						}
						kbwfhSEpYUYUWYJwQsSuhowhVJae = null;
						num3 = i;
					}
					yield break;
				}

				// Token: 0x06001032 RID: 4146 RVA: 0x00066730 File Offset: 0x00064930
				public int GetAllMapsInCategory(string categoryName, List<ControllerMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return 0;
					}
					return this.GetAllMapsInCategory(mapCategoryId, results);
				}

				// Token: 0x06001033 RID: 4147 RVA: 0x00066774 File Offset: 0x00064974
				public int GetAllMapsInCategory(int categoryId, List<ControllerMap> results)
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
					if (ReInput.mapping.GetMapCategory(categoryId) == null)
					{
						return 0;
					}
					int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i);
						int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < num; j++)
						{
							iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo.ocWZkDfUUCODcufeJQHVeKjxuMJn(categoryId, results, true);
						}
					}
					return results.Count;
				}

				// Token: 0x06001034 RID: 4148 RVA: 0x00066824 File Offset: 0x00064A24
				public int GetAllMapsInCategory<T>(string categoryName, List<T> results) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return 0;
					}
					return this.GetAllMapsInCategory<T>(mapCategoryId, results);
				}

				// Token: 0x06001035 RID: 4149 RVA: 0x00066868 File Offset: 0x00064A68
				public int GetAllMapsInCategory<T>(int categoryId, List<T> results) where T : ControllerMap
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
					if (ReInput.mapping.GetMapCategory(categoryId) == null)
					{
						return 0;
					}
					ControllerType controllerType;
					if (HlJJhrOCNRZFbalBBztYxXocpltn.wrlmJxNhzqfohJfSPdvxSiihxDuf<T>(out controllerType))
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
						int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int i = 0; i < num; i++)
						{
							iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.ocWZkDfUUCODcufeJQHVeKjxuMJn<T>(categoryId, results, true);
						}
					}
					else
					{
						int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < wgnAONpkIEXkoTKPvuHuqNIPoOEL; j++)
						{
							Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB2 = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(j);
							int num2 = iqfmSQKbOBNeSBsHzBDKnbOzxlFB2.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
							for (int k = 0; k < num2; k++)
							{
								iqfmSQKbOBNeSBsHzBDKnbOzxlFB2.kjhvcpGBufIWOTrGucVztSzKqpxp(k).ZbipOggctlfwHxEWpCkGjWzOEMLo.ocWZkDfUUCODcufeJQHVeKjxuMJn<T>(categoryId, results, true);
							}
						}
					}
					return results.Count;
				}

				// Token: 0x06001036 RID: 4150 RVA: 0x00066968 File Offset: 0x00064B68
				public int GetAllMapsInCategory(string categoryName, ControllerType controllerType, List<ControllerMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return 0;
					}
					return this.GetAllMapsInCategory(mapCategoryId, controllerType, results);
				}

				// Token: 0x06001037 RID: 4151 RVA: 0x000669AC File Offset: 0x00064BAC
				public int GetAllMapsInCategory(int categoryId, ControllerType controllerType, List<ControllerMap> results)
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
					if (ReInput.mapping.GetMapCategory(categoryId) == null)
					{
						return 0;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < num; i++)
					{
						iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.ocWZkDfUUCODcufeJQHVeKjxuMJn(categoryId, results, true);
					}
					return results.Count;
				}

				// Token: 0x06001038 RID: 4152 RVA: 0x0001D35C File Offset: 0x0001B55C
				public IList<T> GetMaps<T>(int controllerId) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<T>.EmptyReadOnlyIListT;
					}
					return this.AzUzloJYibIdMASsrHNwUTItIvRw<T>(controllerId);
				}

				// Token: 0x06001039 RID: 4153 RVA: 0x0001D384 File Offset: 0x0001B584
				public IList<ControllerMap> GetMaps(ControllerType controllerType, int controllerId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerMap>.EmptyReadOnlyIListT;
					}
					return this.AzUzloJYibIdMASsrHNwUTItIvRw(controllerType, controllerId);
				}

				// Token: 0x0600103A RID: 4154 RVA: 0x0001D3AD File Offset: 0x0001B5AD
				public IList<ControllerMap> GetMaps(Controller controller)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerMap>.EmptyReadOnlyIListT;
					}
					if (controller == null)
					{
						return EmptyObjects<ControllerMap>.EmptyReadOnlyIListT;
					}
					return this.GetMaps(controller.type, controller.id);
				}

				// Token: 0x0600103B RID: 4155 RVA: 0x00066A38 File Offset: 0x00064C38
				public IEnumerable<ControllerMap> GetMapsInCategory(ControllerType controllerType, int controllerId, int categoryId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerMap>.EmptyReadOnlyIListT;
					}
					if (controllerId < 0 || categoryId < 0)
					{
						return EmptyObjects<ControllerMap>.EmptyReadOnlyIListT;
					}
					if (ReInput.mapping.GetMapCategory(categoryId) == null)
					{
						return EmptyObjects<ControllerMap>.EmptyReadOnlyIListT;
					}
					return this.udneJCznUVbCoLnqoYJCSfLMzOrE(controllerType, controllerId, categoryId);
				}

				// Token: 0x0600103C RID: 4156 RVA: 0x00066A90 File Offset: 0x00064C90
				public IEnumerable<ControllerMap> GetMapsInCategory(ControllerType controllerType, int controllerId, string categoryName)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerMap>.EmptyReadOnlyIListT;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return EmptyObjects<ControllerMap>.EmptyReadOnlyIListT;
					}
					return this.GetMapsInCategory(controllerType, controllerId, mapCategoryId);
				}

				// Token: 0x0600103D RID: 4157 RVA: 0x0001D3E9 File Offset: 0x0001B5E9
				public IEnumerable<ControllerMap> GetMapsInCategory(Controller controller, int categoryId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerMap>.EmptyReadOnlyIListT;
					}
					if (controller == null)
					{
						return EmptyObjects<ControllerMap>.EmptyReadOnlyIListT;
					}
					return this.GetMapsInCategory(controller.type, controller.id, categoryId);
				}

				// Token: 0x0600103E RID: 4158 RVA: 0x00066ADC File Offset: 0x00064CDC
				public IEnumerable<ControllerMap> GetMapsInCategory(Controller controller, string categoryName)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerMap>.EmptyReadOnlyIListT;
					}
					if (controller == null)
					{
						return EmptyObjects<ControllerMap>.EmptyReadOnlyIListT;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return EmptyObjects<ControllerMap>.EmptyReadOnlyIListT;
					}
					return this.GetMapsInCategory(controller.type, controller.id, mapCategoryId);
				}

				// Token: 0x0600103F RID: 4159 RVA: 0x00066B3C File Offset: 0x00064D3C
				public int GetMapsInCategory(ControllerType controllerType, int controllerId, int categoryId, List<ControllerMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					ListTools.TryClear<ControllerMap>(results);
					if (results == null)
					{
						throw new ArgumentNullException("results");
					}
					if (controllerId < 0 || categoryId < 0)
					{
						return 0;
					}
					if (ReInput.mapping.GetMapCategory(categoryId) == null)
					{
						return 0;
					}
					Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB dzfjMYxWohrqInvcBMFFRVMUWgFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType).GLZwhBvxtSPdPZNMQYPcpByWaHpC(controllerId);
					if (dzfjMYxWohrqInvcBMFFRVMUWgFB == null)
					{
						return 0;
					}
					return dzfjMYxWohrqInvcBMFFRVMUWgFB.ZbipOggctlfwHxEWpCkGjWzOEMLo.ocWZkDfUUCODcufeJQHVeKjxuMJn(categoryId, results, false);
				}

				// Token: 0x06001040 RID: 4160 RVA: 0x00066BC0 File Offset: 0x00064DC0
				public int GetMapsInCategory(ControllerType controllerType, int controllerId, string categoryName, List<ControllerMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					ListTools.TryClear<ControllerMap>(results);
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return 0;
					}
					return this.GetMapsInCategory(controllerType, controllerId, mapCategoryId, results);
				}

				// Token: 0x06001041 RID: 4161 RVA: 0x0001D426 File Offset: 0x0001B626
				public int GetMapsInCategory(Controller controller, int categoryId, List<ControllerMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					ListTools.TryClear<ControllerMap>(results);
					if (controller == null)
					{
						return 0;
					}
					return this.GetMapsInCategory(controller.type, controller.id, categoryId, results);
				}

				// Token: 0x06001042 RID: 4162 RVA: 0x00066C0C File Offset: 0x00064E0C
				public int GetMapsInCategory(Controller controller, string categoryName, List<ControllerMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					ListTools.TryClear<ControllerMap>(results);
					if (controller == null)
					{
						return 0;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return 0;
					}
					return this.GetMapsInCategory(controller.type, controller.id, mapCategoryId, results);
				}

				// Token: 0x06001043 RID: 4163 RVA: 0x0001D462 File Offset: 0x0001B662
				public IEnumerable<T> GetMapsInCategory<T>(int controllerId, int categoryId) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<T>.EmptyReadOnlyIListT;
					}
					return this.udneJCznUVbCoLnqoYJCSfLMzOrE<T>(controllerId, categoryId);
				}

				// Token: 0x06001044 RID: 4164 RVA: 0x00066C68 File Offset: 0x00064E68
				public IEnumerable<T> GetMapsInCategory<T>(int controllerId, string categoryName) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<T>.EmptyReadOnlyIListT;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return EmptyObjects<T>.EmptyReadOnlyIListT;
					}
					return this.GetMapsInCategory<T>(controllerId, mapCategoryId);
				}

				// Token: 0x06001045 RID: 4165 RVA: 0x00066CB4 File Offset: 0x00064EB4
				public int GetMapsInCategory<T>(int controllerId, int categoryId, List<T> results) where T : ControllerMap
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
					if (ReInput.mapping.GetMapCategory(categoryId) == null)
					{
						return 0;
					}
					Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB dzfjMYxWohrqInvcBMFFRVMUWgFB = this.RxZPMoYxTLEtxFBMFKssuZVAuyym<T>().GLZwhBvxtSPdPZNMQYPcpByWaHpC(controllerId);
					if (dzfjMYxWohrqInvcBMFFRVMUWgFB == null)
					{
						return 0;
					}
					dzfjMYxWohrqInvcBMFFRVMUWgFB.ZbipOggctlfwHxEWpCkGjWzOEMLo.ocWZkDfUUCODcufeJQHVeKjxuMJn<T>(categoryId, results, true);
					return results.Count;
				}

				// Token: 0x06001046 RID: 4166 RVA: 0x00066D28 File Offset: 0x00064F28
				public int GetMapsInCategory<T>(int controllerId, string categoryName, List<T> results) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					ListTools.TryClear<T>(results);
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return 0;
					}
					return this.GetMapsInCategory<T>(controllerId, mapCategoryId, results);
				}

				// Token: 0x06001047 RID: 4167 RVA: 0x00066D74 File Offset: 0x00064F74
				public T GetMap<T>(int controllerId, int mapId) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return default(T);
					}
					if (mapId < 0)
					{
						return default(T);
					}
					return (T)((object)this.ZcDjgIXjPFfMvAUqKvOzOlIdArTyA(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), controllerId, mapId));
				}

				// Token: 0x06001048 RID: 4168 RVA: 0x00066DC4 File Offset: 0x00064FC4
				public T GetMap<T>(int controllerId, int categoryId, int layoutId) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return default(T);
					}
					if (categoryId < 0 || layoutId < 0)
					{
						return default(T);
					}
					return (T)((object)this.ZcDjgIXjPFfMvAUqKvOzOlIdArTyA(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), controllerId, categoryId, layoutId));
				}

				// Token: 0x06001049 RID: 4169 RVA: 0x00066E1C File Offset: 0x0006501C
				public T GetMap<T>(int controllerId, string categoryName, string layoutName) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return default(T);
					}
					return (T)((object)this.ZcDjgIXjPFfMvAUqKvOzOlIdArTyA(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), controllerId, categoryName, layoutName));
				}

				// Token: 0x0600104A RID: 4170 RVA: 0x00066E60 File Offset: 0x00065060
				public ControllerMap GetMap(int mapId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					if (mapId < 0)
					{
						return null;
					}
					int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i);
						int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < num; j++)
						{
							ControllerMap controllerMap = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo.uyJfPmMHQwASEPkZnHRbAwZoAajB(mapId);
							if (controllerMap != null)
							{
								return controllerMap;
							}
						}
					}
					return null;
				}

				// Token: 0x0600104B RID: 4171 RVA: 0x0001D48B File Offset: 0x0001B68B
				public ControllerMap GetMap(ControllerType controllerType, int controllerId, int mapId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					if (mapId < 0)
					{
						return null;
					}
					return this.ZcDjgIXjPFfMvAUqKvOzOlIdArTyA(controllerType, controllerId, mapId);
				}

				// Token: 0x0600104C RID: 4172 RVA: 0x0001D4B7 File Offset: 0x0001B6B7
				public ControllerMap GetMap(ControllerType controllerType, int controllerId, int categoryId, int layoutId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					if (categoryId < 0 || layoutId < 0)
					{
						return null;
					}
					return this.ZcDjgIXjPFfMvAUqKvOzOlIdArTyA(controllerType, controllerId, categoryId, layoutId);
				}

				// Token: 0x0600104D RID: 4173 RVA: 0x0001D4EA File Offset: 0x0001B6EA
				public ControllerMap GetMap(ControllerType controllerType, int controllerId, string categoryName, string layoutName)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return this.ZcDjgIXjPFfMvAUqKvOzOlIdArTyA(controllerType, controllerId, categoryName, layoutName);
				}

				// Token: 0x0600104E RID: 4174 RVA: 0x0001D512 File Offset: 0x0001B712
				public ControllerMap GetMap(Controller controller, int mapId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					if (controller == null)
					{
						return null;
					}
					return this.GetMap(controller.type, controller.id, mapId);
				}

				// Token: 0x0600104F RID: 4175 RVA: 0x0001D547 File Offset: 0x0001B747
				public ControllerMap GetMap(Controller controller, int categoryId, int layoutId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					if (controller == null)
					{
						return null;
					}
					return this.GetMap(controller.type, controller.id, categoryId, layoutId);
				}

				// Token: 0x06001050 RID: 4176 RVA: 0x0001D57D File Offset: 0x0001B77D
				public ControllerMap GetMap(Controller controller, string categoryName, string layoutName)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					if (controller == null)
					{
						return null;
					}
					return this.GetMap(controller.type, controller.id, categoryName, layoutName);
				}

				// Token: 0x06001051 RID: 4177 RVA: 0x00066EF4 File Offset: 0x000650F4
				public T GetFirstMapInCategory<T>(int controllerId, string categoryName) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return default(T);
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return default(T);
					}
					return this.GetFirstMapInCategory<T>(controllerId, mapCategoryId);
				}

				// Token: 0x06001052 RID: 4178 RVA: 0x00066F48 File Offset: 0x00065148
				public T GetFirstMapInCategory<T>(int controllerId, int categoryId) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return default(T);
					}
					if (categoryId < 0)
					{
						return default(T);
					}
					return (T)((object)this.KumVyfnPEEcylKkzbXeLLtacPhOJ(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), controllerId, categoryId));
				}

				// Token: 0x06001053 RID: 4179 RVA: 0x00066F98 File Offset: 0x00065198
				public ControllerMap GetFirstMapInCategory(ControllerType controllerType, int controllerId, string categoryName)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return null;
					}
					return this.GetFirstMapInCategory(controllerType, controllerId, mapCategoryId);
				}

				// Token: 0x06001054 RID: 4180 RVA: 0x0001D5B3 File Offset: 0x0001B7B3
				public ControllerMap GetFirstMapInCategory(ControllerType controllerType, int controllerId, int categoryId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					if (categoryId < 0)
					{
						return null;
					}
					return this.KumVyfnPEEcylKkzbXeLLtacPhOJ(controllerType, controllerId, categoryId);
				}

				// Token: 0x06001055 RID: 4181 RVA: 0x0001D5DF File Offset: 0x0001B7DF
				public ControllerMap GetFirstMapInCategory(Controller controller, string categoryName)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					if (controller == null)
					{
						return null;
					}
					return this.GetFirstMapInCategory(controller.type, controller.id, categoryName);
				}

				// Token: 0x06001056 RID: 4182 RVA: 0x0001D614 File Offset: 0x0001B814
				public ControllerMap GetFirstMapInCategory(Controller controller, int categoryId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					if (controller == null)
					{
						return null;
					}
					return this.GetFirstMapInCategory(controller.type, controller.id, categoryId);
				}

				// Token: 0x06001057 RID: 4183 RVA: 0x0001D649 File Offset: 0x0001B849
				public void AddMap<T>(int controllerId, ControllerMap map) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.TWaISlverJWRsGUilTliDlIBKSej(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), controllerId, map, BoolOption.Default);
				}

				// Token: 0x06001058 RID: 4184 RVA: 0x0001D673 File Offset: 0x0001B873
				public void AddMap(Controller controller, ControllerMap map)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.TWaISlverJWRsGUilTliDlIBKSej(controller, map, BoolOption.Default);
				}

				// Token: 0x06001059 RID: 4185 RVA: 0x0001D698 File Offset: 0x0001B898
				public void AddMap(ControllerType controllerType, int controllerId, ControllerMap map)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.TWaISlverJWRsGUilTliDlIBKSej(controllerType, controllerId, map, BoolOption.Default);
				}

				// Token: 0x0600105A RID: 4186 RVA: 0x0001D6BE File Offset: 0x0001B8BE
				public void AddMap<T>(int controllerId, ControllerMap map, bool startEnabled) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.TWaISlverJWRsGUilTliDlIBKSej(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), controllerId, map, startEnabled ? BoolOption.True : BoolOption.False);
				}

				// Token: 0x0600105B RID: 4187 RVA: 0x0001D6EE File Offset: 0x0001B8EE
				public void AddMap(Controller controller, ControllerMap map, bool startEnabled)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.TWaISlverJWRsGUilTliDlIBKSej(controller, map, startEnabled ? BoolOption.True : BoolOption.False);
				}

				// Token: 0x0600105C RID: 4188 RVA: 0x0001D719 File Offset: 0x0001B919
				public void AddMap(ControllerType controllerType, int controllerId, ControllerMap map, bool startEnabled)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.TWaISlverJWRsGUilTliDlIBKSej(controllerType, controllerId, map, startEnabled ? BoolOption.True : BoolOption.False);
				}

				// Token: 0x0600105D RID: 4189 RVA: 0x0001D746 File Offset: 0x0001B946
				public bool AddMapFromXml<T>(int controllerId, string xmlString) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return this.YPBAbzxesUCcsYgUMWFKdNNsDheY(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), controllerId, xmlString);
				}

				// Token: 0x0600105E RID: 4190 RVA: 0x0001D770 File Offset: 0x0001B970
				public bool AddMapFromXml(ControllerType controllerType, int controllerId, string xmlString)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return this.YPBAbzxesUCcsYgUMWFKdNNsDheY(controllerType, controllerId, xmlString);
				}

				// Token: 0x0600105F RID: 4191 RVA: 0x00066FDC File Offset: 0x000651DC
				public int AddMapsFromXml<T>(int controllerId, List<string> xmlStrings) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (xmlStrings == null)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < xmlStrings.Count; i++)
					{
						if (this.AddMapFromXml<T>(controllerId, xmlStrings[i]))
						{
							num++;
						}
					}
					return num;
				}

				// Token: 0x06001060 RID: 4192 RVA: 0x00067034 File Offset: 0x00065234
				public int AddMapsFromXml(ControllerType controllerType, int controllerId, List<string> xmlStrings)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (xmlStrings == null)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < xmlStrings.Count; i++)
					{
						if (this.AddMapFromXml(controllerType, controllerId, xmlStrings[i]))
						{
							num++;
						}
					}
					return num;
				}

				// Token: 0x06001061 RID: 4193 RVA: 0x0001D796 File Offset: 0x0001B996
				public bool AddMapFromJson<T>(int controllerId, string jsonString) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return this.PDtDyaJXvCMhOhkYgiDuaGRKlaPF(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), controllerId, jsonString);
				}

				// Token: 0x06001062 RID: 4194 RVA: 0x0001D7C0 File Offset: 0x0001B9C0
				public bool AddMapFromJson(ControllerType controllerType, int controllerId, string jsonString)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return this.PDtDyaJXvCMhOhkYgiDuaGRKlaPF(controllerType, controllerId, jsonString);
				}

				// Token: 0x06001063 RID: 4195 RVA: 0x0006708C File Offset: 0x0006528C
				public int AddMapsFromJson<T>(int controllerId, List<string> jsonStrings) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (jsonStrings == null)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < jsonStrings.Count; i++)
					{
						if (this.AddMapFromJson<T>(controllerId, jsonStrings[i]))
						{
							num++;
						}
					}
					return num;
				}

				// Token: 0x06001064 RID: 4196 RVA: 0x000670E4 File Offset: 0x000652E4
				public int AddMapsFromJson(ControllerType controllerType, int controllerId, List<string> jsonStrings)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (jsonStrings == null)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < jsonStrings.Count; i++)
					{
						if (this.AddMapFromJson(controllerType, controllerId, jsonStrings[i]))
						{
							num++;
						}
					}
					return num;
				}

				// Token: 0x06001065 RID: 4197 RVA: 0x0001D7E6 File Offset: 0x0001B9E6
				public void AddEmptyMap<T>(int controllerId, int categoryId, int layoutId) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.mRXtzOopFomItxkuRCgeKSpueOmL(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), controllerId, categoryId, layoutId);
				}

				// Token: 0x06001066 RID: 4198 RVA: 0x0001D810 File Offset: 0x0001BA10
				public void AddEmptyMap<T>(int controllerId, string categoryName, string layoutName) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.mRXtzOopFomItxkuRCgeKSpueOmL(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), controllerId, categoryName, layoutName);
				}

				// Token: 0x06001067 RID: 4199 RVA: 0x0001D83A File Offset: 0x0001BA3A
				public void AddEmptyMap(ControllerType controllerType, int controllerId, int categoryId, int layoutId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.mRXtzOopFomItxkuRCgeKSpueOmL(controllerType, controllerId, categoryId, layoutId);
				}

				// Token: 0x06001068 RID: 4200 RVA: 0x0006713C File Offset: 0x0006533C
				public void AddEmptyMap(ControllerType controllerType, int controllerId, string categoryName, string layoutName)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					int layoutId = ReInput.mapping.GetLayoutId(controllerType, layoutName);
					if (mapCategoryId < 0 || layoutId < 0)
					{
						return;
					}
					this.AddEmptyMap(controllerType, controllerId, mapCategoryId, layoutId);
				}

				// Token: 0x06001069 RID: 4201 RVA: 0x0001D861 File Offset: 0x0001BA61
				public void RemoveMap<T>(int controllerId, int mapId) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					if (mapId < 0)
					{
						return;
					}
					this.SSUVIQqKymOMvmDnsgTKOwFmSraW(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), controllerId, mapId);
				}

				// Token: 0x0600106A RID: 4202 RVA: 0x0001D88F File Offset: 0x0001BA8F
				public void RemoveMap<T>(int controllerId, int categoryId, int layoutId) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					if (categoryId < 0 || layoutId < 0)
					{
						return;
					}
					this.SSUVIQqKymOMvmDnsgTKOwFmSraW(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), controllerId, categoryId, layoutId);
				}

				// Token: 0x0600106B RID: 4203 RVA: 0x0001D8C2 File Offset: 0x0001BAC2
				public void RemoveMap<T>(int controllerId, string categoryName, string layoutName) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.SSUVIQqKymOMvmDnsgTKOwFmSraW(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), controllerId, categoryName, layoutName);
				}

				// Token: 0x0600106C RID: 4204 RVA: 0x0001D8EC File Offset: 0x0001BAEC
				public void RemoveMap(ControllerType controllerType, int controllerId, int mapId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					if (mapId < 0)
					{
						return;
					}
					this.SSUVIQqKymOMvmDnsgTKOwFmSraW(controllerType, controllerId, mapId);
				}

				// Token: 0x0600106D RID: 4205 RVA: 0x0001D916 File Offset: 0x0001BB16
				public void RemoveMap(ControllerType controllerType, int controllerId, int categoryId, int layoutId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					if (categoryId < 0 || layoutId < 0)
					{
						return;
					}
					this.SSUVIQqKymOMvmDnsgTKOwFmSraW(controllerType, controllerId, categoryId, layoutId);
				}

				// Token: 0x0600106E RID: 4206 RVA: 0x0001D947 File Offset: 0x0001BB47
				public void RemoveMap(ControllerType controllerType, int controllerId, string categoryName, string layoutName)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.SSUVIQqKymOMvmDnsgTKOwFmSraW(controllerType, controllerId, categoryName, layoutName);
				}

				// Token: 0x0600106F RID: 4207 RVA: 0x0001D96E File Offset: 0x0001BB6E
				public void ClearMaps<T>(bool userAssignableOnly) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.ClearMaps(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), userAssignableOnly);
				}

				// Token: 0x06001070 RID: 4208 RVA: 0x00067190 File Offset: 0x00065390
				public void ClearMaps(ControllerType controllerType, bool userAssignableOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					for (int i = 0; i < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.XAirnyQMgVEOfKycQSuOAyFtPbzG(userAssignableOnly);
					}
				}

				// Token: 0x06001071 RID: 4209 RVA: 0x0001D996 File Offset: 0x0001BB96
				public void ClearMapsInCategory<T>(int categoryId, bool userAssignableOnly) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.ClearMapsInCategory(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), categoryId, userAssignableOnly);
				}

				// Token: 0x06001072 RID: 4210 RVA: 0x000671EC File Offset: 0x000653EC
				public void ClearMapsInCategory<T>(string categoryName, bool userAssignableOnly) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return;
					}
					this.ClearMapsInCategory<T>(mapCategoryId, userAssignableOnly);
				}

				// Token: 0x06001073 RID: 4211 RVA: 0x0001D9BF File Offset: 0x0001BBBF
				public void ClearMapsInCategory<T>(int categoryId, int layoutId, bool userAssignableOnly) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.ClearMapsInCategory(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), categoryId, layoutId, userAssignableOnly);
				}

				// Token: 0x06001074 RID: 4212 RVA: 0x0006722C File Offset: 0x0006542C
				public void ClearMapsInCategory<T>(string categoryName, string layoutName, bool userAssignableOnly) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return;
					}
					int layoutId = ReInput.mapping.GetLayoutId(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), layoutName);
					if (layoutId < 0)
					{
						return;
					}
					this.ClearMapsInCategory<T>(mapCategoryId, layoutId, userAssignableOnly);
				}

				// Token: 0x06001075 RID: 4213 RVA: 0x00067284 File Offset: 0x00065484
				public void ClearMapsInCategory(int categoryId, bool userAssignableOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.XTHWpbJIAmOoRnsBgUCJiAgOjelC(i));
						for (int j = 0; j < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; j++)
						{
							iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo.XAirnyQMgVEOfKycQSuOAyFtPbzG(categoryId, userAssignableOnly);
						}
					}
				}

				// Token: 0x06001076 RID: 4214 RVA: 0x00067310 File Offset: 0x00065510
				public void ClearMapsInCategory(string categoryName, bool userAssignableOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return;
					}
					this.ClearMapsInCategory(mapCategoryId, userAssignableOnly);
				}

				// Token: 0x06001077 RID: 4215 RVA: 0x00067350 File Offset: 0x00065550
				public void ClearMapsInCategory(ControllerType controllerType, int categoryId, bool userAssignableOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					for (int i = 0; i < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.XAirnyQMgVEOfKycQSuOAyFtPbzG(categoryId, userAssignableOnly);
					}
				}

				// Token: 0x06001078 RID: 4216 RVA: 0x000673B0 File Offset: 0x000655B0
				public void ClearMapsInCategory(ControllerType controllerType, string categoryName, bool userAssignableOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return;
					}
					this.ClearMapsInCategory(controllerType, mapCategoryId, userAssignableOnly);
				}

				// Token: 0x06001079 RID: 4217 RVA: 0x000673F4 File Offset: 0x000655F4
				public void ClearMapsInCategory(ControllerType controllerType, int categoryId, int layoutId, bool userAssignableOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					InputCategory mapCategory = ReInput.mapping.GetMapCategory(categoryId);
					if (mapCategory == null)
					{
						return;
					}
					if (userAssignableOnly && !mapCategory.userAssignable)
					{
						return;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					for (int i = 0; i < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.lnPqGQTqcqaULhQZyHHBRVbypAoW(categoryId, layoutId);
					}
				}

				// Token: 0x0600107A RID: 4218 RVA: 0x00067470 File Offset: 0x00065670
				public void ClearMapsInCategory(ControllerType controllerType, string categoryName, string layoutName, bool userAssignableOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return;
					}
					int layoutId = ReInput.mapping.GetLayoutId(controllerType, layoutName);
					if (layoutId < 0)
					{
						return;
					}
					this.ClearMapsInCategory(controllerType, mapCategoryId, layoutId, userAssignableOnly);
				}

				// Token: 0x0600107B RID: 4219 RVA: 0x0001D9E9 File Offset: 0x0001BBE9
				public void ClearMapsInLayout<T>(int layoutId, bool userAssignableOnly) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.ClearMapsInLayout(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), layoutId, userAssignableOnly);
				}

				// Token: 0x0600107C RID: 4220 RVA: 0x000674C8 File Offset: 0x000656C8
				public void ClearMapsInLayout<T>(string layoutName, bool userAssignableOnly) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					int layoutId = ReInput.mapping.GetLayoutId(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), layoutName);
					if (layoutId < 0)
					{
						return;
					}
					this.ClearMapsInLayout<T>(layoutId, userAssignableOnly);
				}

				// Token: 0x0600107D RID: 4221 RVA: 0x00067510 File Offset: 0x00065710
				public void ClearMapsInLayout(ControllerType controllerType, int layoutId, bool userAssignableOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					for (int i = 0; i < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.AOIFfnqSlaQkYTHNfbDwDGMashdV(layoutId, userAssignableOnly);
					}
				}

				// Token: 0x0600107E RID: 4222 RVA: 0x00067570 File Offset: 0x00065770
				public void ClearMapsInLayout(ControllerType controllerType, string layoutName, bool userAssignableOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					int layoutId = ReInput.mapping.GetLayoutId(controllerType, layoutName);
					if (layoutId < 0)
					{
						return;
					}
					this.ClearMapsInLayout(controllerType, layoutId, userAssignableOnly);
				}

				// Token: 0x0600107F RID: 4223 RVA: 0x0001DA12 File Offset: 0x0001BC12
				public void ClearMapsForController<T>(int controllerId, bool userAssignableOnly) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.ClearMapsForController(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), controllerId, userAssignableOnly);
				}

				// Token: 0x06001080 RID: 4224 RVA: 0x0001DA3B File Offset: 0x0001BC3B
				public void ClearMapsForController<T>(int controllerId, int categoryId, bool userAssignableOnly) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.ClearMapsForController(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), controllerId, categoryId, userAssignableOnly);
				}

				// Token: 0x06001081 RID: 4225 RVA: 0x000675B4 File Offset: 0x000657B4
				public void ClearMapsForController<T>(int controllerId, string categoryName, bool userAssignableOnly) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return;
					}
					this.ClearMapsForController<T>(controllerId, mapCategoryId, userAssignableOnly);
				}

				// Token: 0x06001082 RID: 4226 RVA: 0x000675F8 File Offset: 0x000657F8
				public void ClearMapsForController(ControllerType controllerType, int controllerId, bool userAssignableOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(controllerId);
					if (num < 0)
					{
						return;
					}
					iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.XAirnyQMgVEOfKycQSuOAyFtPbzG(userAssignableOnly);
				}

				// Token: 0x06001083 RID: 4227 RVA: 0x00067650 File Offset: 0x00065850
				public void ClearMapsForController(ControllerType controllerType, int controllerId, int categoryId, bool userAssignableOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(controllerId);
					if (num < 0)
					{
						return;
					}
					iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.XAirnyQMgVEOfKycQSuOAyFtPbzG(categoryId, userAssignableOnly);
				}

				// Token: 0x06001084 RID: 4228 RVA: 0x000676AC File Offset: 0x000658AC
				public void ClearMapsForController(ControllerType controllerType, int controllerId, string categoryName, bool userAssignableOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return;
					}
					this.ClearMapsForController(controllerType, controllerId, mapCategoryId, userAssignableOnly);
				}

				// Token: 0x06001085 RID: 4229 RVA: 0x0001DA65 File Offset: 0x0001BC65
				public void ClearMapsForControllerInLayout<T>(int controllerId, int layoutId, bool userAssignableOnly) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					this.ClearMapsForControllerInLayout(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), controllerId, layoutId, userAssignableOnly);
				}

				// Token: 0x06001086 RID: 4230 RVA: 0x000676F0 File Offset: 0x000658F0
				public void ClearMapsForControllerInLayout<T>(int controllerId, string layoutName, bool userAssignableOnly) where T : ControllerMap
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					int layoutId = ReInput.mapping.GetLayoutId(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<T>(), layoutName);
					if (layoutId < 0)
					{
						return;
					}
					this.ClearMapsForControllerInLayout<T>(controllerId, layoutId, userAssignableOnly);
				}

				// Token: 0x06001087 RID: 4231 RVA: 0x00067738 File Offset: 0x00065938
				public void ClearMapsForControllerInLayout(ControllerType controllerType, int controllerId, int layoutId, bool userAssignableOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(controllerId);
					if (num < 0)
					{
						return;
					}
					iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.AOIFfnqSlaQkYTHNfbDwDGMashdV(layoutId, userAssignableOnly);
				}

				// Token: 0x06001088 RID: 4232 RVA: 0x00067794 File Offset: 0x00065994
				public void ClearMapsForControllerInLayout(ControllerType controllerType, int controllerId, string layoutName, bool userAssignableOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					int layoutId = ReInput.mapping.GetLayoutId(controllerType, layoutName);
					if (layoutId < 0)
					{
						return;
					}
					this.ClearMapsForControllerInLayout(controllerType, controllerId, layoutId, userAssignableOnly);
				}

				// Token: 0x06001089 RID: 4233 RVA: 0x000677D8 File Offset: 0x000659D8
				public void ClearAllMaps(bool userAssignableOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						this.ClearMaps(this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.XTHWpbJIAmOoRnsBgUCJiAgOjelC(i), userAssignableOnly);
					}
				}

				// Token: 0x0600108A RID: 4234 RVA: 0x0001DA8F File Offset: 0x0001BC8F
				public ActionElementMap GetFirstButtonMapWithAction(ControllerType controllerType, int controllerId, int actionId, bool skipDisabledMaps)
				{
					return this.GetFirstButtonMapWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionId, skipDisabledMaps);
				}

				// Token: 0x0600108B RID: 4235 RVA: 0x0001DAA6 File Offset: 0x0001BCA6
				public ActionElementMap GetFirstButtonMapWithAction(ControllerType controllerType, int controllerId, string actionName, bool skipDisabledMaps)
				{
					return this.GetFirstButtonMapWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionName, skipDisabledMaps);
				}

				// Token: 0x0600108C RID: 4236 RVA: 0x0001DABD File Offset: 0x0001BCBD
				public ActionElementMap GetFirstButtonMapWithAction(Controller controller, int actionId, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					if (controller == null)
					{
						return null;
					}
					return this.FqbmJmQfEPSUgUortHAokpXfADDB(controller.type, controller.id, actionId, skipDisabledMaps);
				}

				// Token: 0x0600108D RID: 4237 RVA: 0x00067834 File Offset: 0x00065A34
				public ActionElementMap GetFirstButtonMapWithAction(Controller controller, string actionName, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.GetFirstButtonMapWithAction(controller, num, skipDisabledMaps);
				}

				// Token: 0x0600108E RID: 4238 RVA: 0x0001DAF3 File Offset: 0x0001BCF3
				public ActionElementMap GetFirstButtonMapWithAction(ControllerType controllerType, int actionId, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return this.FqbmJmQfEPSUgUortHAokpXfADDB(controllerType, actionId, skipDisabledMaps);
				}

				// Token: 0x0600108F RID: 4239 RVA: 0x00067874 File Offset: 0x00065A74
				public ActionElementMap GetFirstButtonMapWithAction(ControllerType controllerType, string actionName, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.GetFirstButtonMapWithAction(controllerType, num, skipDisabledMaps);
				}

				// Token: 0x06001090 RID: 4240 RVA: 0x000678B4 File Offset: 0x00065AB4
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
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						ActionElementMap actionElementMap = this.FqbmJmQfEPSUgUortHAokpXfADDB(this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.XTHWpbJIAmOoRnsBgUCJiAgOjelC(i), actionId, skipDisabledMaps);
						if (actionElementMap != null)
						{
							return actionElementMap;
						}
					}
					return null;
				}

				// Token: 0x06001091 RID: 4241 RVA: 0x00067920 File Offset: 0x00065B20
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

				// Token: 0x06001092 RID: 4242 RVA: 0x0001DB19 File Offset: 0x0001BD19
				public IEnumerable<ActionElementMap> ButtonMapsWithAction(ControllerType controllerType, int controllerId, int actionId, bool skipDisabledMaps)
				{
					return this.ButtonMapsWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionId, skipDisabledMaps);
				}

				// Token: 0x06001093 RID: 4243 RVA: 0x0001DB30 File Offset: 0x0001BD30
				public IEnumerable<ActionElementMap> ButtonMapsWithAction(ControllerType controllerType, int controllerId, string actionName, bool skipDisabledMaps)
				{
					return this.ButtonMapsWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionName, skipDisabledMaps);
				}

				// Token: 0x06001094 RID: 4244 RVA: 0x0001DB47 File Offset: 0x0001BD47
				public IEnumerable<ActionElementMap> ButtonMapsWithAction(Controller controller, int actionId, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
					}
					if (controller == null)
					{
						return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
					}
					return this.bUtRMYQtLjQIgNsNcTqvmsIqUsnm(controller.type, controller.id, actionId, skipDisabledMaps);
				}

				// Token: 0x06001095 RID: 4245 RVA: 0x00067960 File Offset: 0x00065B60
				public IEnumerable<ActionElementMap> ButtonMapsWithAction(Controller controller, string actionName, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.ButtonMapsWithAction(controller, num, skipDisabledMaps);
				}

				// Token: 0x06001096 RID: 4246 RVA: 0x0001DB85 File Offset: 0x0001BD85
				public IEnumerable<ActionElementMap> ButtonMapsWithAction(ControllerType controllerType, int actionId, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
					}
					return this.bUtRMYQtLjQIgNsNcTqvmsIqUsnm(controllerType, actionId, skipDisabledMaps);
				}

				// Token: 0x06001097 RID: 4247 RVA: 0x000679A4 File Offset: 0x00065BA4
				public IEnumerable<ActionElementMap> ButtonMapsWithAction(ControllerType controllerType, string actionName, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.ButtonMapsWithAction(controllerType, num, skipDisabledMaps);
				}

				// Token: 0x06001098 RID: 4248 RVA: 0x0001DBAF File Offset: 0x0001BDAF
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
					int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					int num3;
					for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i = num3 + 1)
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i);
						int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < num; j = num3 + 1)
						{
							KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo;
							int num2 = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
							for (int k = 0; k < num2; k = num3 + 1)
							{
								ControllerMap controllerMap = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(k);
								if ((!skipDisabledMaps || controllerMap.enabled) && controllerMap.ContainsAction(actionId))
								{
									foreach (ActionElementMap actionElementMap in controllerMap.ButtonMapsWithAction(actionId, skipDisabledMaps))
									{
										yield return actionElementMap;
									}
									IEnumerator<ActionElementMap> enumerator = null;
								}
								num3 = k;
							}
							kbwfhSEpYUYUWYJwQsSuhowhVJae = null;
							num3 = j;
						}
						iqfmSQKbOBNeSBsHzBDKnbOzxlFB = null;
						num3 = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001099 RID: 4249 RVA: 0x000679E8 File Offset: 0x00065BE8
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

				// Token: 0x0600109A RID: 4250 RVA: 0x0001DBCD File Offset: 0x0001BDCD
				public int GetButtonMapsWithAction(ControllerType controllerType, int controllerId, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					return this.GetButtonMapsWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionId, skipDisabledMaps, results);
				}

				// Token: 0x0600109B RID: 4251 RVA: 0x0001DBE6 File Offset: 0x0001BDE6
				public int GetButtonMapsWithAction(ControllerType controllerType, int controllerId, string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					return this.GetButtonMapsWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionName, skipDisabledMaps, results);
				}

				// Token: 0x0600109C RID: 4252 RVA: 0x00067A2C File Offset: 0x00065C2C
				public int GetButtonMapsWithAction(Controller controller, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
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
					if (controller == null)
					{
						results.Clear();
						return 0;
					}
					return this.hFeguDTtOCvxQxlRYuvXHLhiTcfW(controller.type, controller.id, actionId, skipDisabledMaps, results, false);
				}

				// Token: 0x0600109D RID: 4253 RVA: 0x00067A88 File Offset: 0x00065C88
				public int GetButtonMapsWithAction(Controller controller, string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.GetButtonMapsWithAction(controller, num, skipDisabledMaps, results);
				}

				// Token: 0x0600109E RID: 4254 RVA: 0x0001DBFF File Offset: 0x0001BDFF
				public int GetButtonMapsWithAction(ControllerType controllerType, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					return this.hFeguDTtOCvxQxlRYuvXHLhiTcfW(controllerType, actionId, skipDisabledMaps, results, false);
				}

				// Token: 0x0600109F RID: 4255 RVA: 0x00067AC8 File Offset: 0x00065CC8
				public int GetButtonMapsWithAction(ControllerType controllerType, string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.GetButtonMapsWithAction(controllerType, num, skipDisabledMaps, results);
				}

				// Token: 0x060010A0 RID: 4256 RVA: 0x0001DC28 File Offset: 0x0001BE28
				public int GetButtonMapsWithAction(int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					return this.OMCGHTyAEtExLxjvCRgxrpPCbCYb(actionId, skipDisabledMaps, results, false);
				}

				// Token: 0x060010A1 RID: 4257 RVA: 0x00067B08 File Offset: 0x00065D08
				public int GetButtonMapsWithAction(string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.GetButtonMapsWithAction(num, skipDisabledMaps, results);
				}

				// Token: 0x060010A2 RID: 4258 RVA: 0x0001DC34 File Offset: 0x0001BE34
				public ActionElementMap GetFirstAxisMapWithAction(ControllerType controllerType, int controllerId, int actionId, bool skipDisabledMaps)
				{
					return this.GetFirstAxisMapWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionId, skipDisabledMaps);
				}

				// Token: 0x060010A3 RID: 4259 RVA: 0x0001DC4B File Offset: 0x0001BE4B
				public ActionElementMap GetFirstAxisMapWithAction(ControllerType controllerType, int controllerId, string actionName, bool skipDisabledMaps)
				{
					return this.GetFirstAxisMapWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionName, skipDisabledMaps);
				}

				// Token: 0x060010A4 RID: 4260 RVA: 0x0001DC62 File Offset: 0x0001BE62
				public ActionElementMap GetFirstAxisMapWithAction(Controller controller, int actionId, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					if (controller == null)
					{
						return null;
					}
					return this.XmtafAFXNOaBuocnxbDesAgXHBvY(controller.type, controller.id, actionId, skipDisabledMaps);
				}

				// Token: 0x060010A5 RID: 4261 RVA: 0x00067B48 File Offset: 0x00065D48
				public ActionElementMap GetFirstAxisMapWithAction(Controller controller, string actionName, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.GetFirstAxisMapWithAction(controller, num, skipDisabledMaps);
				}

				// Token: 0x060010A6 RID: 4262 RVA: 0x0001DC98 File Offset: 0x0001BE98
				public ActionElementMap GetFirstAxisMapWithAction(ControllerType controllerType, int actionId, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return this.XmtafAFXNOaBuocnxbDesAgXHBvY(controllerType, actionId, skipDisabledMaps);
				}

				// Token: 0x060010A7 RID: 4263 RVA: 0x00067B88 File Offset: 0x00065D88
				public ActionElementMap GetFirstAxisMapWithAction(ControllerType controllerType, string actionName, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.GetFirstAxisMapWithAction(controllerType, num, skipDisabledMaps);
				}

				// Token: 0x060010A8 RID: 4264 RVA: 0x00067BC8 File Offset: 0x00065DC8
				public ActionElementMap GetFirstAxisMapWithAction(int actionId, bool skipDisabledMaps)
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
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						ActionElementMap actionElementMap = this.XmtafAFXNOaBuocnxbDesAgXHBvY(this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.XTHWpbJIAmOoRnsBgUCJiAgOjelC(i), actionId, skipDisabledMaps);
						if (actionElementMap != null)
						{
							return actionElementMap;
						}
					}
					return null;
				}

				// Token: 0x060010A9 RID: 4265 RVA: 0x00067C34 File Offset: 0x00065E34
				public ActionElementMap GetFirstAxisMapWithAction(string actionName, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.GetFirstAxisMapWithAction(num, skipDisabledMaps);
				}

				// Token: 0x060010AA RID: 4266 RVA: 0x0001DCBE File Offset: 0x0001BEBE
				public IEnumerable<ActionElementMap> AxisMapsWithAction(ControllerType controllerType, int controllerId, int actionId, bool skipDisabledMaps)
				{
					return this.AxisMapsWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionId, skipDisabledMaps);
				}

				// Token: 0x060010AB RID: 4267 RVA: 0x0001DCD5 File Offset: 0x0001BED5
				public IEnumerable<ActionElementMap> AxisMapsWithAction(ControllerType controllerType, int controllerId, string actionName, bool skipDisabledMaps)
				{
					return this.AxisMapsWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionName, skipDisabledMaps);
				}

				// Token: 0x060010AC RID: 4268 RVA: 0x0001DCEC File Offset: 0x0001BEEC
				public IEnumerable<ActionElementMap> AxisMapsWithAction(Controller controller, int actionId, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
					}
					if (controller == null)
					{
						return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
					}
					return this.wVCCaohTdkczvIllEkdWKVEMLCUe(controller.type, controller.id, actionId, skipDisabledMaps);
				}

				// Token: 0x060010AD RID: 4269 RVA: 0x00067C74 File Offset: 0x00065E74
				public IEnumerable<ActionElementMap> AxisMapsWithAction(Controller controller, string actionName, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.AxisMapsWithAction(controller, num, skipDisabledMaps);
				}

				// Token: 0x060010AE RID: 4270 RVA: 0x0001DD2A File Offset: 0x0001BF2A
				public IEnumerable<ActionElementMap> AxisMapsWithAction(ControllerType controllerType, int actionId, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
					}
					return this.wVCCaohTdkczvIllEkdWKVEMLCUe(controllerType, actionId, skipDisabledMaps);
				}

				// Token: 0x060010AF RID: 4271 RVA: 0x00067CB8 File Offset: 0x00065EB8
				public IEnumerable<ActionElementMap> AxisMapsWithAction(ControllerType controllerType, string actionName, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.AxisMapsWithAction(controllerType, num, skipDisabledMaps);
				}

				// Token: 0x060010B0 RID: 4272 RVA: 0x0001DD54 File Offset: 0x0001BF54
				public IEnumerable<ActionElementMap> AxisMapsWithAction(int actionId, bool skipDisabledMaps)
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
					int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					int num3;
					for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i = num3 + 1)
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i);
						int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < num; j = num3 + 1)
						{
							KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo;
							int num2 = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
							for (int k = 0; k < num2; k = num3 + 1)
							{
								ControllerMapWithAxes controllerMapWithAxes = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(k) as ControllerMapWithAxes;
								if (controllerMapWithAxes != null && (!skipDisabledMaps || controllerMapWithAxes.enabled) && controllerMapWithAxes.ContainsAction(actionId))
								{
									foreach (ActionElementMap actionElementMap in controllerMapWithAxes.AxisMapsWithAction(actionId, skipDisabledMaps))
									{
										yield return actionElementMap;
									}
									IEnumerator<ActionElementMap> enumerator = null;
								}
								num3 = k;
							}
							kbwfhSEpYUYUWYJwQsSuhowhVJae = null;
							num3 = j;
						}
						iqfmSQKbOBNeSBsHzBDKnbOzxlFB = null;
						num3 = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x060010B1 RID: 4273 RVA: 0x00067CFC File Offset: 0x00065EFC
				public IEnumerable<ActionElementMap> AxisMapsWithAction(string actionName, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.AxisMapsWithAction(num, skipDisabledMaps);
				}

				// Token: 0x060010B2 RID: 4274 RVA: 0x0001DD72 File Offset: 0x0001BF72
				public int GetAxisMapsWithAction(ControllerType controllerType, int controllerId, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					return this.GetAxisMapsWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionId, skipDisabledMaps, results);
				}

				// Token: 0x060010B3 RID: 4275 RVA: 0x0001DD8B File Offset: 0x0001BF8B
				public int GetAxisMapsWithAction(ControllerType controllerType, int controllerId, string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					return this.GetAxisMapsWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionName, skipDisabledMaps, results);
				}

				// Token: 0x060010B4 RID: 4276 RVA: 0x0001DDA4 File Offset: 0x0001BFA4
				public int GetAxisMapsWithAction(Controller controller, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (controller == null)
					{
						return 0;
					}
					return this.AajzLscqAHGahBCjrJpjDYeqArKc(controller.type, controller.id, actionId, skipDisabledMaps, results, false);
				}

				// Token: 0x060010B5 RID: 4277 RVA: 0x00067D40 File Offset: 0x00065F40
				public int GetAxisMapsWithAction(Controller controller, string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.GetAxisMapsWithAction(controller, num, skipDisabledMaps, results);
				}

				// Token: 0x060010B6 RID: 4278 RVA: 0x0001DDDD File Offset: 0x0001BFDD
				public int GetAxisMapsWithAction(ControllerType controllerType, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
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
					return this.AajzLscqAHGahBCjrJpjDYeqArKc(controllerType, actionId, skipDisabledMaps, results, false);
				}

				// Token: 0x060010B7 RID: 4279 RVA: 0x00067D80 File Offset: 0x00065F80
				public int GetAxisMapsWithAction(ControllerType controllerType, string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.GetAxisMapsWithAction(controllerType, num, skipDisabledMaps, results);
				}

				// Token: 0x060010B8 RID: 4280 RVA: 0x0001DE15 File Offset: 0x0001C015
				public int GetAxisMapsWithAction(int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					return this.KPoCgLAFnmMIyIzpgXyDcLFKptiWB(actionId, skipDisabledMaps, results, false);
				}

				// Token: 0x060010B9 RID: 4281 RVA: 0x00067DC0 File Offset: 0x00065FC0
				public int GetAxisMapsWithAction(string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.GetAxisMapsWithAction(num, skipDisabledMaps, results);
				}

				// Token: 0x060010BA RID: 4282 RVA: 0x0001DE21 File Offset: 0x0001C021
				public ActionElementMap GetFirstElementMapWithAction(ControllerType controllerType, int controllerId, int actionId, bool skipDisabledMaps)
				{
					return this.GetFirstElementMapWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionId, skipDisabledMaps);
				}

				// Token: 0x060010BB RID: 4283 RVA: 0x0001DE38 File Offset: 0x0001C038
				public ActionElementMap GetFirstElementMapWithAction(ControllerType controllerType, int controllerId, string actionName, bool skipDisabledMaps)
				{
					return this.GetFirstElementMapWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionName, skipDisabledMaps);
				}

				// Token: 0x060010BC RID: 4284 RVA: 0x0001DE4F File Offset: 0x0001C04F
				public ActionElementMap GetFirstElementMapWithAction(Controller controller, int actionId, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					if (controller == null)
					{
						return null;
					}
					return this.RUDEzdfpQPpKtwAjtMJPjTyptxBBA(controller.type, controller.id, actionId, skipDisabledMaps);
				}

				// Token: 0x060010BD RID: 4285 RVA: 0x00067E00 File Offset: 0x00066000
				public ActionElementMap GetFirstElementMapWithAction(Controller controller, string actionName, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.GetFirstElementMapWithAction(controller, num, skipDisabledMaps);
				}

				// Token: 0x060010BE RID: 4286 RVA: 0x0001DE85 File Offset: 0x0001C085
				public ActionElementMap GetFirstElementMapWithAction(ControllerType controllerType, int actionId, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return this.RUDEzdfpQPpKtwAjtMJPjTyptxBBA(controllerType, actionId, skipDisabledMaps);
				}

				// Token: 0x060010BF RID: 4287 RVA: 0x00067E40 File Offset: 0x00066040
				public ActionElementMap GetFirstElementMapWithAction(ControllerType controllerType, string actionName, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.GetFirstElementMapWithAction(controllerType, num, skipDisabledMaps);
				}

				// Token: 0x060010C0 RID: 4288 RVA: 0x00067E80 File Offset: 0x00066080
				public ActionElementMap GetFirstElementMapWithAction(int actionId, bool skipDisabledMaps)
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
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						ActionElementMap actionElementMap = this.RUDEzdfpQPpKtwAjtMJPjTyptxBBA(this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.XTHWpbJIAmOoRnsBgUCJiAgOjelC(i), actionId, skipDisabledMaps);
						if (actionElementMap != null)
						{
							return actionElementMap;
						}
					}
					return null;
				}

				// Token: 0x060010C1 RID: 4289 RVA: 0x00067EEC File Offset: 0x000660EC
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

				// Token: 0x060010C2 RID: 4290 RVA: 0x0001DEAB File Offset: 0x0001C0AB
				public IEnumerable<ActionElementMap> ElementMapsWithAction(ControllerType controllerType, int controllerId, int actionId, bool skipDisabledMaps)
				{
					return this.ElementMapsWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionId, skipDisabledMaps);
				}

				// Token: 0x060010C3 RID: 4291 RVA: 0x0001DEC2 File Offset: 0x0001C0C2
				public IEnumerable<ActionElementMap> ElementMapsWithAction(ControllerType controllerType, int controllerId, string actionName, bool skipDisabledMaps)
				{
					return this.ElementMapsWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionName, skipDisabledMaps);
				}

				// Token: 0x060010C4 RID: 4292 RVA: 0x0001DED9 File Offset: 0x0001C0D9
				public IEnumerable<ActionElementMap> ElementMapsWithAction(Controller controller, int actionId, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
					}
					if (controller == null)
					{
						return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
					}
					return this.yjBivijPoLhcJSOVwLFlCujKFaJC(controller.type, controller.id, actionId, skipDisabledMaps);
				}

				// Token: 0x060010C5 RID: 4293 RVA: 0x00067F2C File Offset: 0x0006612C
				public IEnumerable<ActionElementMap> ElementMapsWithAction(Controller controller, string actionName, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.ElementMapsWithAction(controller, num, skipDisabledMaps);
				}

				// Token: 0x060010C6 RID: 4294 RVA: 0x0001DF17 File Offset: 0x0001C117
				public IEnumerable<ActionElementMap> ElementMapsWithAction(ControllerType controllerType, int actionId, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
					}
					return this.yjBivijPoLhcJSOVwLFlCujKFaJC(controllerType, actionId, skipDisabledMaps);
				}

				// Token: 0x060010C7 RID: 4295 RVA: 0x00067F70 File Offset: 0x00066170
				public IEnumerable<ActionElementMap> ElementMapsWithAction(ControllerType controllerType, string actionName, bool skipDisabledMaps)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.ElementMapsWithAction(controllerType, num, skipDisabledMaps);
				}

				// Token: 0x060010C8 RID: 4296 RVA: 0x0001DF41 File Offset: 0x0001C141
				public IEnumerable<ActionElementMap> ElementMapsWithAction(int actionId, bool skipDisabledMaps)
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
					int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					int num3;
					for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i = num3 + 1)
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i);
						int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < num; j = num3 + 1)
						{
							KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo;
							int num2 = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
							for (int k = 0; k < num2; k = num3 + 1)
							{
								ControllerMap controllerMap = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(k);
								if ((!skipDisabledMaps || controllerMap.enabled) && controllerMap.ContainsAction(actionId))
								{
									foreach (ActionElementMap actionElementMap in controllerMap.ElementMapsWithAction(actionId, skipDisabledMaps))
									{
										yield return actionElementMap;
									}
									IEnumerator<ActionElementMap> enumerator = null;
								}
								num3 = k;
							}
							kbwfhSEpYUYUWYJwQsSuhowhVJae = null;
							num3 = j;
						}
						iqfmSQKbOBNeSBsHzBDKnbOzxlFB = null;
						num3 = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x060010C9 RID: 4297 RVA: 0x00067FB4 File Offset: 0x000661B4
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

				// Token: 0x060010CA RID: 4298 RVA: 0x0001DF5F File Offset: 0x0001C15F
				public int GetElementMapsWithAction(ControllerType controllerType, int controllerId, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					return this.GetElementMapsWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionId, skipDisabledMaps, results);
				}

				// Token: 0x060010CB RID: 4299 RVA: 0x0001DF78 File Offset: 0x0001C178
				public int GetElementMapsWithAction(ControllerType controllerType, int controllerId, string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					return this.GetElementMapsWithAction(ReInput.controllers.GetController(controllerType, controllerId), actionName, skipDisabledMaps, results);
				}

				// Token: 0x060010CC RID: 4300 RVA: 0x0001DF91 File Offset: 0x0001C191
				public int GetElementMapsWithAction(Controller controller, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (controller == null)
					{
						return 0;
					}
					return this.QKuSrvNmuFViuQxmeHVbhhLPLlAU(controller.type, controller.id, actionId, skipDisabledMaps, results, false);
				}

				// Token: 0x060010CD RID: 4301 RVA: 0x00067FF8 File Offset: 0x000661F8
				public int GetElementMapsWithAction(Controller controller, string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.GetElementMapsWithAction(controller, num, skipDisabledMaps, results);
				}

				// Token: 0x060010CE RID: 4302 RVA: 0x0001DFCA File Offset: 0x0001C1CA
				public int GetElementMapsWithAction(ControllerType controllerType, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					return this.QKuSrvNmuFViuQxmeHVbhhLPLlAU(controllerType, actionId, skipDisabledMaps, results, false);
				}

				// Token: 0x060010CF RID: 4303 RVA: 0x00068038 File Offset: 0x00066238
				public int GetElementMapsWithAction(ControllerType controllerType, string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.GetElementMapsWithAction(controllerType, num, skipDisabledMaps, results);
				}

				// Token: 0x060010D0 RID: 4304 RVA: 0x0001DFF3 File Offset: 0x0001C1F3
				public int GetElementMapsWithAction(int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					return this.nDgYqhAMSneaPKKYlPYvjxsDhLvr(actionId, skipDisabledMaps, results, false);
				}

				// Token: 0x060010D1 RID: 4305 RVA: 0x00068078 File Offset: 0x00066278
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

				// Token: 0x060010D2 RID: 4306 RVA: 0x000680B8 File Offset: 0x000662B8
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

				// Token: 0x060010D3 RID: 4307 RVA: 0x0001DFFF File Offset: 0x0001C1FF
				public IEnumerable<ActionElementMap> ElementMapsWithElementTarget(IControllerElementTarget elementTarget, bool skipDisabledMaps)
				{
					return this.eXDKJrKnSKciCTWqDCEaELUqEaAuA(elementTarget, false, -1, skipDisabledMaps);
				}

				// Token: 0x060010D4 RID: 4308 RVA: 0x000680FC File Offset: 0x000662FC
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

				// Token: 0x060010D5 RID: 4309 RVA: 0x00068140 File Offset: 0x00066340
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

				// Token: 0x060010D6 RID: 4310 RVA: 0x0001E00B File Offset: 0x0001C20B
				public IEnumerable<ActionElementMap> ElementMapsWithElementTarget(IControllerElementTarget elementTarget, int actionId, bool skipDisabledMaps)
				{
					return this.eXDKJrKnSKciCTWqDCEaELUqEaAuA(elementTarget, true, actionId, skipDisabledMaps);
				}

				// Token: 0x060010D7 RID: 4311 RVA: 0x00068184 File Offset: 0x00066384
				public IEnumerable<ActionElementMap> ElementMapsWithElementTarget(IControllerElementTarget elementTarget, string actionName, bool skipDisabledMaps)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
					return this.ElementMapsWithElementTarget(elementTarget, num, skipDisabledMaps);
				}

				// Token: 0x060010D8 RID: 4312 RVA: 0x000681A8 File Offset: 0x000663A8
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

				// Token: 0x060010D9 RID: 4313 RVA: 0x0001E017 File Offset: 0x0001C217
				public ActionElementMap GetFirstElementMapWithElementTarget(IControllerElementTarget elementTarget, bool skipDisabledMaps)
				{
					return this.XiIaNFXLuWCPuWgcTKVWqbuTgWuN(elementTarget, false, -1, skipDisabledMaps);
				}

				// Token: 0x060010DA RID: 4314 RVA: 0x000681E8 File Offset: 0x000663E8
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

				// Token: 0x060010DB RID: 4315 RVA: 0x00068228 File Offset: 0x00066428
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

				// Token: 0x060010DC RID: 4316 RVA: 0x0001E023 File Offset: 0x0001C223
				public ActionElementMap GetFirstElementMapWithElementTarget(IControllerElementTarget elementTarget, int actionId, bool skipDisabledMaps)
				{
					return this.XiIaNFXLuWCPuWgcTKVWqbuTgWuN(elementTarget, true, actionId, skipDisabledMaps);
				}

				// Token: 0x060010DD RID: 4317 RVA: 0x00068268 File Offset: 0x00066468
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

				// Token: 0x060010DE RID: 4318 RVA: 0x000682A8 File Offset: 0x000664A8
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

				// Token: 0x060010DF RID: 4319 RVA: 0x0001E02F File Offset: 0x0001C22F
				public int GetElementMapsWithElementTarget(IControllerElementTarget elementTarget, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					return this.XphqCEMbOFbMrDeYgzmnDAFZglzb(elementTarget, false, -1, skipDisabledMaps, results, false);
				}

				// Token: 0x060010E0 RID: 4320 RVA: 0x000682E8 File Offset: 0x000664E8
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

				// Token: 0x060010E1 RID: 4321 RVA: 0x00068328 File Offset: 0x00066528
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

				// Token: 0x060010E2 RID: 4322 RVA: 0x0001E03D File Offset: 0x0001C23D
				public int GetElementMapsWithElementTarget(IControllerElementTarget elementTarget, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
				{
					return this.XphqCEMbOFbMrDeYgzmnDAFZglzb(elementTarget, true, actionId, skipDisabledMaps, results, false);
				}

				// Token: 0x060010E3 RID: 4323 RVA: 0x00068368 File Offset: 0x00066568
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

				// Token: 0x060010E4 RID: 4324 RVA: 0x0001E04C File Offset: 0x0001C24C
				public T[] GetMapSaveData<T>(int controllerId, bool userAssignableMapsOnly) where T : ControllerMapSaveData
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<T>.array;
					}
					return this.styOhMqJJQKxHaitehdwGBlFfmHT<T>(controllerId, userAssignableMapsOnly);
				}

				// Token: 0x060010E5 RID: 4325 RVA: 0x0001E075 File Offset: 0x0001C275
				public ControllerMapSaveData[] GetMapSaveData(ControllerType controllerType, int controllerId, bool userAssignableMapsOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerMapSaveData>.array;
					}
					return this.styOhMqJJQKxHaitehdwGBlFfmHT(controllerType, controllerId, userAssignableMapsOnly);
				}

				// Token: 0x060010E6 RID: 4326 RVA: 0x0001E09F File Offset: 0x0001C29F
				public T[] GetAllMapSaveData<T>(bool userAssignableMapsOnly) where T : ControllerMapSaveData
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<T>.array;
					}
					return this.etkemQjpDAvpaaGNOirbsOGtbnuWA<T>(userAssignableMapsOnly);
				}

				// Token: 0x060010E7 RID: 4327 RVA: 0x0001E0C7 File Offset: 0x0001C2C7
				public ControllerMapSaveData[] GetAllMapSaveData(ControllerType controllerType, bool userAssignableMapsOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerMapSaveData>.array;
					}
					return this.etkemQjpDAvpaaGNOirbsOGtbnuWA(controllerType, userAssignableMapsOnly);
				}

				// Token: 0x060010E8 RID: 4328 RVA: 0x000683A8 File Offset: 0x000665A8
				public ControllerMapSaveData[] GetAllMapSaveData(bool userAssignableMapsOnly)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerMapSaveData>.array;
					}
					ControllerMapSaveData[] array = null;
					for (int i = 0; i < this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						ArrayTools.Combine<ControllerMapSaveData>(ref array, this.etkemQjpDAvpaaGNOirbsOGtbnuWA(this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.XTHWpbJIAmOoRnsBgUCJiAgOjelC(i), userAssignableMapsOnly));
					}
					return array;
				}

				// Token: 0x060010E9 RID: 4329 RVA: 0x00068414 File Offset: 0x00066614
				public int SetAllMapsEnabled(bool state)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					int num = 0;
					int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i);
						int num2 = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < num2; j++)
						{
							num += iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo.DTkgRUZPKTnhxgTgPJtlbluEVQxQ(state);
						}
					}
					return num;
				}

				// Token: 0x060010EA RID: 4330 RVA: 0x000684A0 File Offset: 0x000666A0
				public int SetAllMapsEnabled(bool state, ControllerType controllerType)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					int num = 0;
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					int num2 = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < num2; i++)
					{
						num += iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.DTkgRUZPKTnhxgTgPJtlbluEVQxQ(state);
					}
					return num;
				}

				// Token: 0x060010EB RID: 4331 RVA: 0x0001E0F0 File Offset: 0x0001C2F0
				public int SetAllMapsEnabled(bool state, Controller controller)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (controller == null)
					{
						return 0;
					}
					return this.SetAllMapsEnabled(state, controller.type, controller.id);
				}

				// Token: 0x060010EC RID: 4332 RVA: 0x00068508 File Offset: 0x00066708
				public int SetAllMapsEnabled(bool state, ControllerType controllerType, int controllerId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB dzfjMYxWohrqInvcBMFFRVMUWgFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType).GLZwhBvxtSPdPZNMQYPcpByWaHpC(controllerId);
					if (dzfjMYxWohrqInvcBMFFRVMUWgFB == null)
					{
						return 0;
					}
					return dzfjMYxWohrqInvcBMFFRVMUWgFB.ZbipOggctlfwHxEWpCkGjWzOEMLo.DTkgRUZPKTnhxgTgPJtlbluEVQxQ(state);
				}

				// Token: 0x060010ED RID: 4333 RVA: 0x0006855C File Offset: 0x0006675C
				public int SetMapsEnabled(bool state, int categoryId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (categoryId < 0)
					{
						return 0;
					}
					int num = 0;
					int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i);
						int num2 = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < num2; j++)
						{
							num += iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo.OnkQwJkUwhMToIjDRQvckiPNXLrS(state, categoryId);
						}
					}
					return num;
				}

				// Token: 0x060010EE RID: 4334 RVA: 0x000685EC File Offset: 0x000667EC
				public int SetMapsEnabled(bool state, string categoryName)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return 0;
					}
					return this.SetMapsEnabled(state, mapCategoryId);
				}

				// Token: 0x060010EF RID: 4335 RVA: 0x00068630 File Offset: 0x00066830
				public int SetMapsEnabled(bool state, string categoryName, string layoutName)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return 0;
					}
					int num = 0;
					int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						ControllerType controllerType = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.XTHWpbJIAmOoRnsBgUCJiAgOjelC(i);
						int layoutId = ReInput.mapping.GetLayoutId(controllerType, layoutName);
						if (layoutId >= 0)
						{
							num += this.SetMapsEnabled(state, controllerType, mapCategoryId, layoutId);
						}
					}
					return num;
				}

				// Token: 0x060010F0 RID: 4336 RVA: 0x000686C0 File Offset: 0x000668C0
				public int SetMapsEnabled(bool state, ControllerType controllerType, int categoryId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (categoryId < 0)
					{
						return 0;
					}
					int num = 0;
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					int num2 = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < num2; i++)
					{
						num += iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.OnkQwJkUwhMToIjDRQvckiPNXLrS(state, categoryId);
					}
					return num;
				}

				// Token: 0x060010F1 RID: 4337 RVA: 0x0006872C File Offset: 0x0006692C
				public int SetMapsEnabled(bool state, ControllerType controllerType, string categoryName)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return 0;
					}
					return this.SetMapsEnabled(state, controllerType, mapCategoryId);
				}

				// Token: 0x060010F2 RID: 4338 RVA: 0x00068770 File Offset: 0x00066970
				public int SetMapsEnabled(bool state, ControllerType controllerType, int categoryId, int layoutId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (categoryId < 0 || layoutId < 0)
					{
						return 0;
					}
					int num = 0;
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					int num2 = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < num2; i++)
					{
						num += iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.OnkQwJkUwhMToIjDRQvckiPNXLrS(state, categoryId, layoutId);
					}
					return num;
				}

				// Token: 0x060010F3 RID: 4339 RVA: 0x000687E4 File Offset: 0x000669E4
				public int SetMapsEnabled(bool state, ControllerType controllerType, string categoryName, string layoutName)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return 0;
					}
					int layoutId = ReInput.mapping.GetLayoutId(controllerType, layoutName);
					if (layoutId < 0)
					{
						return 0;
					}
					return this.SetMapsEnabled(state, controllerType, mapCategoryId, layoutId);
				}

				// Token: 0x060010F4 RID: 4340 RVA: 0x0006883C File Offset: 0x00066A3C
				public int SetMapsEnabled(bool state, Controller controller, int categoryId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (controller == null)
					{
						return 0;
					}
					if (categoryId < 0)
					{
						return 0;
					}
					Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB dzfjMYxWohrqInvcBMFFRVMUWgFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controller.type).GLZwhBvxtSPdPZNMQYPcpByWaHpC(controller.id);
					if (dzfjMYxWohrqInvcBMFFRVMUWgFB == null)
					{
						return 0;
					}
					return dzfjMYxWohrqInvcBMFFRVMUWgFB.ZbipOggctlfwHxEWpCkGjWzOEMLo.OnkQwJkUwhMToIjDRQvckiPNXLrS(state, categoryId);
				}

				// Token: 0x060010F5 RID: 4341 RVA: 0x000688A4 File Offset: 0x00066AA4
				public int SetMapsEnabled(bool state, Controller controller, int categoryId, int layoutId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (controller == null)
					{
						return 0;
					}
					if (categoryId < 0)
					{
						return 0;
					}
					if (layoutId < 0)
					{
						return 0;
					}
					Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB dzfjMYxWohrqInvcBMFFRVMUWgFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controller.type).GLZwhBvxtSPdPZNMQYPcpByWaHpC(controller.id);
					if (dzfjMYxWohrqInvcBMFFRVMUWgFB == null)
					{
						return 0;
					}
					return dzfjMYxWohrqInvcBMFFRVMUWgFB.ZbipOggctlfwHxEWpCkGjWzOEMLo.OnkQwJkUwhMToIjDRQvckiPNXLrS(state, categoryId, layoutId);
				}

				// Token: 0x060010F6 RID: 4342 RVA: 0x00068914 File Offset: 0x00066B14
				public int SetMapsEnabled(bool state, Controller controller, string categoryName)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (controller == null)
					{
						return 0;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return 0;
					}
					return this.SetMapsEnabled(state, controller, mapCategoryId);
				}

				// Token: 0x060010F7 RID: 4343 RVA: 0x0006895C File Offset: 0x00066B5C
				public int SetMapsEnabled(bool state, Controller controller, string categoryName, string layoutName)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0;
					}
					if (controller == null)
					{
						return 0;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					if (mapCategoryId < 0)
					{
						return 0;
					}
					int layoutId = ReInput.mapping.GetLayoutId(controller.type, layoutName);
					if (layoutId < 0)
					{
						return 0;
					}
					return this.SetMapsEnabled(state, controller, mapCategoryId, layoutId);
				}

				// Token: 0x060010F8 RID: 4344 RVA: 0x000689C0 File Offset: 0x00066BC0
				public void LoadDefaultMaps(ControllerType controllerType)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return;
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						this.bfMfwblMfcfDvQBKOOdcZkuaqlKe(false);
						return;
					case ControllerType.Mouse:
						this.gMDWusaDaqGplKwNQlBkgITONMfyA(false);
						return;
					case ControllerType.Joystick:
						this.DPxyFakQVAGooVahoHLLbvjXSTeiA(false);
						return;
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						this.BzBeNWHqfWPqiIgEtGxuIDVJiLHRA(false);
						return;
					}
				}

				// Token: 0x060010F9 RID: 4345 RVA: 0x0001E125 File Offset: 0x0001C325
				public bool ContainsMapInCategory(InputMapCategory category)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return category != null && this.ContainsMapInCategory(category.id);
				}

				// Token: 0x060010FA RID: 4346 RVA: 0x00068A28 File Offset: 0x00066C28
				public bool ContainsMapInCategory(int categoryId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					if (categoryId < 0)
					{
						return false;
					}
					int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i);
						int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < num; j++)
						{
							if (iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo.padFVsiFqCdlBBNWjpKWvGpVkDbQb(categoryId))
							{
								return true;
							}
						}
					}
					return false;
				}

				// Token: 0x060010FB RID: 4347 RVA: 0x00068AB4 File Offset: 0x00066CB4
				public bool ContainsMapInCategory(string categoryName)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
					return mapCategoryId >= 0 && this.ContainsMapInCategory(mapCategoryId);
				}

				// Token: 0x060010FC RID: 4348 RVA: 0x00068AF8 File Offset: 0x00066CF8
				public bool ContainsMapInCategory(ControllerType controllerType, int categoryId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					if (categoryId < 0)
					{
						return false;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < num; i++)
					{
						if (iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.padFVsiFqCdlBBNWjpKWvGpVkDbQb(categoryId))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x170003FC RID: 1020
				// (get) Token: 0x060010FD RID: 4349 RVA: 0x0001E153 File Offset: 0x0001C353
				public IList<InputBehavior> InputBehaviors
				{
					get
					{
						if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
						{
							ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
							return EmptyObjects<InputBehavior>.EmptyReadOnlyIListT;
						}
						return this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.iFDPSaVVHLvQoHkzYcSBiwchugxOA.kfGhdrCuyLPWiTXLPJsjAPkrsbh(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc);
					}
				}

				// Token: 0x060010FE RID: 4350 RVA: 0x0001E18F File Offset: 0x0001C38F
				public InputBehavior GetInputBehavior(int behaviorId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.iFDPSaVVHLvQoHkzYcSBiwchugxOA.vkQUTSuPxCEYuvmQKoFyRGWlCxMF(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc, behaviorId);
				}

				// Token: 0x060010FF RID: 4351 RVA: 0x0001E1C8 File Offset: 0x0001C3C8
				public InputBehavior GetInputBehavior(string behaviorName)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.iFDPSaVVHLvQoHkzYcSBiwchugxOA.vkQUTSuPxCEYuvmQKoFyRGWlCxMF(this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc, behaviorName);
				}

				// Token: 0x06001100 RID: 4352 RVA: 0x0001E201 File Offset: 0x0001C401
				internal void ghcFXaeluEzFoqotslqiBdlfTausB()
				{
					this.CLKGcVNAYgkoZScFBUOeHxjFVEJk.LoadDefaults();
					this.gjJcUCmrjXDSprVSMYdFlfczKLUP.LoadDefaults();
				}

				// Token: 0x06001101 RID: 4353 RVA: 0x00068B64 File Offset: 0x00066D64
				internal void DPxyFakQVAGooVahoHLLbvjXSTeiA(bool A_1)
				{
					if (this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.BzUVYcmwAiXVZxBWVaPdylYDuqNK == null)
					{
						return;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Joystick);
					this.qaphobdakVIaivvjFduTdrrmNmbFb.fBGufrXFKkbPovkbWTiJhyOVUpxJ.HNCnkRVtIVcRtaoUCpsdukAzDzyr();
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < num; i++)
					{
						Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<Joystick, JoystickMap>.LFLdlCfArBbkZJmAhmaIuUGJcANV lfldlCfArBbkZJmAhmaIuUGJcANV = (Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<Joystick, JoystickMap>.LFLdlCfArBbkZJmAhmaIuUGJcANV)iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
						bool[] array = null;
						if (!A_1)
						{
							int num2 = lfldlCfArBbkZJmAhmaIuUGJcANV.ZbipOggctlfwHxEWpCkGjWzOEMLo.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
							array = new bool[num2];
							for (int j = 0; j < num2; j++)
							{
								array[j] = lfldlCfArBbkZJmAhmaIuUGJcANV.ZbipOggctlfwHxEWpCkGjWzOEMLo.kjhvcpGBufIWOTrGucVztSzKqpxp(j).enabled;
							}
						}
						lfldlCfArBbkZJmAhmaIuUGJcANV.ZbipOggctlfwHxEWpCkGjWzOEMLo.XAirnyQMgVEOfKycQSuOAyFtPbzG(false);
						for (int k = 0; k < this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.BzUVYcmwAiXVZxBWVaPdylYDuqNK.Length; k++)
						{
							this.WAKGGcvYMTxkjYEspGJSqtpQyXif(lfldlCfArBbkZJmAhmaIuUGJcANV.RSWmlfbhZHOlNoAFouVXPmljbOsJA, lfldlCfArBbkZJmAhmaIuUGJcANV.ZbipOggctlfwHxEWpCkGjWzOEMLo, this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.BzUVYcmwAiXVZxBWVaPdylYDuqNK[k], A_1);
						}
						if (!A_1)
						{
							int num3 = MathTools.Min(array.Length, lfldlCfArBbkZJmAhmaIuUGJcANV.ZbipOggctlfwHxEWpCkGjWzOEMLo.wgnAONpkIEXkoTKPvuHuqNIPoOEL);
							for (int l = 0; l < num3; l++)
							{
								lfldlCfArBbkZJmAhmaIuUGJcANV.ZbipOggctlfwHxEWpCkGjWzOEMLo.kjhvcpGBufIWOTrGucVztSzKqpxp(l).enabled = array[l];
							}
						}
					}
					bool loadFromUserDataStore = this.gjJcUCmrjXDSprVSMYdFlfczKLUP.loadFromUserDataStore;
					this.gjJcUCmrjXDSprVSMYdFlfczKLUP.loadFromUserDataStore = false;
					this.gjJcUCmrjXDSprVSMYdFlfczKLUP.Apply();
					this.gjJcUCmrjXDSprVSMYdFlfczKLUP.loadFromUserDataStore = loadFromUserDataStore;
				}

				// Token: 0x06001102 RID: 4354 RVA: 0x00068CC8 File Offset: 0x00066EC8
				internal void bfMfwblMfcfDvQBKOOdcZkuaqlKe(bool A_1)
				{
					if (this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.snSGWsNQbcYYZplIaMhxxwpBBLAS == null)
					{
						return;
					}
					KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Keyboard).GLZwhBvxtSPdPZNMQYPcpByWaHpC(0).ZbipOggctlfwHxEWpCkGjWzOEMLo;
					bool[] array = null;
					if (!A_1)
					{
						int num = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						array = new bool[num];
						for (int i = 0; i < num; i++)
						{
							array[i] = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(i).enabled;
						}
					}
					kbwfhSEpYUYUWYJwQsSuhowhVJae.XAirnyQMgVEOfKycQSuOAyFtPbzG(false);
					for (int j = 0; j < this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.snSGWsNQbcYYZplIaMhxxwpBBLAS.Length; j++)
					{
						fXytzGLnGwrJspIfBSYixpOzHpCt fXytzGLnGwrJspIfBSYixpOzHpCt = this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.snSGWsNQbcYYZplIaMhxxwpBBLAS[j];
						if (fXytzGLnGwrJspIfBSYixpOzHpCt.PFtCwirctRepmbQWgHJvaeVJHhqdA >= 0 && fXytzGLnGwrJspIfBSYixpOzHpCt.KZJZTkHuvrrEJKEaALzbvTFYqaRs >= 0)
						{
							KeyboardMap keyboardMap = ReInput.UserData.FindKeyboardMap_Game(ReInput.controllers.Keyboard, fXytzGLnGwrJspIfBSYixpOzHpCt.PFtCwirctRepmbQWgHJvaeVJHhqdA, fXytzGLnGwrJspIfBSYixpOzHpCt.KZJZTkHuvrrEJKEaALzbvTFYqaRs);
							if (A_1)
							{
								keyboardMap.enabled = fXytzGLnGwrJspIfBSYixpOzHpCt.qDOCzSfOnMffBhcMqQcuUIeAKcOO;
							}
							this.TWaISlverJWRsGUilTliDlIBKSej(ControllerType.Keyboard, 0, keyboardMap, BoolOption.Default);
						}
					}
					if (!A_1)
					{
						int num2 = MathTools.Min(array.Length, kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL);
						for (int k = 0; k < num2; k++)
						{
							kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(k).enabled = array[k];
						}
					}
					bool loadFromUserDataStore = this.gjJcUCmrjXDSprVSMYdFlfczKLUP.loadFromUserDataStore;
					this.gjJcUCmrjXDSprVSMYdFlfczKLUP.loadFromUserDataStore = false;
					this.gjJcUCmrjXDSprVSMYdFlfczKLUP.Apply();
					this.gjJcUCmrjXDSprVSMYdFlfczKLUP.loadFromUserDataStore = loadFromUserDataStore;
				}

				// Token: 0x06001103 RID: 4355 RVA: 0x00068E1C File Offset: 0x0006701C
				internal void gMDWusaDaqGplKwNQlBkgITONMfyA(bool A_1)
				{
					if (this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.wGOKXbYbDNGKrOVplOYZiuSSQFhG == null)
					{
						return;
					}
					KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Mouse).GLZwhBvxtSPdPZNMQYPcpByWaHpC(0).ZbipOggctlfwHxEWpCkGjWzOEMLo;
					bool[] array = null;
					if (!A_1)
					{
						int num = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						array = new bool[num];
						for (int i = 0; i < num; i++)
						{
							array[i] = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(i).enabled;
						}
					}
					kbwfhSEpYUYUWYJwQsSuhowhVJae.XAirnyQMgVEOfKycQSuOAyFtPbzG(false);
					for (int j = 0; j < this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.wGOKXbYbDNGKrOVplOYZiuSSQFhG.Length; j++)
					{
						fXytzGLnGwrJspIfBSYixpOzHpCt fXytzGLnGwrJspIfBSYixpOzHpCt = this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.wGOKXbYbDNGKrOVplOYZiuSSQFhG[j];
						if (fXytzGLnGwrJspIfBSYixpOzHpCt.PFtCwirctRepmbQWgHJvaeVJHhqdA >= 0 && fXytzGLnGwrJspIfBSYixpOzHpCt.KZJZTkHuvrrEJKEaALzbvTFYqaRs >= 0)
						{
							MouseMap mouseMap = ReInput.UserData.FindMouseMap_Game(ReInput.controllers.Mouse, fXytzGLnGwrJspIfBSYixpOzHpCt.PFtCwirctRepmbQWgHJvaeVJHhqdA, fXytzGLnGwrJspIfBSYixpOzHpCt.KZJZTkHuvrrEJKEaALzbvTFYqaRs);
							if (A_1)
							{
								mouseMap.enabled = fXytzGLnGwrJspIfBSYixpOzHpCt.qDOCzSfOnMffBhcMqQcuUIeAKcOO;
							}
							this.TWaISlverJWRsGUilTliDlIBKSej(ControllerType.Mouse, 0, mouseMap, BoolOption.Default);
						}
					}
					if (!A_1)
					{
						int num2 = MathTools.Min(array.Length, kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL);
						for (int k = 0; k < num2; k++)
						{
							kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(k).enabled = array[k];
						}
					}
					bool loadFromUserDataStore = this.gjJcUCmrjXDSprVSMYdFlfczKLUP.loadFromUserDataStore;
					this.gjJcUCmrjXDSprVSMYdFlfczKLUP.loadFromUserDataStore = false;
					this.gjJcUCmrjXDSprVSMYdFlfczKLUP.Apply();
					this.gjJcUCmrjXDSprVSMYdFlfczKLUP.loadFromUserDataStore = loadFromUserDataStore;
				}

				// Token: 0x06001104 RID: 4356 RVA: 0x00068F70 File Offset: 0x00067170
				internal void BzBeNWHqfWPqiIgEtGxuIDVJiLHRA(bool A_1)
				{
					if (this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.kIXVwfNVDwaZzEGWHJSFgybMqgtw == null)
					{
						return;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(ControllerType.Custom);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < num; i++)
					{
						Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<CustomController, CustomControllerMap>.LFLdlCfArBbkZJmAhmaIuUGJcANV lfldlCfArBbkZJmAhmaIuUGJcANV = (Player.ControllerHelper.MYsiARxhzFlOtreEkGtydQxVelwyA<CustomController, CustomControllerMap>.LFLdlCfArBbkZJmAhmaIuUGJcANV)iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
						bool[] array = null;
						if (!A_1)
						{
							int num2 = lfldlCfArBbkZJmAhmaIuUGJcANV.ZbipOggctlfwHxEWpCkGjWzOEMLo.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
							array = new bool[num2];
							for (int j = 0; j < num2; j++)
							{
								array[j] = lfldlCfArBbkZJmAhmaIuUGJcANV.ZbipOggctlfwHxEWpCkGjWzOEMLo.kjhvcpGBufIWOTrGucVztSzKqpxp(j).enabled;
							}
						}
						lfldlCfArBbkZJmAhmaIuUGJcANV.ZbipOggctlfwHxEWpCkGjWzOEMLo.XAirnyQMgVEOfKycQSuOAyFtPbzG(false);
						for (int k = 0; k < this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.kIXVwfNVDwaZzEGWHJSFgybMqgtw.Length; k++)
						{
							this.CTnoyGUaZxNNaJgKhmHipPLbuLMd(lfldlCfArBbkZJmAhmaIuUGJcANV.RSWmlfbhZHOlNoAFouVXPmljbOsJA, lfldlCfArBbkZJmAhmaIuUGJcANV.ZbipOggctlfwHxEWpCkGjWzOEMLo, this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.kIXVwfNVDwaZzEGWHJSFgybMqgtw[k], A_1);
						}
						if (!A_1)
						{
							int num3 = MathTools.Min(array.Length, lfldlCfArBbkZJmAhmaIuUGJcANV.ZbipOggctlfwHxEWpCkGjWzOEMLo.wgnAONpkIEXkoTKPvuHuqNIPoOEL);
							for (int l = 0; l < num3; l++)
							{
								lfldlCfArBbkZJmAhmaIuUGJcANV.ZbipOggctlfwHxEWpCkGjWzOEMLo.kjhvcpGBufIWOTrGucVztSzKqpxp(l).enabled = array[l];
							}
						}
					}
					bool loadFromUserDataStore = this.gjJcUCmrjXDSprVSMYdFlfczKLUP.loadFromUserDataStore;
					this.gjJcUCmrjXDSprVSMYdFlfczKLUP.loadFromUserDataStore = false;
					this.gjJcUCmrjXDSprVSMYdFlfczKLUP.Apply();
					this.gjJcUCmrjXDSprVSMYdFlfczKLUP.loadFromUserDataStore = loadFromUserDataStore;
				}

				// Token: 0x06001105 RID: 4357 RVA: 0x0001E219 File Offset: 0x0001C419
				private Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB RxZPMoYxTLEtxFBMFKssuZVAuyym<\u0001>() where \u0001 : ControllerMap
				{
					return this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<\u0001>());
				}

				// Token: 0x06001106 RID: 4358 RVA: 0x000690C4 File Offset: 0x000672C4
				internal kydvEFJhKrjRITsJqSgaMLhYJyHh<JoystickMap> aLkWRCJevWCTKPruKFXivuuwVBf(Joystick A_1, bool A_2)
				{
					if (A_1 == null || this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.BzUVYcmwAiXVZxBWVaPdylYDuqNK == null)
					{
						return null;
					}
					kydvEFJhKrjRITsJqSgaMLhYJyHh<JoystickMap> kydvEFJhKrjRITsJqSgaMLhYJyHh = new kydvEFJhKrjRITsJqSgaMLhYJyHh<JoystickMap>(A_1.id);
					for (int i = 0; i < this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.BzUVYcmwAiXVZxBWVaPdylYDuqNK.Length; i++)
					{
						this.WAKGGcvYMTxkjYEspGJSqtpQyXif(A_1, kydvEFJhKrjRITsJqSgaMLhYJyHh, this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.BzUVYcmwAiXVZxBWVaPdylYDuqNK[i], A_2);
					}
					if (kydvEFJhKrjRITsJqSgaMLhYJyHh.wgnAONpkIEXkoTKPvuHuqNIPoOEL == 0)
					{
						return null;
					}
					return kydvEFJhKrjRITsJqSgaMLhYJyHh;
				}

				// Token: 0x06001107 RID: 4359 RVA: 0x00069128 File Offset: 0x00067328
				private void WAKGGcvYMTxkjYEspGJSqtpQyXif(Joystick A_1, kydvEFJhKrjRITsJqSgaMLhYJyHh<JoystickMap> A_2, fXytzGLnGwrJspIfBSYixpOzHpCt A_3, bool A_4)
				{
					if (A_1 == null || A_3 == null)
					{
						return;
					}
					if (A_3.PFtCwirctRepmbQWgHJvaeVJHhqdA < 0 || A_3.KZJZTkHuvrrEJKEaALzbvTFYqaRs < 0)
					{
						return;
					}
					JoystickMap joystickMap = ReInput.UserData.DWgCOzBQBzeLHMmVfwBsMttEbaMxA(A_1, A_3.PFtCwirctRepmbQWgHJvaeVJHhqdA, A_3.KZJZTkHuvrrEJKEaALzbvTFYqaRs);
					this.oFwEfFgnmlESdpkpOewmfVhuuCKJ(A_1, joystickMap);
					BoolOption boolOption = BoolOption.Default;
					if (A_4)
					{
						boolOption = (A_3.qDOCzSfOnMffBhcMqQcuUIeAKcOO ? BoolOption.True : BoolOption.False);
					}
					A_2.OOfzIWcAQLfUxDTsomjCKRPYGigF(joystickMap, boolOption);
				}

				// Token: 0x06001108 RID: 4360 RVA: 0x0006918C File Offset: 0x0006738C
				internal kydvEFJhKrjRITsJqSgaMLhYJyHh<CustomControllerMap> jfMWjGkSaPQXgeHdGVumDLRQqStI(CustomController A_1, bool A_2)
				{
					if (A_1 == null || this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.kIXVwfNVDwaZzEGWHJSFgybMqgtw == null)
					{
						return null;
					}
					kydvEFJhKrjRITsJqSgaMLhYJyHh<CustomControllerMap> kydvEFJhKrjRITsJqSgaMLhYJyHh = new kydvEFJhKrjRITsJqSgaMLhYJyHh<CustomControllerMap>(A_1.id);
					for (int i = 0; i < this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.kIXVwfNVDwaZzEGWHJSFgybMqgtw.Length; i++)
					{
						this.CTnoyGUaZxNNaJgKhmHipPLbuLMd(A_1, kydvEFJhKrjRITsJqSgaMLhYJyHh, this.InBXiqwlGsJFOjgFjPAZKjdKiUWG.kIXVwfNVDwaZzEGWHJSFgybMqgtw[i], A_2);
					}
					if (kydvEFJhKrjRITsJqSgaMLhYJyHh.wgnAONpkIEXkoTKPvuHuqNIPoOEL == 0)
					{
						return null;
					}
					return kydvEFJhKrjRITsJqSgaMLhYJyHh;
				}

				// Token: 0x06001109 RID: 4361 RVA: 0x000691F0 File Offset: 0x000673F0
				private void CTnoyGUaZxNNaJgKhmHipPLbuLMd(CustomController A_1, kydvEFJhKrjRITsJqSgaMLhYJyHh<CustomControllerMap> A_2, fXytzGLnGwrJspIfBSYixpOzHpCt A_3, bool A_4)
				{
					if (A_1 == null || A_3 == null)
					{
						return;
					}
					if (A_3.PFtCwirctRepmbQWgHJvaeVJHhqdA < 0 || A_3.KZJZTkHuvrrEJKEaALzbvTFYqaRs < 0)
					{
						return;
					}
					CustomControllerMap customControllerMap = ReInput.UserData.ubxmKdiOUkXnlyUGWFbQLBLiDeVEA(A_3.PFtCwirctRepmbQWgHJvaeVJHhqdA, A_1.sourceControllerId, A_3.KZJZTkHuvrrEJKEaALzbvTFYqaRs);
					this.oFwEfFgnmlESdpkpOewmfVhuuCKJ(A_1, customControllerMap);
					BoolOption boolOption = BoolOption.Default;
					if (A_4)
					{
						boolOption = (A_3.qDOCzSfOnMffBhcMqQcuUIeAKcOO ? BoolOption.True : BoolOption.False);
					}
					A_2.OOfzIWcAQLfUxDTsomjCKRPYGigF(customControllerMap, boolOption);
				}

				// Token: 0x0600110A RID: 4362 RVA: 0x0001E230 File Offset: 0x0001C430
				internal void oFwEfFgnmlESdpkpOewmfVhuuCKJ(Controller A_1, ControllerMap A_2)
				{
					if (A_1 == null || A_2 == null)
					{
						return;
					}
					A_2.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
					A_1.oFwEfFgnmlESdpkpOewmfVhuuCKJ(A_2);
				}

				// Token: 0x0600110B RID: 4363 RVA: 0x00069258 File Offset: 0x00067458
				private IList<\u0001> AzUzloJYibIdMASsrHNwUTItIvRw<\u0001>(int A_1) where \u0001 : ControllerMap
				{
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.RxZPMoYxTLEtxFBMFKssuZVAuyym<\u0001>();
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_1);
					if (num < 0)
					{
						return EmptyObjects<\u0001>.EmptyReadOnlyIListT;
					}
					return iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.wacEQJUJVIVQryyOPOoBuIxoJNnW<\u0001>();
				}

				// Token: 0x0600110C RID: 4364 RVA: 0x00069290 File Offset: 0x00067490
				private IList<\u0001> AzUzloJYibIdMASsrHNwUTItIvRw<\u0001>(Controller A_1) where \u0001 : ControllerMap
				{
					Player.ControllerHelper.DZfjMYxWohrqInvcBMFFRVMUWgFB dzfjMYxWohrqInvcBMFFRVMUWgFB = this.RxZPMoYxTLEtxFBMFKssuZVAuyym<\u0001>().GLZwhBvxtSPdPZNMQYPcpByWaHpC(A_1);
					if (dzfjMYxWohrqInvcBMFFRVMUWgFB == null)
					{
						return null;
					}
					return dzfjMYxWohrqInvcBMFFRVMUWgFB.ZbipOggctlfwHxEWpCkGjWzOEMLo.wacEQJUJVIVQryyOPOoBuIxoJNnW<\u0001>();
				}

				// Token: 0x0600110D RID: 4365 RVA: 0x000692BC File Offset: 0x000674BC
				private IList<ControllerMap> AzUzloJYibIdMASsrHNwUTItIvRw(ControllerType A_1, int A_2)
				{
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return EmptyObjects<ControllerMap>.EmptyReadOnlyIListT;
					}
					return iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
				}

				// Token: 0x0600110E RID: 4366 RVA: 0x0001E251 File Offset: 0x0001C451
				private IList<ControllerMap> AzUzloJYibIdMASsrHNwUTItIvRw(Controller A_1)
				{
					return this.AzUzloJYibIdMASsrHNwUTItIvRw(A_1.type, A_1.id);
				}

				// Token: 0x0600110F RID: 4367 RVA: 0x0001E265 File Offset: 0x0001C465
				private void ASIDeQTpixwLdNAhmDTZEAxEqwWS(ControllerType A_1, int A_2, int A_3, int A_4)
				{
					this.ASIDeQTpixwLdNAhmDTZEAxEqwWS(A_1, A_2, A_3, A_4, BoolOption.Default);
				}

				// Token: 0x06001110 RID: 4368 RVA: 0x0001E273 File Offset: 0x0001C473
				private void ASIDeQTpixwLdNAhmDTZEAxEqwWS(Controller A_1, int A_2, int A_3)
				{
					this.ASIDeQTpixwLdNAhmDTZEAxEqwWS(A_1, A_2, A_3, BoolOption.Default);
				}

				// Token: 0x06001111 RID: 4369 RVA: 0x0001E27F File Offset: 0x0001C47F
				private void ASIDeQTpixwLdNAhmDTZEAxEqwWS(ControllerType A_1, int A_2, string A_3, string A_4)
				{
					this.ASIDeQTpixwLdNAhmDTZEAxEqwWS(A_1, A_2, A_3, A_4, BoolOption.Default);
				}

				// Token: 0x06001112 RID: 4370 RVA: 0x0001E28D File Offset: 0x0001C48D
				private void ASIDeQTpixwLdNAhmDTZEAxEqwWS(Controller A_1, string A_2, string A_3)
				{
					this.ASIDeQTpixwLdNAhmDTZEAxEqwWS(A_1, A_2, A_3, BoolOption.Default);
				}

				// Token: 0x06001113 RID: 4371 RVA: 0x00069300 File Offset: 0x00067500
				private void ASIDeQTpixwLdNAhmDTZEAxEqwWS(ControllerType A_1, int A_2, int A_3, int A_4, BoolOption A_5)
				{
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return;
					}
					Controller controller = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).RSWmlfbhZHOlNoAFouVXPmljbOsJA;
					ControllerMap controllerMap = ReInput.UserData.mbzNTwPlQcKieAgeJIFSkUsibWYN(controller, A_3, A_4);
					this.TWaISlverJWRsGUilTliDlIBKSej(controller.type, controller.id, controllerMap, A_5);
				}

				// Token: 0x06001114 RID: 4372 RVA: 0x0001E299 File Offset: 0x0001C499
				private void ASIDeQTpixwLdNAhmDTZEAxEqwWS(Controller A_1, int A_2, int A_3, BoolOption A_4)
				{
					this.ASIDeQTpixwLdNAhmDTZEAxEqwWS(A_1.type, A_1.id, A_2, A_3, A_4);
				}

				// Token: 0x06001115 RID: 4373 RVA: 0x00069360 File Offset: 0x00067560
				private void ASIDeQTpixwLdNAhmDTZEAxEqwWS(ControllerType A_1, int A_2, string A_3, string A_4, BoolOption A_5)
				{
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(A_3);
					int layoutId = ReInput.mapping.GetLayoutId(A_1, A_4);
					if (mapCategoryId < 0 || layoutId < 0)
					{
						return;
					}
					this.ASIDeQTpixwLdNAhmDTZEAxEqwWS(A_1, A_2, mapCategoryId, layoutId, A_5);
				}

				// Token: 0x06001116 RID: 4374 RVA: 0x0001E2B1 File Offset: 0x0001C4B1
				private void ASIDeQTpixwLdNAhmDTZEAxEqwWS(Controller A_1, string A_2, string A_3, BoolOption A_4)
				{
					this.ASIDeQTpixwLdNAhmDTZEAxEqwWS(A_1.type, A_1.id, A_2, A_3, A_4);
				}

				// Token: 0x06001117 RID: 4375 RVA: 0x0006939C File Offset: 0x0006759C
				private void TWaISlverJWRsGUilTliDlIBKSej(Controller A_1, ControllerMap A_2, BoolOption A_3)
				{
					if (A_1 == null || A_2 == null)
					{
						return;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1.type);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_1.id);
					if (num < 0)
					{
						return;
					}
					this.oFwEfFgnmlESdpkpOewmfVhuuCKJ(A_1, A_2);
					iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.OOfzIWcAQLfUxDTsomjCKRPYGigF(A_2, A_3);
					this.CLKGcVNAYgkoZScFBUOeHxjFVEJk.Apply();
				}

				// Token: 0x06001118 RID: 4376 RVA: 0x00069400 File Offset: 0x00067600
				private void TWaISlverJWRsGUilTliDlIBKSej(ControllerType A_1, int A_2, ControllerMap A_3, BoolOption A_4)
				{
					Controller controller = ReInput.controllers.GetController(A_1, A_2);
					if (controller == null)
					{
						return;
					}
					this.TWaISlverJWRsGUilTliDlIBKSej(controller, A_3, A_4);
				}

				// Token: 0x06001119 RID: 4377 RVA: 0x00069428 File Offset: 0x00067628
				private bool YPBAbzxesUCcsYgUMWFKdNNsDheY(ControllerType A_1, int A_2, string A_3)
				{
					if (A_3 == null || A_3 == string.Empty)
					{
						return false;
					}
					if (this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1).oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2) < 0)
					{
						return false;
					}
					ControllerMap controllerMap = ControllerMap.cAHKDQxRzrFTQhvTGuCoLfSLJeXq(A_1);
					if (!controllerMap.AyxEqelgPCsjXBsuIqIgDqbREEmv(A_3))
					{
						return false;
					}
					this.TWaISlverJWRsGUilTliDlIBKSej(A_1, A_2, controllerMap, BoolOption.Default);
					return true;
				}

				// Token: 0x0600111A RID: 4378 RVA: 0x00069480 File Offset: 0x00067680
				private int ksdPusAPqmidpGUUIRQuEWYjhYHs(ControllerType A_1, int A_2, List<string> A_3)
				{
					if (A_3 == null || A_3.Count == 0)
					{
						return 0;
					}
					if (this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1).oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2) < 0)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < A_3.Count; i++)
					{
						if (this.YPBAbzxesUCcsYgUMWFKdNNsDheY(A_1, A_2, A_3[i]))
						{
							num++;
						}
					}
					return num;
				}

				// Token: 0x0600111B RID: 4379 RVA: 0x000694E0 File Offset: 0x000676E0
				private bool PDtDyaJXvCMhOhkYgiDuaGRKlaPF(ControllerType A_1, int A_2, string A_3)
				{
					if (A_3 == null || A_3 == string.Empty)
					{
						return false;
					}
					if (this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1).oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2) < 0)
					{
						return false;
					}
					ControllerMap controllerMap = ControllerMap.cAHKDQxRzrFTQhvTGuCoLfSLJeXq(A_1);
					if (!controllerMap.GXvXjHjZzDgylTndLeeRUsSjVJAC(A_3))
					{
						return false;
					}
					this.TWaISlverJWRsGUilTliDlIBKSej(A_1, A_2, controllerMap, BoolOption.Default);
					return true;
				}

				// Token: 0x0600111C RID: 4380 RVA: 0x00069538 File Offset: 0x00067738
				private int goVfxCwtGTgKuujaLbwmiVtWNvEfb(ControllerType A_1, int A_2, List<string> A_3)
				{
					if (A_3 == null || A_3.Count == 0)
					{
						return 0;
					}
					if (this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1).oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2) < 0)
					{
						return 0;
					}
					int num = 0;
					for (int i = 0; i < A_3.Count; i++)
					{
						if (this.PDtDyaJXvCMhOhkYgiDuaGRKlaPF(A_1, A_2, A_3[i]))
						{
							num++;
						}
					}
					return num;
				}

				// Token: 0x0600111D RID: 4381 RVA: 0x00069598 File Offset: 0x00067798
				private void mRXtzOopFomItxkuRCgeKSpueOmL(ControllerType A_1, int A_2, int A_3, int A_4)
				{
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return;
					}
					Controller controller = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).RSWmlfbhZHOlNoAFouVXPmljbOsJA;
					ControllerMap controllerMap = ControllerMap.GGaBEpxRLkDxLMAeKAjsDZppqrtOA(controller, A_3, A_4);
					this.TWaISlverJWRsGUilTliDlIBKSej(controller.type, controller.id, controllerMap, BoolOption.Default);
				}

				// Token: 0x0600111E RID: 4382 RVA: 0x0001E2C9 File Offset: 0x0001C4C9
				private void mRXtzOopFomItxkuRCgeKSpueOmL(Controller A_1, int A_2, int A_3)
				{
					this.mRXtzOopFomItxkuRCgeKSpueOmL(A_1.type, A_1.id, A_2, A_3);
				}

				// Token: 0x0600111F RID: 4383 RVA: 0x000695F0 File Offset: 0x000677F0
				private void mRXtzOopFomItxkuRCgeKSpueOmL(ControllerType A_1, int A_2, string A_3, string A_4)
				{
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(A_3);
					int layoutId = ReInput.mapping.GetLayoutId(A_1, A_4);
					if (mapCategoryId < 0 || layoutId < 0)
					{
						return;
					}
					this.mRXtzOopFomItxkuRCgeKSpueOmL(A_1, A_2, mapCategoryId, layoutId);
				}

				// Token: 0x06001120 RID: 4384 RVA: 0x0001E2DF File Offset: 0x0001C4DF
				private void mRXtzOopFomItxkuRCgeKSpueOmL(Controller A_1, string A_2, string A_3)
				{
					this.mRXtzOopFomItxkuRCgeKSpueOmL(A_1.type, A_1.id, A_2, A_3);
				}

				// Token: 0x06001121 RID: 4385 RVA: 0x0006962C File Offset: 0x0006782C
				private void SSUVIQqKymOMvmDnsgTKOwFmSraW(ControllerType A_1, int A_2, int A_3)
				{
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return;
					}
					iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.CeZtxoOiKBBmGHXFjjAUyjVmjUEE(A_3);
				}

				// Token: 0x06001122 RID: 4386 RVA: 0x0001E2F5 File Offset: 0x0001C4F5
				private void SSUVIQqKymOMvmDnsgTKOwFmSraW(Controller A_1, int A_2)
				{
					this.SSUVIQqKymOMvmDnsgTKOwFmSraW(A_1.type, A_1.id, A_2);
				}

				// Token: 0x06001123 RID: 4387 RVA: 0x0006966C File Offset: 0x0006786C
				private void SSUVIQqKymOMvmDnsgTKOwFmSraW(ControllerType A_1, int A_2, ControllerMap A_3)
				{
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return;
					}
					iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.lnPqGQTqcqaULhQZyHHBRVbypAoW(A_3);
				}

				// Token: 0x06001124 RID: 4388 RVA: 0x0001E30A File Offset: 0x0001C50A
				private void SSUVIQqKymOMvmDnsgTKOwFmSraW(Controller A_1, ControllerMap A_2)
				{
					this.SSUVIQqKymOMvmDnsgTKOwFmSraW(A_1.type, A_1.id, A_2.id);
				}

				// Token: 0x06001125 RID: 4389 RVA: 0x000696AC File Offset: 0x000678AC
				private void SSUVIQqKymOMvmDnsgTKOwFmSraW(ControllerType A_1, int A_2, int A_3, int A_4)
				{
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return;
					}
					iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.lnPqGQTqcqaULhQZyHHBRVbypAoW(A_3, A_4);
				}

				// Token: 0x06001126 RID: 4390 RVA: 0x0001E324 File Offset: 0x0001C524
				private void SSUVIQqKymOMvmDnsgTKOwFmSraW(Controller A_1, int A_2, int A_3)
				{
					this.SSUVIQqKymOMvmDnsgTKOwFmSraW(A_1.type, A_1.id, A_2, A_3);
				}

				// Token: 0x06001127 RID: 4391 RVA: 0x000696EC File Offset: 0x000678EC
				private void SSUVIQqKymOMvmDnsgTKOwFmSraW(ControllerType A_1, int A_2, string A_3, string A_4)
				{
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(A_3);
					int layoutId = ReInput.mapping.GetLayoutId(A_1, A_4);
					if (mapCategoryId < 0 || layoutId < 0)
					{
						return;
					}
					iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.lnPqGQTqcqaULhQZyHHBRVbypAoW(mapCategoryId, layoutId);
				}

				// Token: 0x06001128 RID: 4392 RVA: 0x0001E33A File Offset: 0x0001C53A
				private void SSUVIQqKymOMvmDnsgTKOwFmSraW(Controller A_1, string A_2, string A_3)
				{
					this.SSUVIQqKymOMvmDnsgTKOwFmSraW(A_1.type, A_1.id, A_2, A_3);
				}

				// Token: 0x06001129 RID: 4393 RVA: 0x00069750 File Offset: 0x00067950
				private ControllerMap ZcDjgIXjPFfMvAUqKvOzOlIdArTyA(ControllerType A_1, int A_2, int A_3)
				{
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return null;
					}
					return iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.uyJfPmMHQwASEPkZnHRbAwZoAajB(A_3);
				}

				// Token: 0x0600112A RID: 4394 RVA: 0x0001E350 File Offset: 0x0001C550
				private ControllerMap ZcDjgIXjPFfMvAUqKvOzOlIdArTyA(Controller A_1, int A_2)
				{
					return this.ZcDjgIXjPFfMvAUqKvOzOlIdArTyA(A_1.type, A_1.id, A_2);
				}

				// Token: 0x0600112B RID: 4395 RVA: 0x00069790 File Offset: 0x00067990
				private ControllerMap ZcDjgIXjPFfMvAUqKvOzOlIdArTyA(ControllerType A_1, int A_2, int A_3, int A_4)
				{
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return null;
					}
					return iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.uyJfPmMHQwASEPkZnHRbAwZoAajB(A_3, A_4);
				}

				// Token: 0x0600112C RID: 4396 RVA: 0x0001E365 File Offset: 0x0001C565
				private ControllerMap ZcDjgIXjPFfMvAUqKvOzOlIdArTyA(Controller A_1, int A_2, int A_3)
				{
					return this.ZcDjgIXjPFfMvAUqKvOzOlIdArTyA(A_1.type, A_1.id, A_2, A_3);
				}

				// Token: 0x0600112D RID: 4397 RVA: 0x000697D4 File Offset: 0x000679D4
				private ControllerMap ZcDjgIXjPFfMvAUqKvOzOlIdArTyA(ControllerType A_1, int A_2, string A_3, string A_4)
				{
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(A_3);
					int layoutId = ReInput.mapping.GetLayoutId(A_1, A_4);
					if (mapCategoryId < 0 || layoutId < 0)
					{
						return null;
					}
					return this.ZcDjgIXjPFfMvAUqKvOzOlIdArTyA(A_1, A_2, mapCategoryId, layoutId);
				}

				// Token: 0x0600112E RID: 4398 RVA: 0x0001E37B File Offset: 0x0001C57B
				private ControllerMap ZcDjgIXjPFfMvAUqKvOzOlIdArTyA(Controller A_1, string A_2, string A_3)
				{
					return this.ZcDjgIXjPFfMvAUqKvOzOlIdArTyA(A_1.type, A_1.id, A_2, A_3);
				}

				// Token: 0x0600112F RID: 4399 RVA: 0x00069810 File Offset: 0x00067A10
				private ControllerMap KumVyfnPEEcylKkzbXeLLtacPhOJ(ControllerType A_1, int A_2, int A_3)
				{
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return null;
					}
					return iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.CYZoccJkpJZvHeHPKrxPRRQpKSuT(A_3);
				}

				// Token: 0x06001130 RID: 4400 RVA: 0x0001E391 File Offset: 0x0001C591
				private ControllerMap KumVyfnPEEcylKkzbXeLLtacPhOJ(Controller A_1, int A_2)
				{
					return this.KumVyfnPEEcylKkzbXeLLtacPhOJ(A_1.type, A_1.id, A_2);
				}

				// Token: 0x06001131 RID: 4401 RVA: 0x00069850 File Offset: 0x00067A50
				private ControllerMap KumVyfnPEEcylKkzbXeLLtacPhOJ(ControllerType A_1, int A_2, string A_3)
				{
					int mapCategoryId = ReInput.UserData.GetMapCategoryId(A_3);
					if (mapCategoryId < 0)
					{
						return null;
					}
					return this.KumVyfnPEEcylKkzbXeLLtacPhOJ(A_1, A_2, mapCategoryId);
				}

				// Token: 0x06001132 RID: 4402 RVA: 0x0001E3A6 File Offset: 0x0001C5A6
				private ControllerMap KumVyfnPEEcylKkzbXeLLtacPhOJ(Controller A_1, string A_2)
				{
					return this.KumVyfnPEEcylKkzbXeLLtacPhOJ(A_1.type, A_1.id, A_2);
				}

				// Token: 0x06001133 RID: 4403 RVA: 0x00069878 File Offset: 0x00067A78
				private ControllerMap[] iAGIsvVsusqeEdCiyGxEbqMDTOBfA(ControllerType A_1)
				{
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = 0;
					for (int i = 0; i < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						num += iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					}
					ControllerMap[] array = new ControllerMap[num];
					num = 0;
					for (int j = 0; j < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; j++)
					{
						KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo;
						for (int k = 0; k < kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL; k++)
						{
							array[num] = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(k);
							num++;
						}
					}
					return array;
				}

				// Token: 0x06001134 RID: 4404 RVA: 0x00069914 File Offset: 0x00067B14
				private ControllerMapSaveData[] styOhMqJJQKxHaitehdwGBlFfmHT(ControllerType A_1, int A_2, bool A_3)
				{
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return null;
					}
					List<ControllerMapSaveData> list = new List<ControllerMapSaveData>();
					KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo;
					int i = 0;
					while (i < kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL)
					{
						ControllerMap controllerMap = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
						if (!A_3)
						{
							goto IL_0065;
						}
						InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(controllerMap.categoryId);
						if (mapCategory == null || mapCategory.userAssignable)
						{
							goto IL_0065;
						}
						IL_0082:
						i++;
						continue;
						IL_0065:
						Controller controller = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).RSWmlfbhZHOlNoAFouVXPmljbOsJA;
						list.Add(ControllerMapSaveData.cAHKDQxRzrFTQhvTGuCoLfSLJeXq(controller, controllerMap));
						goto IL_0082;
					}
					return list.ToArray();
				}

				// Token: 0x06001135 RID: 4405 RVA: 0x000699BC File Offset: 0x00067BBC
				private \u0001[] styOhMqJJQKxHaitehdwGBlFfmHT<\u0001>(int A_1, bool A_2) where \u0001 : ControllerMapSaveData
				{
					ControllerType controllerType = HlJJhrOCNRZFbalBBztYxXocpltn.uPgalUMMvNYfpofFfUBBmbNyrtBf<\u0001>();
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_1);
					if (num < 0)
					{
						return null;
					}
					List<\u0001> list = new List<\u0001>();
					KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo;
					int i = 0;
					while (i < kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL)
					{
						ControllerMap controllerMap = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(i);
						if (!A_2)
						{
							goto IL_006D;
						}
						InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(controllerMap.categoryId);
						if (mapCategory == null || mapCategory.userAssignable)
						{
							goto IL_006D;
						}
						IL_008A:
						i++;
						continue;
						IL_006D:
						Controller controller = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).RSWmlfbhZHOlNoAFouVXPmljbOsJA;
						list.Add(ControllerMapSaveData.cAHKDQxRzrFTQhvTGuCoLfSLJeXq<\u0001>(controller, controllerMap));
						goto IL_008A;
					}
					return list.ToArray();
				}

				// Token: 0x06001136 RID: 4406 RVA: 0x00069A6C File Offset: 0x00067C6C
				private ControllerMapSaveData[] etkemQjpDAvpaaGNOirbsOGtbnuWA(ControllerType A_1, bool A_2)
				{
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					List<ControllerMapSaveData> list = new List<ControllerMapSaveData>();
					for (int i = 0; i < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo;
						int j = 0;
						while (j < kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL)
						{
							ControllerMap controllerMap = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(j);
							if (!A_2)
							{
								goto IL_005B;
							}
							InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(controllerMap.categoryId);
							if (mapCategory == null || mapCategory.userAssignable)
							{
								goto IL_005B;
							}
							IL_0078:
							j++;
							continue;
							IL_005B:
							Controller controller = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA;
							list.Add(ControllerMapSaveData.cAHKDQxRzrFTQhvTGuCoLfSLJeXq(controller, controllerMap));
							goto IL_0078;
						}
					}
					return list.ToArray();
				}

				// Token: 0x06001137 RID: 4407 RVA: 0x00069B14 File Offset: 0x00067D14
				private \u0001[] etkemQjpDAvpaaGNOirbsOGtbnuWA<\u0001>(bool A_1) where \u0001 : ControllerMapSaveData
				{
					ControllerType controllerType = HlJJhrOCNRZFbalBBztYxXocpltn.uPgalUMMvNYfpofFfUBBmbNyrtBf<\u0001>();
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					List<\u0001> list = new List<\u0001>();
					for (int i = 0; i < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo;
						int j = 0;
						while (j < kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL)
						{
							ControllerMap controllerMap = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(j);
							if (!A_1)
							{
								goto IL_0063;
							}
							InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(controllerMap.categoryId);
							if (mapCategory == null || mapCategory.userAssignable)
							{
								goto IL_0063;
							}
							IL_0080:
							j++;
							continue;
							IL_0063:
							Controller controller = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).RSWmlfbhZHOlNoAFouVXPmljbOsJA;
							list.Add(ControllerMapSaveData.cAHKDQxRzrFTQhvTGuCoLfSLJeXq<\u0001>(controller, controllerMap));
							goto IL_0080;
						}
					}
					return list.ToArray();
				}

				// Token: 0x06001138 RID: 4408 RVA: 0x00069BC8 File Offset: 0x00067DC8
				private int NDhapCYmxusqsjIoYfnLqUIabtAM(ControllerType A_1, int A_2, int A_3, List<ControllerMap> A_4)
				{
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return 0;
					}
					return iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.ocWZkDfUUCODcufeJQHVeKjxuMJn(A_3, A_4, false);
				}

				// Token: 0x06001139 RID: 4409 RVA: 0x0001E3BB File Offset: 0x0001C5BB
				private int NDhapCYmxusqsjIoYfnLqUIabtAM(Controller A_1, int A_2, List<ControllerMap> A_3)
				{
					return this.NDhapCYmxusqsjIoYfnLqUIabtAM(A_1.type, A_1.id, A_2, A_3);
				}

				// Token: 0x0600113A RID: 4410 RVA: 0x00069C0C File Offset: 0x00067E0C
				private int NDhapCYmxusqsjIoYfnLqUIabtAM(ControllerType A_1, int A_2, string A_3, List<ControllerMap> A_4)
				{
					int mapCategoryId = ReInput.UserData.GetMapCategoryId(A_3);
					if (mapCategoryId < 0)
					{
						return 0;
					}
					return this.NDhapCYmxusqsjIoYfnLqUIabtAM(A_1, A_2, mapCategoryId, A_4);
				}

				// Token: 0x0600113B RID: 4411 RVA: 0x0001E3D1 File Offset: 0x0001C5D1
				private int NDhapCYmxusqsjIoYfnLqUIabtAM(Controller A_1, string A_2, List<ControllerMap> A_3)
				{
					return this.NDhapCYmxusqsjIoYfnLqUIabtAM(A_1.type, A_1.id, A_2, A_3);
				}

				// Token: 0x0600113C RID: 4412 RVA: 0x0001E3E7 File Offset: 0x0001C5E7
				private IEnumerable<ControllerMap> udneJCznUVbCoLnqoYJCSfLMzOrE(ControllerType A_1, int A_2, int A_3)
				{
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						yield break;
					}
					IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
					int num2;
					for (int i = 0; i < list.Count; i = num2 + 1)
					{
						if (list[i].categoryId == A_3)
						{
							yield return list[i];
						}
						num2 = i;
					}
					yield break;
				}

				// Token: 0x0600113D RID: 4413 RVA: 0x0001E40C File Offset: 0x0001C60C
				private IEnumerable<\u0001> udneJCznUVbCoLnqoYJCSfLMzOrE<\u0001>(int A_1, int A_2) where \u0001 : ControllerMap
				{
					ControllerType controllerType = HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA<\u0001>();
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controllerType);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_1);
					if (num < 0)
					{
						yield break;
					}
					IList<\u0001> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.wacEQJUJVIVQryyOPOoBuIxoJNnW<\u0001>();
					int num2;
					for (int i = 0; i < list.Count; i = num2 + 1)
					{
						if (list[i].categoryId == A_2)
						{
							yield return list[i];
						}
						num2 = i;
					}
					yield break;
				}

				// Token: 0x0600113E RID: 4414 RVA: 0x00069C38 File Offset: 0x00067E38
				private ActionElementMap FqbmJmQfEPSUgUortHAokpXfADDB(ControllerType A_1, int A_2, bool A_3)
				{
					if (A_2 < 0)
					{
						return null;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					for (int i = 0; i < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
						for (int j = 0; j < list.Count; j++)
						{
							if ((!A_3 || list[j].enabled) && list[j].ContainsAction(A_2))
							{
								ActionElementMap firstButtonMapWithAction = list[j].GetFirstButtonMapWithAction(A_2, A_3);
								if (firstButtonMapWithAction != null)
								{
									return firstButtonMapWithAction;
								}
							}
						}
					}
					return null;
				}

				// Token: 0x0600113F RID: 4415 RVA: 0x00069CCC File Offset: 0x00067ECC
				private ActionElementMap FqbmJmQfEPSUgUortHAokpXfADDB(ControllerType A_1, string A_2, bool A_3)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_2, false);
					return this.FqbmJmQfEPSUgUortHAokpXfADDB(A_1, num, A_3);
				}

				// Token: 0x06001140 RID: 4416 RVA: 0x0001E42A File Offset: 0x0001C62A
				private IEnumerable<ActionElementMap> bUtRMYQtLjQIgNsNcTqvmsIqUsnm(ControllerType A_1, int A_2, bool A_3)
				{
					if (A_2 < 0)
					{
						yield break;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num;
					for (int i = 0; i < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i = num + 1)
					{
						IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
						for (int j = 0; j < list.Count; j = num + 1)
						{
							if ((!A_3 || list[j].enabled) && list[j].ContainsAction(A_2))
							{
								foreach (ActionElementMap actionElementMap in list[j].ButtonMapsWithAction(A_2, A_3))
								{
									yield return actionElementMap;
								}
								IEnumerator<ActionElementMap> enumerator = null;
							}
							num = j;
						}
						list = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001141 RID: 4417 RVA: 0x00069CF0 File Offset: 0x00067EF0
				private IEnumerable<ActionElementMap> bUtRMYQtLjQIgNsNcTqvmsIqUsnm(ControllerType A_1, string A_2, bool A_3)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_2, false);
					return this.bUtRMYQtLjQIgNsNcTqvmsIqUsnm(A_1, num, A_3);
				}

				// Token: 0x06001142 RID: 4418 RVA: 0x00069D14 File Offset: 0x00067F14
				private ActionElementMap XmtafAFXNOaBuocnxbDesAgXHBvY(ControllerType A_1, int A_2, bool A_3)
				{
					if (A_2 < 0)
					{
						return null;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					for (int i = 0; i < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
						for (int j = 0; j < list.Count; j++)
						{
							if (!(list[j] is ControllerMapWithAxes))
							{
								return null;
							}
							if ((!A_3 || list[j].enabled) && list[j].ContainsAction(A_2))
							{
								ActionElementMap firstAxisMapWithAction = (list[j] as ControllerMapWithAxes).GetFirstAxisMapWithAction(A_2, A_3);
								if (firstAxisMapWithAction != null)
								{
									return firstAxisMapWithAction;
								}
							}
						}
					}
					return null;
				}

				// Token: 0x06001143 RID: 4419 RVA: 0x00069DBC File Offset: 0x00067FBC
				private ActionElementMap XmtafAFXNOaBuocnxbDesAgXHBvY(ControllerType A_1, string A_2, bool A_3)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_2, false);
					return this.XmtafAFXNOaBuocnxbDesAgXHBvY(A_1, num, A_3);
				}

				// Token: 0x06001144 RID: 4420 RVA: 0x0001E44F File Offset: 0x0001C64F
				private IEnumerable<ActionElementMap> wVCCaohTdkczvIllEkdWKVEMLCUe(ControllerType A_1, int A_2, bool A_3)
				{
					if (A_2 < 0)
					{
						yield break;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num;
					for (int i = 0; i < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i = num + 1)
					{
						IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
						for (int j = 0; j < list.Count; j = num + 1)
						{
							if (!(list[j] is ControllerMapWithAxes))
							{
								yield break;
							}
							if ((!A_3 || list[j].enabled) && list[j].ContainsAction(A_2))
							{
								foreach (ActionElementMap actionElementMap in (list[j] as ControllerMapWithAxes).AxisMapsWithAction(A_2, A_3))
								{
									yield return actionElementMap;
								}
								IEnumerator<ActionElementMap> enumerator = null;
							}
							num = j;
						}
						list = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001145 RID: 4421 RVA: 0x00069DE0 File Offset: 0x00067FE0
				private IEnumerable<ActionElementMap> wVCCaohTdkczvIllEkdWKVEMLCUe(ControllerType A_1, string A_2, bool A_3)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_2, false);
					return this.wVCCaohTdkczvIllEkdWKVEMLCUe(A_1, num, A_3);
				}

				// Token: 0x06001146 RID: 4422 RVA: 0x00069E04 File Offset: 0x00068004
				private ActionElementMap RUDEzdfpQPpKtwAjtMJPjTyptxBBA(ControllerType A_1, int A_2, bool A_3)
				{
					if (A_2 < 0)
					{
						return null;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					for (int i = 0; i < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
						for (int j = 0; j < list.Count; j++)
						{
							if ((!A_3 || list[j].enabled) && list[j].ContainsAction(A_2))
							{
								ActionElementMap firstElementMapWithAction = list[j].GetFirstElementMapWithAction(A_2, A_3);
								if (firstElementMapWithAction != null)
								{
									return firstElementMapWithAction;
								}
							}
						}
					}
					return null;
				}

				// Token: 0x06001147 RID: 4423 RVA: 0x00069E98 File Offset: 0x00068098
				private ActionElementMap RUDEzdfpQPpKtwAjtMJPjTyptxBBA(ControllerType A_1, string A_2, bool A_3)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_2, false);
					return this.RUDEzdfpQPpKtwAjtMJPjTyptxBBA(A_1, num, A_3);
				}

				// Token: 0x06001148 RID: 4424 RVA: 0x0001E474 File Offset: 0x0001C674
				private IEnumerable<ActionElementMap> yjBivijPoLhcJSOVwLFlCujKFaJC(ControllerType A_1, int A_2, bool A_3)
				{
					if (A_2 < 0)
					{
						yield break;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num;
					for (int i = 0; i < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i = num + 1)
					{
						IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
						for (int j = 0; j < list.Count; j = num + 1)
						{
							if ((!A_3 || list[j].enabled) && list[j].ContainsAction(A_2))
							{
								foreach (ActionElementMap actionElementMap in list[j].ElementMapsWithAction(A_2, A_3))
								{
									yield return actionElementMap;
								}
								IEnumerator<ActionElementMap> enumerator = null;
							}
							num = j;
						}
						list = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001149 RID: 4425 RVA: 0x00069EBC File Offset: 0x000680BC
				private IEnumerable<ActionElementMap> yjBivijPoLhcJSOVwLFlCujKFaJC(ControllerType A_1, string A_2, bool A_3)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_2, false);
					return this.yjBivijPoLhcJSOVwLFlCujKFaJC(A_1, num, A_3);
				}

				// Token: 0x0600114A RID: 4426 RVA: 0x00069EE0 File Offset: 0x000680E0
				private int OMCGHTyAEtExLxjvCRgxrpPCbCYb(int A_1, bool A_2, List<ActionElementMap> A_3, bool A_4)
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
					int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i);
						int num2 = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < num2; j++)
						{
							KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo;
							int num3 = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
							for (int k = 0; k < num3; k++)
							{
								ControllerMap controllerMap = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(k);
								if ((!A_2 || controllerMap.enabled) && controllerMap.ContainsAction(A_1))
								{
									num += controllerMap.OMCGHTyAEtExLxjvCRgxrpPCbCYb(A_1, A_2, A_3, true);
								}
							}
						}
					}
					return num;
				}

				// Token: 0x0600114B RID: 4427 RVA: 0x00069FB4 File Offset: 0x000681B4
				private int KPoCgLAFnmMIyIzpgXyDcLFKptiWB(int A_1, bool A_2, List<ActionElementMap> A_3, bool A_4)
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
					int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i);
						int num2 = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < num2; j++)
						{
							KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo;
							int num3 = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
							for (int k = 0; k < num3; k++)
							{
								ControllerMapWithAxes controllerMapWithAxes = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(k) as ControllerMapWithAxes;
								if (controllerMapWithAxes != null && (!A_2 || controllerMapWithAxes.enabled) && controllerMapWithAxes.ContainsAction(A_1))
								{
									num += controllerMapWithAxes.KPoCgLAFnmMIyIzpgXyDcLFKptiWB(A_1, A_2, A_3, true);
								}
							}
						}
					}
					return num;
				}

				// Token: 0x0600114C RID: 4428 RVA: 0x0006A094 File Offset: 0x00068294
				private int nDgYqhAMSneaPKKYlPYvjxsDhLvr(int A_1, bool A_2, List<ActionElementMap> A_3, bool A_4)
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
					int wgnAONpkIEXkoTKPvuHuqNIPoOEL = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.tPGZiZUoqFVehDVjwvSVKPCJRKGo(i);
						int num2 = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						for (int j = 0; j < num2; j++)
						{
							KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(j).ZbipOggctlfwHxEWpCkGjWzOEMLo;
							int num3 = kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
							for (int k = 0; k < num3; k++)
							{
								ControllerMap controllerMap = kbwfhSEpYUYUWYJwQsSuhowhVJae.kjhvcpGBufIWOTrGucVztSzKqpxp(k);
								if ((!A_2 || controllerMap.enabled) && controllerMap.ContainsAction(A_1))
								{
									num += controllerMap.nDgYqhAMSneaPKKYlPYvjxsDhLvr(A_1, A_2, A_3, true);
								}
							}
						}
					}
					return num;
				}

				// Token: 0x0600114D RID: 4429 RVA: 0x0006A168 File Offset: 0x00068368
				private int hFeguDTtOCvxQxlRYuvXHLhiTcfW(ControllerType A_1, int A_2, bool A_3, List<ActionElementMap> A_4, bool A_5)
				{
					if (A_4 == null)
					{
						throw new ArgumentNullException("results");
					}
					if (!A_5)
					{
						A_4.Clear();
					}
					if (A_2 < 0)
					{
						return 0;
					}
					int num = 0;
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					for (int i = 0; i < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
						for (int j = 0; j < list.Count; j++)
						{
							if ((!A_3 || list[j].enabled) && list[j].ContainsAction(A_2))
							{
								num += list[j].OMCGHTyAEtExLxjvCRgxrpPCbCYb(A_2, A_3, A_4, true);
							}
						}
					}
					return num;
				}

				// Token: 0x0600114E RID: 4430 RVA: 0x0006A21C File Offset: 0x0006841C
				private int hFeguDTtOCvxQxlRYuvXHLhiTcfW(ControllerType A_1, string A_2, bool A_3, List<ActionElementMap> A_4, bool A_5)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_2, false);
					return this.hFeguDTtOCvxQxlRYuvXHLhiTcfW(A_1, num, A_3, A_4, A_5);
				}

				// Token: 0x0600114F RID: 4431 RVA: 0x0006A244 File Offset: 0x00068444
				private int AajzLscqAHGahBCjrJpjDYeqArKc(ControllerType A_1, int A_2, bool A_3, List<ActionElementMap> A_4, bool A_5)
				{
					if (A_4 == null)
					{
						throw new ArgumentNullException("results");
					}
					if (!A_5)
					{
						A_4.Clear();
					}
					if (A_2 < 0)
					{
						return 0;
					}
					int num = 0;
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					for (int i = 0; i < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
						for (int j = 0; j < list.Count; j++)
						{
							if (!(list[j] is ControllerMapWithAxes))
							{
								return A_4.Count;
							}
							if ((!A_3 || list[j].enabled) && list[j].ContainsAction(A_2))
							{
								num += (list[j] as ControllerMapWithAxes).KPoCgLAFnmMIyIzpgXyDcLFKptiWB(A_2, A_3, A_4, true);
							}
						}
					}
					return num;
				}

				// Token: 0x06001150 RID: 4432 RVA: 0x0006A314 File Offset: 0x00068514
				private int AajzLscqAHGahBCjrJpjDYeqArKc(ControllerType A_1, string A_2, bool A_3, List<ActionElementMap> A_4, bool A_5)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_2, false);
					return this.AajzLscqAHGahBCjrJpjDYeqArKc(A_1, num, A_3, A_4, A_5);
				}

				// Token: 0x06001151 RID: 4433 RVA: 0x0006A33C File Offset: 0x0006853C
				private int QKuSrvNmuFViuQxmeHVbhhLPLlAU(ControllerType A_1, int A_2, bool A_3, List<ActionElementMap> A_4, bool A_5)
				{
					if (A_4 == null)
					{
						throw new ArgumentNullException("results");
					}
					if (!A_5)
					{
						A_4.Clear();
					}
					if (A_2 < 0)
					{
						return 0;
					}
					int num = 0;
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					for (int i = 0; i < iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL; i++)
					{
						IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
						for (int j = 0; j < list.Count; j++)
						{
							if ((!A_3 || list[j].enabled) && list[j].ContainsAction(A_2))
							{
								num += list[j].nDgYqhAMSneaPKKYlPYvjxsDhLvr(A_2, A_3, A_4, true);
							}
						}
					}
					return num;
				}

				// Token: 0x06001152 RID: 4434 RVA: 0x0006A3F0 File Offset: 0x000685F0
				private int QKuSrvNmuFViuQxmeHVbhhLPLlAU(ControllerType A_1, string A_2, bool A_3, List<ActionElementMap> A_4, bool A_5)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_2, false);
					return this.QKuSrvNmuFViuQxmeHVbhhLPLlAU(A_1, num, A_3, A_4, A_5);
				}

				// Token: 0x06001153 RID: 4435 RVA: 0x0006A418 File Offset: 0x00068618
				private ActionElementMap FqbmJmQfEPSUgUortHAokpXfADDB(ControllerType A_1, int A_2, int A_3, bool A_4)
				{
					if (A_3 < 0)
					{
						return null;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return null;
					}
					IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
					for (int i = 0; i < list.Count; i++)
					{
						if ((!A_4 || list[i].enabled) && list[i].ContainsAction(A_3))
						{
							ActionElementMap firstButtonMapWithAction = list[i].GetFirstButtonMapWithAction(A_3, A_4);
							if (firstButtonMapWithAction != null)
							{
								return firstButtonMapWithAction;
							}
						}
					}
					return null;
				}

				// Token: 0x06001154 RID: 4436 RVA: 0x0006A4A8 File Offset: 0x000686A8
				private ActionElementMap FqbmJmQfEPSUgUortHAokpXfADDB(ControllerType A_1, int A_2, string A_3, bool A_4)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_3, false);
					return this.FqbmJmQfEPSUgUortHAokpXfADDB(A_1, A_2, num, A_4);
				}

				// Token: 0x06001155 RID: 4437 RVA: 0x0001E499 File Offset: 0x0001C699
				private IEnumerable<ActionElementMap> bUtRMYQtLjQIgNsNcTqvmsIqUsnm(ControllerType A_1, int A_2, int A_3, bool A_4)
				{
					if (A_3 < 0)
					{
						yield break;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						yield break;
					}
					IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
					int num2;
					for (int i = 0; i < list.Count; i = num2 + 1)
					{
						if ((!A_4 || list[i].enabled) && list[i].ContainsAction(A_3))
						{
							foreach (ActionElementMap actionElementMap in list[i].ButtonMapsWithAction(A_3, A_4))
							{
								yield return actionElementMap;
							}
							IEnumerator<ActionElementMap> enumerator = null;
						}
						num2 = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001156 RID: 4438 RVA: 0x0006A4D0 File Offset: 0x000686D0
				private IEnumerable<ActionElementMap> bUtRMYQtLjQIgNsNcTqvmsIqUsnm(ControllerType A_1, int A_2, string A_3, bool A_4)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_3, false);
					return this.bUtRMYQtLjQIgNsNcTqvmsIqUsnm(A_1, A_2, num, A_4);
				}

				// Token: 0x06001157 RID: 4439 RVA: 0x0006A4F8 File Offset: 0x000686F8
				private ActionElementMap XmtafAFXNOaBuocnxbDesAgXHBvY(ControllerType A_1, int A_2, int A_3, bool A_4)
				{
					if (A_3 < 0)
					{
						return null;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return null;
					}
					IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
					for (int i = 0; i < list.Count; i++)
					{
						if (!(list[i] is ControllerMapWithAxes))
						{
							return null;
						}
						if ((!A_4 || list[i].enabled) && list[i].ContainsAction(A_3))
						{
							ActionElementMap firstAxisMapWithAction = (list[i] as ControllerMapWithAxes).GetFirstAxisMapWithAction(A_3, A_4);
							if (firstAxisMapWithAction != null)
							{
								return firstAxisMapWithAction;
							}
						}
					}
					return null;
				}

				// Token: 0x06001158 RID: 4440 RVA: 0x0006A5A0 File Offset: 0x000687A0
				private ActionElementMap XmtafAFXNOaBuocnxbDesAgXHBvY(ControllerType A_1, int A_2, string A_3, bool A_4)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_3, false);
					return this.XmtafAFXNOaBuocnxbDesAgXHBvY(A_1, A_2, num, A_4);
				}

				// Token: 0x06001159 RID: 4441 RVA: 0x0001E4C6 File Offset: 0x0001C6C6
				private IEnumerable<ActionElementMap> wVCCaohTdkczvIllEkdWKVEMLCUe(ControllerType A_1, int A_2, int A_3, bool A_4)
				{
					if (A_3 < 0)
					{
						yield break;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						yield break;
					}
					IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
					int num2;
					for (int i = 0; i < list.Count; i = num2 + 1)
					{
						if (!(list[i] is ControllerMapWithAxes))
						{
							yield break;
						}
						if ((!A_4 || list[i].enabled) && list[i].ContainsAction(A_3))
						{
							foreach (ActionElementMap actionElementMap in (list[i] as ControllerMapWithAxes).AxisMapsWithAction(A_3, A_4))
							{
								yield return actionElementMap;
							}
							IEnumerator<ActionElementMap> enumerator = null;
						}
						num2 = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x0600115A RID: 4442 RVA: 0x0006A5C8 File Offset: 0x000687C8
				private IEnumerable<ActionElementMap> wVCCaohTdkczvIllEkdWKVEMLCUe(ControllerType A_1, int A_2, string A_3, bool A_4)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_3, false);
					return this.wVCCaohTdkczvIllEkdWKVEMLCUe(A_1, A_2, num, A_4);
				}

				// Token: 0x0600115B RID: 4443 RVA: 0x0006A5F0 File Offset: 0x000687F0
				private ActionElementMap RUDEzdfpQPpKtwAjtMJPjTyptxBBA(ControllerType A_1, int A_2, int A_3, bool A_4)
				{
					if (A_3 < 0)
					{
						return null;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return null;
					}
					IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
					for (int i = 0; i < list.Count; i++)
					{
						if ((!A_4 || list[i].enabled) && list[i].ContainsAction(A_3))
						{
							ActionElementMap firstElementMapWithAction = list[i].GetFirstElementMapWithAction(A_3, A_4);
							if (firstElementMapWithAction != null)
							{
								return firstElementMapWithAction;
							}
						}
					}
					return null;
				}

				// Token: 0x0600115C RID: 4444 RVA: 0x0006A680 File Offset: 0x00068880
				private ActionElementMap RUDEzdfpQPpKtwAjtMJPjTyptxBBA(ControllerType A_1, int A_2, string A_3, bool A_4)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_3, false);
					return this.RUDEzdfpQPpKtwAjtMJPjTyptxBBA(A_1, A_2, num, A_4);
				}

				// Token: 0x0600115D RID: 4445 RVA: 0x0001E4F3 File Offset: 0x0001C6F3
				private IEnumerable<ActionElementMap> yjBivijPoLhcJSOVwLFlCujKFaJC(ControllerType A_1, int A_2, int A_3, bool A_4)
				{
					if (A_3 < 0)
					{
						yield break;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						yield break;
					}
					IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
					int num2;
					for (int i = 0; i < list.Count; i = num2 + 1)
					{
						if ((!A_4 || list[i].enabled) && list[i].ContainsAction(A_3))
						{
							foreach (ActionElementMap actionElementMap in list[i].ElementMapsWithAction(A_3, A_4))
							{
								yield return actionElementMap;
							}
							IEnumerator<ActionElementMap> enumerator = null;
						}
						num2 = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x0600115E RID: 4446 RVA: 0x0006A6A8 File Offset: 0x000688A8
				private IEnumerable<ActionElementMap> yjBivijPoLhcJSOVwLFlCujKFaJC(ControllerType A_1, int A_2, string A_3, bool A_4)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_3, false);
					return this.yjBivijPoLhcJSOVwLFlCujKFaJC(A_1, A_2, num, A_4);
				}

				// Token: 0x0600115F RID: 4447 RVA: 0x0006A6D0 File Offset: 0x000688D0
				private int hFeguDTtOCvxQxlRYuvXHLhiTcfW(ControllerType A_1, int A_2, int A_3, bool A_4, List<ActionElementMap> A_5, bool A_6)
				{
					if (A_5 == null)
					{
						throw new ArgumentNullException("results");
					}
					if (!A_6)
					{
						A_5.Clear();
					}
					if (A_3 < 0)
					{
						return 0;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return 0;
					}
					int num2 = 0;
					IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
					for (int i = 0; i < list.Count; i++)
					{
						ControllerMap controllerMap = list[i];
						if ((!A_4 || controllerMap.enabled) && controllerMap.ContainsAction(A_3))
						{
							num2 += controllerMap.OMCGHTyAEtExLxjvCRgxrpPCbCYb(A_3, A_4, A_5, true);
						}
					}
					return num2;
				}

				// Token: 0x06001160 RID: 4448 RVA: 0x0006A778 File Offset: 0x00068978
				private int hFeguDTtOCvxQxlRYuvXHLhiTcfW(ControllerType A_1, int A_2, string A_3, bool A_4, List<ActionElementMap> A_5, bool A_6)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_3, false);
					return this.hFeguDTtOCvxQxlRYuvXHLhiTcfW(A_1, A_2, num, A_4, A_5, A_6);
				}

				// Token: 0x06001161 RID: 4449 RVA: 0x0006A7A4 File Offset: 0x000689A4
				private int AajzLscqAHGahBCjrJpjDYeqArKc(ControllerType A_1, int A_2, int A_3, bool A_4, List<ActionElementMap> A_5, bool A_6)
				{
					if (A_5 == null)
					{
						throw new ArgumentNullException("results");
					}
					if (!A_6)
					{
						A_5.Clear();
					}
					if (A_3 < 0)
					{
						return 0;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return 0;
					}
					int num2 = 0;
					IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
					for (int i = 0; i < list.Count; i++)
					{
						ControllerMapWithAxes controllerMapWithAxes = list[i] as ControllerMapWithAxes;
						if (list == null)
						{
							return num2;
						}
						if ((!A_4 || controllerMapWithAxes.enabled) && controllerMapWithAxes.ContainsAction(A_3))
						{
							num2 += controllerMapWithAxes.KPoCgLAFnmMIyIzpgXyDcLFKptiWB(A_3, A_4, A_5, true);
						}
					}
					return num2;
				}

				// Token: 0x06001162 RID: 4450 RVA: 0x0006A858 File Offset: 0x00068A58
				private int AajzLscqAHGahBCjrJpjDYeqArKc(ControllerType A_1, int A_2, string A_3, bool A_4, List<ActionElementMap> A_5, bool A_6)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_3, false);
					return this.AajzLscqAHGahBCjrJpjDYeqArKc(A_1, A_2, num, A_4, A_5, A_6);
				}

				// Token: 0x06001163 RID: 4451 RVA: 0x0006A884 File Offset: 0x00068A84
				private int QKuSrvNmuFViuQxmeHVbhhLPLlAU(ControllerType A_1, int A_2, int A_3, bool A_4, List<ActionElementMap> A_5, bool A_6)
				{
					if (A_5 == null)
					{
						throw new ArgumentNullException("results");
					}
					if (!A_6)
					{
						A_5.Clear();
					}
					if (A_3 < 0)
					{
						return 0;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(A_1);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2);
					if (num < 0)
					{
						return 0;
					}
					int num2 = 0;
					IList<ControllerMap> list = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(num).ZbipOggctlfwHxEWpCkGjWzOEMLo.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
					for (int i = 0; i < list.Count; i++)
					{
						if ((!A_4 || list[i].enabled) && list[i].ContainsAction(A_3))
						{
							num2 += list[i].nDgYqhAMSneaPKKYlPYvjxsDhLvr(A_3, A_4, A_5, true);
						}
					}
					return num2;
				}

				// Token: 0x06001164 RID: 4452 RVA: 0x0006A934 File Offset: 0x00068B34
				private int QKuSrvNmuFViuQxmeHVbhhLPLlAU(ControllerType A_1, int A_2, string A_3, bool A_4, List<ActionElementMap> A_5, bool A_6)
				{
					int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_3, false);
					return this.QKuSrvNmuFViuQxmeHVbhhLPLlAU(A_1, A_2, num, A_4, A_5, A_6);
				}

				// Token: 0x06001165 RID: 4453 RVA: 0x0006A960 File Offset: 0x00068B60
				private ActionElementMap XiIaNFXLuWCPuWgcTKVWqbuTgWuN(IControllerElementTarget A_1, bool A_2, int A_3, bool A_4)
				{
					if (A_1 == null)
					{
						return null;
					}
					Controller controller = A_1.controller;
					if (controller == null)
					{
						return null;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controller.type);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					for (int i = 0; i < num; i++)
					{
						KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo;
						kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						IList<ControllerMap> list = kbwfhSEpYUYUWYJwQsSuhowhVJae.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
						int count = list.Count;
						for (int j = 0; j < count; j++)
						{
							ControllerMap controllerMap = list[j];
							if (!A_4 || controllerMap.enabled)
							{
								bool flag;
								ActionElementMap actionElementMap = controllerMap.XiIaNFXLuWCPuWgcTKVWqbuTgWuN(A_1, A_2, A_3, A_4, out flag);
								if (actionElementMap != null)
								{
									return actionElementMap;
								}
							}
						}
					}
					return null;
				}

				// Token: 0x06001166 RID: 4454 RVA: 0x0001E520 File Offset: 0x0001C720
				private IEnumerable<ActionElementMap> eXDKJrKnSKciCTWqDCEaELUqEaAuA(IControllerElementTarget A_1, bool A_2, int A_3, bool A_4)
				{
					if (A_1 == null)
					{
						yield break;
					}
					Controller controller = A_1.controller;
					if (controller == null)
					{
						yield break;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controller.type);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					int num2;
					for (int i = 0; i < num; i = num2 + 1)
					{
						KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo;
						kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						IList<ControllerMap> list = kbwfhSEpYUYUWYJwQsSuhowhVJae.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
						int count = list.Count;
						for (int j = 0; j < count; j = num2 + 1)
						{
							ControllerMap controllerMap = list[j];
							if (!A_4 || controllerMap.enabled)
							{
								using (TempListPool.TList<ActionElementMap> tlist = TempListPool.GetTList<ActionElementMap>())
								{
									List<ActionElementMap> list2 = tlist.list;
									bool flag;
									controllerMap.XphqCEMbOFbMrDeYgzmnDAFZglzb(A_1, A_2, A_3, A_4, list2, true, out flag);
									foreach (ActionElementMap actionElementMap in list2)
									{
										yield return actionElementMap;
									}
									List<ActionElementMap>.Enumerator enumerator = default(List<ActionElementMap>.Enumerator);
								}
								TempListPool.TList<ActionElementMap> tlist = null;
							}
							num2 = j;
						}
						list = null;
						num2 = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001167 RID: 4455 RVA: 0x0006AA0C File Offset: 0x00068C0C
				private int XphqCEMbOFbMrDeYgzmnDAFZglzb(IControllerElementTarget A_1, bool A_2, int A_3, bool A_4, List<ActionElementMap> A_5, bool A_6)
				{
					if (A_5 == null)
					{
						throw new ArgumentNullException("results");
					}
					if (!A_6)
					{
						A_5.Clear();
					}
					if (A_1 == null)
					{
						return 0;
					}
					Controller controller = A_1.controller;
					if (controller == null)
					{
						return 0;
					}
					Player.ControllerHelper.IQFmSQKbOBNeSBsHzBDKnbOzxlFB iqfmSQKbOBNeSBsHzBDKnbOzxlFB = this.qaphobdakVIaivvjFduTdrrmNmbFb.MjbgZKWTpUnBzKVcKKoUIAIhAITbA.xOidpaDhOofwHUoPlgMnaUrdPPkBc(controller.type);
					int num = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
					int num2 = 0;
					for (int i = 0; i < num; i++)
					{
						KbwfhSEpYUYUWYJwQsSuhowhVJae kbwfhSEpYUYUWYJwQsSuhowhVJae = iqfmSQKbOBNeSBsHzBDKnbOzxlFB.kjhvcpGBufIWOTrGucVztSzKqpxp(i).ZbipOggctlfwHxEWpCkGjWzOEMLo;
						kbwfhSEpYUYUWYJwQsSuhowhVJae.wgnAONpkIEXkoTKPvuHuqNIPoOEL;
						IList<ControllerMap> list = kbwfhSEpYUYUWYJwQsSuhowhVJae.pVRwNgwyeslcyZrsCtJYOXkdgqBw;
						int count = list.Count;
						for (int j = 0; j < count; j++)
						{
							ControllerMap controllerMap = list[j];
							if (!A_4 || controllerMap.enabled)
							{
								bool flag;
								num2 += controllerMap.XphqCEMbOFbMrDeYgzmnDAFZglzb(A_1, A_2, A_3, A_4, A_5, A_6, out flag);
							}
						}
					}
					return num2;
				}

				// Token: 0x04000989 RID: 2441
				private readonly bbMuRPYWjKCvjepVeNbEOzLQMFvp InBXiqwlGsJFOjgFjPAZKjdKiUWG;

				// Token: 0x0400098A RID: 2442
				private Player QoPzDigcAwRaeDvSAhRZwZAfJjYR;

				// Token: 0x0400098B RID: 2443
				private Player.ControllerHelper qaphobdakVIaivvjFduTdrrmNmbFb;

				// Token: 0x0400098C RID: 2444
				private readonly ControllerMapEnabler CLKGcVNAYgkoZScFBUOeHxjFVEJk;

				// Token: 0x0400098D RID: 2445
				private readonly ControllerMapLayoutManager gjJcUCmrjXDSprVSMYdFlfczKLUP;

				// Token: 0x0400098E RID: 2446
				private readonly int TJBlqEMqdAobgIXGnGqmmgxkkdye;
			}

			// Token: 0x0200017B RID: 379
			[Browsable(false)]
			[EditorBrowsable(1)]
			public sealed class PollingHelper : CodeHelper
			{
				// Token: 0x06001203 RID: 4611 RVA: 0x0001E9F5 File Offset: 0x0001CBF5
				internal PollingHelper(Player A_1, Player.ControllerHelper A_2)
				{
					this.TJBlqEMqdAobgIXGnGqmmgxkkdye = ReInput.id;
					this.QoPzDigcAwRaeDvSAhRZwZAfJjYR = A_1;
					this.qaphobdakVIaivvjFduTdrrmNmbFb = A_2;
				}

				// Token: 0x06001204 RID: 4612 RVA: 0x0006D3F4 File Offset: 0x0006B5F4
				public ControllerPollingInfo PollControllerForFirstElement(ControllerType controllerType, int controllerId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.nHxlmoQxnNjxsMoNgkoEfsXmAsyd();
					case ControllerType.Mouse:
						return this.PBCINsIPqQtssXCmcuybZrvAPNyg();
					case ControllerType.Joystick:
						return this.ZnHOqoyPDRubkohyTyrCcySmqBTM(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.AMRqtfxrHuclzjacJAsriVfmjpJHA(controllerId);
					}
				}

				// Token: 0x06001205 RID: 4613 RVA: 0x0006D45C File Offset: 0x0006B65C
				public ControllerPollingInfo PollControllerForFirstElementDown(ControllerType controllerType, int controllerId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.OPJgbUFkkIouOzbdxPPfcCpbVJCmc();
					case ControllerType.Mouse:
						return this.ErZGKgFCOMmBdEexukLDBtaVTMxx();
					case ControllerType.Joystick:
						return this.XgnAHagsKPcxNcMWgeILRMqKSlgWb(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.ecnrXobQcZhjURltUtxTOHkBSAEp(controllerId);
					}
				}

				// Token: 0x06001206 RID: 4614 RVA: 0x0006D4C4 File Offset: 0x0006B6C4
				public ControllerPollingInfo PollControllerForFirstButton(ControllerType controllerType, int controllerId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.nHxlmoQxnNjxsMoNgkoEfsXmAsyd();
					case ControllerType.Mouse:
						return this.UwfUVBjlDoCFdeeonfWEBmWoncSTA();
					case ControllerType.Joystick:
						return this.pIsdyniklyXirDwOlrDvPVMaZMUAA(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.fDGSzeCBVfUwzpfIbSFLoIDBZIrp(controllerId);
					}
				}

				// Token: 0x06001207 RID: 4615 RVA: 0x0006D52C File Offset: 0x0006B72C
				public ControllerPollingInfo PollControllerForFirstButtonDown(ControllerType controllerType, int controllerId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.OPJgbUFkkIouOzbdxPPfcCpbVJCmc();
					case ControllerType.Mouse:
						return this.qKhbeyWKFfhvdXuzvYgMFiZQjXTT();
					case ControllerType.Joystick:
						return this.lyrUddiGGMlPFKMhvLsmvatYbtUB(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.kSfWlNZhJVFNbYwIUPjJsCXBhdom(controllerId);
					}
				}

				// Token: 0x06001208 RID: 4616 RVA: 0x0006D594 File Offset: 0x0006B794
				public ControllerPollingInfo PollControllerForFirstAxis(ControllerType controllerType, int controllerId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					case ControllerType.Mouse:
						return this.OeFGxIzaWtsGZbDpTrlEnOiludjr();
					case ControllerType.Joystick:
						return this.YEPYtXQSjctpTZFOXtckcsHYGznb(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.WrDkwcqYmriCyxXsfRnCbFoaDjlCA(controllerId);
					}
				}

				// Token: 0x06001209 RID: 4617 RVA: 0x0006D5FC File Offset: 0x0006B7FC
				public IEnumerable<ControllerPollingInfo> PollControllerForAllElements(ControllerType controllerType, int controllerId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.QecAfrhOYgGApkTJjaxmqoywfyJfA();
					case ControllerType.Mouse:
						return this.nlxDkExvBWtxFDinLtWyEaiFWBGT();
					case ControllerType.Joystick:
						return this.jzllOuuYLmhFFOsCoHwTYxakWaZr(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.OyhNIGLNsVAAKMUuOayhjXxrIEvV(controllerId);
					}
				}

				// Token: 0x0600120A RID: 4618 RVA: 0x0006D664 File Offset: 0x0006B864
				public IEnumerable<ControllerPollingInfo> PollControllerForAllElementsDown(ControllerType controllerType, int controllerId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.aogLQeznpUryFSNZAUYxHlyOXGE();
					case ControllerType.Mouse:
						return this.dXvfjoDuVZriDgMBQPudZVHCzEdh();
					case ControllerType.Joystick:
						return this.rPudVilkDLGuvQiccXSibOggWizx(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.rHVfHvHgjShyXwsSZPcHDwWXOPBqA(controllerId);
					}
				}

				// Token: 0x0600120B RID: 4619 RVA: 0x0006D6CC File Offset: 0x0006B8CC
				public IEnumerable<ControllerPollingInfo> PollControllerForAllButtons(ControllerType controllerType, int controllerId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.QecAfrhOYgGApkTJjaxmqoywfyJfA();
					case ControllerType.Mouse:
						return this.YyLHhEpcwQEYZuAAxCgSLGbDlBjS();
					case ControllerType.Joystick:
						return this.RdQIrVhAUUkjBooNxTpKalkEMzZW(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.mOobaUaSRlaRaAlVdjobxlRgMzGTb(controllerId);
					}
				}

				// Token: 0x0600120C RID: 4620 RVA: 0x0006D734 File Offset: 0x0006B934
				public IEnumerable<ControllerPollingInfo> PollControllerForAllButtonsDown(ControllerType controllerType, int controllerId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.aogLQeznpUryFSNZAUYxHlyOXGE();
					case ControllerType.Mouse:
						return this.gUAKZyQYRCAegZlKyVTqyNLpvxMu();
					case ControllerType.Joystick:
						return this.cBiElPoeqnAEspyjASqGajMZaHyB(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.upcpOCqCDmTZPKbFgAGOcoRHxHpY(controllerId);
					}
				}

				// Token: 0x0600120D RID: 4621 RVA: 0x0006D79C File Offset: 0x0006B99C
				public IEnumerable<ControllerPollingInfo> PollControllerForAllAxes(ControllerType controllerType, int controllerId)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return new List<ControllerPollingInfo>();
					case ControllerType.Mouse:
						return this.abXCpEeyajkUatEIMRrWuyzifpdmA();
					case ControllerType.Joystick:
						return this.mEfIpajPDUzuZmVPBiKAGYAUsqYpA(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.ndFhPwQpWzgYvDsgAxbKwzTLVpSNA(controllerId);
					}
				}

				// Token: 0x0600120E RID: 4622 RVA: 0x0006D804 File Offset: 0x0006BA04
				public ControllerPollingInfo PollAllControllersOfTypeForFirstElement(ControllerType controllerType)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.nHxlmoQxnNjxsMoNgkoEfsXmAsyd();
					case ControllerType.Mouse:
						return this.PBCINsIPqQtssXCmcuybZrvAPNyg();
					case ControllerType.Joystick:
						return this.LZBAJogZmyDgBWjTgmIbUjAYwqmMA();
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.UEMWPwjYmDNCZdfzoQArLjuhpQrO();
					}
				}

				// Token: 0x0600120F RID: 4623 RVA: 0x0006D86C File Offset: 0x0006BA6C
				public ControllerPollingInfo PollAllControllersOfTypeForFirstButton(ControllerType controllerType)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.nHxlmoQxnNjxsMoNgkoEfsXmAsyd();
					case ControllerType.Mouse:
						return this.UwfUVBjlDoCFdeeonfWEBmWoncSTA();
					case ControllerType.Joystick:
						return this.ldeCLCAumvTJZIbCkjlhDelwnidCb();
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.PVohIUefETcHByNLWpMEQkfgNNCO();
					}
				}

				// Token: 0x06001210 RID: 4624 RVA: 0x0006D8D4 File Offset: 0x0006BAD4
				public ControllerPollingInfo PollAllControllersOfTypeForFirstButtonDown(ControllerType controllerType)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.OPJgbUFkkIouOzbdxPPfcCpbVJCmc();
					case ControllerType.Mouse:
						return this.qKhbeyWKFfhvdXuzvYgMFiZQjXTT();
					case ControllerType.Joystick:
						return this.xydHkvCQLOQKNyUIZrbQPvzDgtrS();
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.hgmeGgHqFUPEvkLowXVZJRSewbuLA();
					}
				}

				// Token: 0x06001211 RID: 4625 RVA: 0x0006D93C File Offset: 0x0006BB3C
				public ControllerPollingInfo PollAllControllersOfTypeForFirstAxis(ControllerType controllerType)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					case ControllerType.Mouse:
						return this.OeFGxIzaWtsGZbDpTrlEnOiludjr();
					case ControllerType.Joystick:
						return this.gKGUgEtTbHnrbAkHLJkRdwECmxcw();
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.ExepLqhmLJOuwohPGmkcNtIZruxk();
					}
				}

				// Token: 0x06001212 RID: 4626 RVA: 0x0006D9A4 File Offset: 0x0006BBA4
				public IEnumerable<ControllerPollingInfo> PollAllControllersOfTypeForAllElements(ControllerType controllerType)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.QecAfrhOYgGApkTJjaxmqoywfyJfA();
					case ControllerType.Mouse:
						return this.nlxDkExvBWtxFDinLtWyEaiFWBGT();
					case ControllerType.Joystick:
						return this.wLsPBjcLydDahGTazOLEERAdJLqNb();
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.LGSgdmJOjlkjuUIhqJlJlvefOAwHA();
					}
				}

				// Token: 0x06001213 RID: 4627 RVA: 0x0006DA0C File Offset: 0x0006BC0C
				public IEnumerable<ControllerPollingInfo> PollAllControllersOfTypeForAllElementsDown(ControllerType controllerType)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.aogLQeznpUryFSNZAUYxHlyOXGE();
					case ControllerType.Mouse:
						return this.dXvfjoDuVZriDgMBQPudZVHCzEdh();
					case ControllerType.Joystick:
						return this.XxVgnOtCcukjDiCjRvTmaappHJgW();
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.bJnqPtrOqJjWDMswNJeWOyZUhqFX();
					}
				}

				// Token: 0x06001214 RID: 4628 RVA: 0x0006DA74 File Offset: 0x0006BC74
				public IEnumerable<ControllerPollingInfo> PollAllControllersOfTypeForAllButtons(ControllerType controllerType)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.QecAfrhOYgGApkTJjaxmqoywfyJfA();
					case ControllerType.Mouse:
						return this.YyLHhEpcwQEYZuAAxCgSLGbDlBjS();
					case ControllerType.Joystick:
						return this.nFTxWIpWBEiyBYgNxQbXPjPMGqxiA();
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.gJNPHeLHRqaZDPKIyKoaxlCYqalN();
					}
				}

				// Token: 0x06001215 RID: 4629 RVA: 0x0006DADC File Offset: 0x0006BCDC
				public IEnumerable<ControllerPollingInfo> PollAllControllersOfTypeForAllButtonsDown(ControllerType controllerType)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.aogLQeznpUryFSNZAUYxHlyOXGE();
					case ControllerType.Mouse:
						return this.gUAKZyQYRCAegZlKyVTqyNLpvxMu();
					case ControllerType.Joystick:
						return this.WELznciLQSMblVrxDhqJLFgGyEcJ();
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.AJDtwVckJiKnjjaPaLvaWoCssEuR();
					}
				}

				// Token: 0x06001216 RID: 4630 RVA: 0x0006DB44 File Offset: 0x0006BD44
				public IEnumerable<ControllerPollingInfo> PollAllControllersOfTypeForAllAxes(ControllerType controllerType)
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return new List<ControllerPollingInfo>();
					case ControllerType.Mouse:
						return this.abXCpEeyajkUatEIMRrWuyzifpdmA();
					case ControllerType.Joystick:
						return this.kHhNjvQeqEWRaNcrKuhDolnRdauF();
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.IWGQAxGINjHAncfwJYlKspNOrtzhA();
					}
				}

				// Token: 0x06001217 RID: 4631 RVA: 0x0006DBAC File Offset: 0x0006BDAC
				private ControllerPollingInfo ZnHOqoyPDRubkohyTyrCcySmqBTM(int A_1)
				{
					if (A_1 < 0)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					Joystick joystick = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (joystick == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					ControllerPollingInfo controllerPollingInfo = joystick.PollForFirstElement();
					if (controllerPollingInfo.success)
					{
						controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
					}
					return controllerPollingInfo;
				}

				// Token: 0x06001218 RID: 4632 RVA: 0x0006DC04 File Offset: 0x0006BE04
				private ControllerPollingInfo XgnAHagsKPcxNcMWgeILRMqKSlgWb(int A_1)
				{
					if (A_1 < 0)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					Joystick joystick = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (joystick == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					ControllerPollingInfo controllerPollingInfo = joystick.PollForFirstElementDown();
					if (controllerPollingInfo.success)
					{
						controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
					}
					return controllerPollingInfo;
				}

				// Token: 0x06001219 RID: 4633 RVA: 0x0006DC5C File Offset: 0x0006BE5C
				private ControllerPollingInfo pIsdyniklyXirDwOlrDvPVMaZMUAA(int A_1)
				{
					if (A_1 < 0)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					Joystick joystick = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (joystick == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					ControllerPollingInfo controllerPollingInfo = joystick.PollForFirstButton();
					if (controllerPollingInfo.success)
					{
						controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
					}
					return controllerPollingInfo;
				}

				// Token: 0x0600121A RID: 4634 RVA: 0x0006DCB4 File Offset: 0x0006BEB4
				private ControllerPollingInfo lyrUddiGGMlPFKMhvLsmvatYbtUB(int A_1)
				{
					if (A_1 < 0)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					Joystick joystick = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (joystick == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					ControllerPollingInfo controllerPollingInfo = joystick.PollForFirstButtonDown();
					if (controllerPollingInfo.success)
					{
						controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
					}
					return controllerPollingInfo;
				}

				// Token: 0x0600121B RID: 4635 RVA: 0x0006DD0C File Offset: 0x0006BF0C
				private ControllerPollingInfo YEPYtXQSjctpTZFOXtckcsHYGznb(int A_1)
				{
					if (A_1 < 0)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					Joystick joystick = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (joystick == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					ControllerPollingInfo controllerPollingInfo = joystick.PollForFirstAxis();
					if (controllerPollingInfo.success)
					{
						controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
					}
					return controllerPollingInfo;
				}

				// Token: 0x0600121C RID: 4636 RVA: 0x0001EA16 File Offset: 0x0001CC16
				private IEnumerable<ControllerPollingInfo> jzllOuuYLmhFFOsCoHwTYxakWaZr(int A_1)
				{
					if (A_1 < 0)
					{
						yield break;
					}
					Joystick joystick = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (joystick == null)
					{
						yield break;
					}
					foreach (ControllerPollingInfo controllerPollingInfo in joystick.PollForAllElements())
					{
						yield return new ControllerPollingInfo(controllerPollingInfo)
						{
							playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
						};
					}
					IEnumerator<ControllerPollingInfo> enumerator = null;
					yield break;
					yield break;
				}

				// Token: 0x0600121D RID: 4637 RVA: 0x0001EA2D File Offset: 0x0001CC2D
				private IEnumerable<ControllerPollingInfo> rPudVilkDLGuvQiccXSibOggWizx(int A_1)
				{
					if (A_1 < 0)
					{
						yield break;
					}
					Joystick joystick = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (joystick == null)
					{
						yield break;
					}
					foreach (ControllerPollingInfo controllerPollingInfo in joystick.PollForAllElementsDown())
					{
						yield return new ControllerPollingInfo(controllerPollingInfo)
						{
							playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
						};
					}
					IEnumerator<ControllerPollingInfo> enumerator = null;
					yield break;
					yield break;
				}

				// Token: 0x0600121E RID: 4638 RVA: 0x0001EA44 File Offset: 0x0001CC44
				private IEnumerable<ControllerPollingInfo> RdQIrVhAUUkjBooNxTpKalkEMzZW(int A_1)
				{
					if (A_1 < 0)
					{
						yield break;
					}
					Joystick joystick = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (joystick == null)
					{
						yield break;
					}
					foreach (ControllerPollingInfo controllerPollingInfo in joystick.PollForAllButtons())
					{
						yield return new ControllerPollingInfo(controllerPollingInfo)
						{
							playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
						};
					}
					IEnumerator<ControllerPollingInfo> enumerator = null;
					yield break;
					yield break;
				}

				// Token: 0x0600121F RID: 4639 RVA: 0x0001EA5B File Offset: 0x0001CC5B
				private IEnumerable<ControllerPollingInfo> cBiElPoeqnAEspyjASqGajMZaHyB(int A_1)
				{
					if (A_1 < 0)
					{
						yield break;
					}
					Joystick joystick = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (joystick == null)
					{
						yield break;
					}
					foreach (ControllerPollingInfo controllerPollingInfo in joystick.PollForAllButtonsDown())
					{
						yield return new ControllerPollingInfo(controllerPollingInfo)
						{
							playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
						};
					}
					IEnumerator<ControllerPollingInfo> enumerator = null;
					yield break;
					yield break;
				}

				// Token: 0x06001220 RID: 4640 RVA: 0x0001EA72 File Offset: 0x0001CC72
				private IEnumerable<ControllerPollingInfo> mEfIpajPDUzuZmVPBiKAGYAUsqYpA(int A_1)
				{
					if (A_1 < 0)
					{
						yield break;
					}
					Joystick joystick = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (joystick == null)
					{
						yield break;
					}
					foreach (ControllerPollingInfo controllerPollingInfo in joystick.PollForAllAxes())
					{
						yield return new ControllerPollingInfo(controllerPollingInfo)
						{
							playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
						};
					}
					IEnumerator<ControllerPollingInfo> enumerator = null;
					yield break;
					yield break;
				}

				// Token: 0x06001221 RID: 4641 RVA: 0x0006DD64 File Offset: 0x0006BF64
				private ControllerPollingInfo LZBAJogZmyDgBWjTgmIbUjAYwqmMA()
				{
					IList<Joystick> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					for (int i = 0; i < count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstElement();
						if (controllerPollingInfo.success)
						{
							controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x06001222 RID: 4642 RVA: 0x0006DDC4 File Offset: 0x0006BFC4
				private ControllerPollingInfo TXVQUTTjhSbgYeFJiVXsTyWoAnxl()
				{
					IList<Joystick> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					for (int i = 0; i < count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstElementDown();
						if (controllerPollingInfo.success)
						{
							controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x06001223 RID: 4643 RVA: 0x0006DE24 File Offset: 0x0006C024
				private ControllerPollingInfo ldeCLCAumvTJZIbCkjlhDelwnidCb()
				{
					IList<Joystick> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					for (int i = 0; i < count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstButton();
						if (controllerPollingInfo.success)
						{
							controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x06001224 RID: 4644 RVA: 0x0006DE84 File Offset: 0x0006C084
				private ControllerPollingInfo xydHkvCQLOQKNyUIZrbQPvzDgtrS()
				{
					IList<Joystick> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					for (int i = 0; i < count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstButtonDown();
						if (controllerPollingInfo.success)
						{
							controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x06001225 RID: 4645 RVA: 0x0006DEE4 File Offset: 0x0006C0E4
				private ControllerPollingInfo gKGUgEtTbHnrbAkHLJkRdwECmxcw()
				{
					IList<Joystick> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					for (int i = 0; i < count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstAxis();
						if (controllerPollingInfo.success)
						{
							controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x06001226 RID: 4646 RVA: 0x0001EA89 File Offset: 0x0001CC89
				private IEnumerable<ControllerPollingInfo> wLsPBjcLydDahGTazOLEERAdJLqNb()
				{
					IList<Joystick> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					int num;
					for (int i = 0; i < count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllElements())
						{
							yield return new ControllerPollingInfo(controllerPollingInfo)
							{
								playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
							};
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001227 RID: 4647 RVA: 0x0001EA99 File Offset: 0x0001CC99
				private IEnumerable<ControllerPollingInfo> XxVgnOtCcukjDiCjRvTmaappHJgW()
				{
					IList<Joystick> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					int num;
					for (int i = 0; i < count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllElementsDown())
						{
							yield return new ControllerPollingInfo(controllerPollingInfo)
							{
								playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
							};
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001228 RID: 4648 RVA: 0x0001EAA9 File Offset: 0x0001CCA9
				private IEnumerable<ControllerPollingInfo> nFTxWIpWBEiyBYgNxQbXPjPMGqxiA()
				{
					IList<Joystick> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					int num;
					for (int i = 0; i < count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllButtons())
						{
							yield return new ControllerPollingInfo(controllerPollingInfo)
							{
								playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
							};
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001229 RID: 4649 RVA: 0x0001EAB9 File Offset: 0x0001CCB9
				private IEnumerable<ControllerPollingInfo> WELznciLQSMblVrxDhqJLFgGyEcJ()
				{
					IList<Joystick> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					int num;
					for (int i = 0; i < count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllButtonsDown())
						{
							yield return new ControllerPollingInfo(controllerPollingInfo)
							{
								playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
							};
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x0600122A RID: 4650 RVA: 0x0001EAC9 File Offset: 0x0001CCC9
				private IEnumerable<ControllerPollingInfo> kHhNjvQeqEWRaNcrKuhDolnRdauF()
				{
					IList<Joystick> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.PQEGQnDfmUModRBOEAiCBnoFYQXbA.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					int num;
					for (int i = 0; i < count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllAxes())
						{
							yield return new ControllerPollingInfo(controllerPollingInfo)
							{
								playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
							};
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x0600122B RID: 4651 RVA: 0x0001EAD9 File Offset: 0x0001CCD9
				private ControllerPollingInfo nHxlmoQxnNjxsMoNgkoEfsXmAsyd()
				{
					if (!this.qaphobdakVIaivvjFduTdrrmNmbFb.GzuXLZfWiihhSKVRcgEudfJMIlzp)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					return this.qaphobdakVIaivvjFduTdrrmNmbFb.Keyboard.PollForFirstKey();
				}

				// Token: 0x0600122C RID: 4652 RVA: 0x0001EAFE File Offset: 0x0001CCFE
				private ControllerPollingInfo OPJgbUFkkIouOzbdxPPfcCpbVJCmc()
				{
					if (!this.qaphobdakVIaivvjFduTdrrmNmbFb.GzuXLZfWiihhSKVRcgEudfJMIlzp)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					return this.qaphobdakVIaivvjFduTdrrmNmbFb.Keyboard.PollForFirstKeyDown();
				}

				// Token: 0x0600122D RID: 4653 RVA: 0x0001EB23 File Offset: 0x0001CD23
				private IEnumerable<ControllerPollingInfo> QecAfrhOYgGApkTJjaxmqoywfyJfA()
				{
					if (!this.qaphobdakVIaivvjFduTdrrmNmbFb.GzuXLZfWiihhSKVRcgEudfJMIlzp)
					{
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					return this.qaphobdakVIaivvjFduTdrrmNmbFb.Keyboard.PollForAllKeys();
				}

				// Token: 0x0600122E RID: 4654 RVA: 0x0001EB48 File Offset: 0x0001CD48
				private IEnumerable<ControllerPollingInfo> aogLQeznpUryFSNZAUYxHlyOXGE()
				{
					if (!this.qaphobdakVIaivvjFduTdrrmNmbFb.GzuXLZfWiihhSKVRcgEudfJMIlzp)
					{
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					return this.qaphobdakVIaivvjFduTdrrmNmbFb.Keyboard.PollForAllKeysDown();
				}

				// Token: 0x0600122F RID: 4655 RVA: 0x0001EB6D File Offset: 0x0001CD6D
				private ControllerPollingInfo PBCINsIPqQtssXCmcuybZrvAPNyg()
				{
					if (!this.qaphobdakVIaivvjFduTdrrmNmbFb.jkeULTpYOHLrCdgMUFJOhObJGXjbA)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					return this.qaphobdakVIaivvjFduTdrrmNmbFb.Mouse.PollForFirstElement();
				}

				// Token: 0x06001230 RID: 4656 RVA: 0x0001EB92 File Offset: 0x0001CD92
				private ControllerPollingInfo ErZGKgFCOMmBdEexukLDBtaVTMxx()
				{
					if (!this.qaphobdakVIaivvjFduTdrrmNmbFb.jkeULTpYOHLrCdgMUFJOhObJGXjbA)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					return this.qaphobdakVIaivvjFduTdrrmNmbFb.Mouse.PollForFirstElementDown();
				}

				// Token: 0x06001231 RID: 4657 RVA: 0x0001EBB7 File Offset: 0x0001CDB7
				private ControllerPollingInfo UwfUVBjlDoCFdeeonfWEBmWoncSTA()
				{
					if (!this.qaphobdakVIaivvjFduTdrrmNmbFb.jkeULTpYOHLrCdgMUFJOhObJGXjbA)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					return this.qaphobdakVIaivvjFduTdrrmNmbFb.Mouse.PollForFirstButton();
				}

				// Token: 0x06001232 RID: 4658 RVA: 0x0001EBDC File Offset: 0x0001CDDC
				private ControllerPollingInfo qKhbeyWKFfhvdXuzvYgMFiZQjXTT()
				{
					if (!this.qaphobdakVIaivvjFduTdrrmNmbFb.jkeULTpYOHLrCdgMUFJOhObJGXjbA)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					return this.qaphobdakVIaivvjFduTdrrmNmbFb.Mouse.PollForFirstButtonDown();
				}

				// Token: 0x06001233 RID: 4659 RVA: 0x0001EC01 File Offset: 0x0001CE01
				private ControllerPollingInfo OeFGxIzaWtsGZbDpTrlEnOiludjr()
				{
					if (!this.qaphobdakVIaivvjFduTdrrmNmbFb.jkeULTpYOHLrCdgMUFJOhObJGXjbA)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					return this.qaphobdakVIaivvjFduTdrrmNmbFb.Mouse.PollForFirstAxis();
				}

				// Token: 0x06001234 RID: 4660 RVA: 0x0001EC26 File Offset: 0x0001CE26
				private IEnumerable<ControllerPollingInfo> nlxDkExvBWtxFDinLtWyEaiFWBGT()
				{
					if (!this.qaphobdakVIaivvjFduTdrrmNmbFb.jkeULTpYOHLrCdgMUFJOhObJGXjbA)
					{
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					return this.qaphobdakVIaivvjFduTdrrmNmbFb.Mouse.PollForAllElements();
				}

				// Token: 0x06001235 RID: 4661 RVA: 0x0001EC4B File Offset: 0x0001CE4B
				private IEnumerable<ControllerPollingInfo> dXvfjoDuVZriDgMBQPudZVHCzEdh()
				{
					if (!this.qaphobdakVIaivvjFduTdrrmNmbFb.jkeULTpYOHLrCdgMUFJOhObJGXjbA)
					{
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					return this.qaphobdakVIaivvjFduTdrrmNmbFb.Mouse.PollForAllElementsDown();
				}

				// Token: 0x06001236 RID: 4662 RVA: 0x0001EC70 File Offset: 0x0001CE70
				private IEnumerable<ControllerPollingInfo> YyLHhEpcwQEYZuAAxCgSLGbDlBjS()
				{
					if (!this.qaphobdakVIaivvjFduTdrrmNmbFb.jkeULTpYOHLrCdgMUFJOhObJGXjbA)
					{
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					return this.qaphobdakVIaivvjFduTdrrmNmbFb.Mouse.PollForAllButtons();
				}

				// Token: 0x06001237 RID: 4663 RVA: 0x0001EC95 File Offset: 0x0001CE95
				private IEnumerable<ControllerPollingInfo> gUAKZyQYRCAegZlKyVTqyNLpvxMu()
				{
					if (!this.qaphobdakVIaivvjFduTdrrmNmbFb.jkeULTpYOHLrCdgMUFJOhObJGXjbA)
					{
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					return this.qaphobdakVIaivvjFduTdrrmNmbFb.Mouse.PollForAllButtonsDown();
				}

				// Token: 0x06001238 RID: 4664 RVA: 0x0001ECBA File Offset: 0x0001CEBA
				private IEnumerable<ControllerPollingInfo> abXCpEeyajkUatEIMRrWuyzifpdmA()
				{
					if (!this.qaphobdakVIaivvjFduTdrrmNmbFb.jkeULTpYOHLrCdgMUFJOhObJGXjbA)
					{
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					return this.qaphobdakVIaivvjFduTdrrmNmbFb.Mouse.PollForAllAxes();
				}

				// Token: 0x06001239 RID: 4665 RVA: 0x0006DF44 File Offset: 0x0006C144
				private ControllerPollingInfo AMRqtfxrHuclzjacJAsriVfmjpJHA(int A_1)
				{
					if (A_1 < 0)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					CustomController customController = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (customController == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					ControllerPollingInfo controllerPollingInfo = customController.PollForFirstElement();
					if (controllerPollingInfo.success)
					{
						controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
					}
					return controllerPollingInfo;
				}

				// Token: 0x0600123A RID: 4666 RVA: 0x0006DF9C File Offset: 0x0006C19C
				private ControllerPollingInfo ecnrXobQcZhjURltUtxTOHkBSAEp(int A_1)
				{
					if (A_1 < 0)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					CustomController customController = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (customController == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					ControllerPollingInfo controllerPollingInfo = customController.PollForFirstElementDown();
					if (controllerPollingInfo.success)
					{
						controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
					}
					return controllerPollingInfo;
				}

				// Token: 0x0600123B RID: 4667 RVA: 0x0006DFF4 File Offset: 0x0006C1F4
				private ControllerPollingInfo fDGSzeCBVfUwzpfIbSFLoIDBZIrp(int A_1)
				{
					if (A_1 < 0)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					CustomController customController = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (customController == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					ControllerPollingInfo controllerPollingInfo = customController.PollForFirstButton();
					if (controllerPollingInfo.success)
					{
						controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
					}
					return controllerPollingInfo;
				}

				// Token: 0x0600123C RID: 4668 RVA: 0x0006E04C File Offset: 0x0006C24C
				private ControllerPollingInfo kSfWlNZhJVFNbYwIUPjJsCXBhdom(int A_1)
				{
					if (A_1 < 0)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					CustomController customController = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (customController == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					ControllerPollingInfo controllerPollingInfo = customController.PollForFirstButtonDown();
					if (controllerPollingInfo.success)
					{
						controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
					}
					return controllerPollingInfo;
				}

				// Token: 0x0600123D RID: 4669 RVA: 0x0006E0A4 File Offset: 0x0006C2A4
				private ControllerPollingInfo WrDkwcqYmriCyxXsfRnCbFoaDjlCA(int A_1)
				{
					if (A_1 < 0)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					CustomController customController = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (customController == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					ControllerPollingInfo controllerPollingInfo = customController.PollForFirstAxis();
					if (controllerPollingInfo.success)
					{
						controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
					}
					return controllerPollingInfo;
				}

				// Token: 0x0600123E RID: 4670 RVA: 0x0001ECDF File Offset: 0x0001CEDF
				private IEnumerable<ControllerPollingInfo> OyhNIGLNsVAAKMUuOayhjXxrIEvV(int A_1)
				{
					if (A_1 < 0)
					{
						yield break;
					}
					CustomController customController = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (customController == null)
					{
						yield break;
					}
					foreach (ControllerPollingInfo controllerPollingInfo in customController.PollForAllElements())
					{
						yield return new ControllerPollingInfo(controllerPollingInfo)
						{
							playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
						};
					}
					IEnumerator<ControllerPollingInfo> enumerator = null;
					yield break;
					yield break;
				}

				// Token: 0x0600123F RID: 4671 RVA: 0x0001ECF6 File Offset: 0x0001CEF6
				private IEnumerable<ControllerPollingInfo> rHVfHvHgjShyXwsSZPcHDwWXOPBqA(int A_1)
				{
					if (A_1 < 0)
					{
						yield break;
					}
					CustomController customController = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (customController == null)
					{
						yield break;
					}
					foreach (ControllerPollingInfo controllerPollingInfo in customController.PollForAllElementsDown())
					{
						yield return new ControllerPollingInfo(controllerPollingInfo)
						{
							playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
						};
					}
					IEnumerator<ControllerPollingInfo> enumerator = null;
					yield break;
					yield break;
				}

				// Token: 0x06001240 RID: 4672 RVA: 0x0001ED0D File Offset: 0x0001CF0D
				private IEnumerable<ControllerPollingInfo> mOobaUaSRlaRaAlVdjobxlRgMzGTb(int A_1)
				{
					if (A_1 < 0)
					{
						yield break;
					}
					CustomController customController = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (customController == null)
					{
						yield break;
					}
					foreach (ControllerPollingInfo controllerPollingInfo in customController.PollForAllButtons())
					{
						yield return new ControllerPollingInfo(controllerPollingInfo)
						{
							playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
						};
					}
					IEnumerator<ControllerPollingInfo> enumerator = null;
					yield break;
					yield break;
				}

				// Token: 0x06001241 RID: 4673 RVA: 0x0001ED24 File Offset: 0x0001CF24
				private IEnumerable<ControllerPollingInfo> upcpOCqCDmTZPKbFgAGOcoRHxHpY(int A_1)
				{
					if (A_1 < 0)
					{
						yield break;
					}
					CustomController customController = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (customController == null)
					{
						yield break;
					}
					foreach (ControllerPollingInfo controllerPollingInfo in customController.PollForAllButtonsDown())
					{
						yield return new ControllerPollingInfo(controllerPollingInfo)
						{
							playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
						};
					}
					IEnumerator<ControllerPollingInfo> enumerator = null;
					yield break;
					yield break;
				}

				// Token: 0x06001242 RID: 4674 RVA: 0x0001ED3B File Offset: 0x0001CF3B
				private IEnumerable<ControllerPollingInfo> ndFhPwQpWzgYvDsgAxbKwzTLVpSNA(int A_1)
				{
					if (A_1 < 0)
					{
						yield break;
					}
					CustomController customController = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1);
					if (customController == null)
					{
						yield break;
					}
					foreach (ControllerPollingInfo controllerPollingInfo in customController.PollForAllAxes())
					{
						yield return new ControllerPollingInfo(controllerPollingInfo)
						{
							playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
						};
					}
					IEnumerator<ControllerPollingInfo> enumerator = null;
					yield break;
					yield break;
				}

				// Token: 0x06001243 RID: 4675 RVA: 0x0006E0FC File Offset: 0x0006C2FC
				private ControllerPollingInfo UEMWPwjYmDNCZdfzoQArLjuhpQrO()
				{
					IList<CustomController> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					for (int i = 0; i < count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstElement();
						if (controllerPollingInfo.success)
						{
							controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x06001244 RID: 4676 RVA: 0x0006E15C File Offset: 0x0006C35C
				private ControllerPollingInfo hcxGyGvDOLdxoaOayARvYgLprslpA()
				{
					IList<CustomController> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					for (int i = 0; i < count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstElementDown();
						if (controllerPollingInfo.success)
						{
							controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x06001245 RID: 4677 RVA: 0x0006E1BC File Offset: 0x0006C3BC
				private ControllerPollingInfo PVohIUefETcHByNLWpMEQkfgNNCO()
				{
					IList<CustomController> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					for (int i = 0; i < count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstButton();
						if (controllerPollingInfo.success)
						{
							controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x06001246 RID: 4678 RVA: 0x0006E21C File Offset: 0x0006C41C
				private ControllerPollingInfo hgmeGgHqFUPEvkLowXVZJRSewbuLA()
				{
					IList<CustomController> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					for (int i = 0; i < count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstButtonDown();
						if (controllerPollingInfo.success)
						{
							controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x06001247 RID: 4679 RVA: 0x0006E27C File Offset: 0x0006C47C
				private ControllerPollingInfo ExepLqhmLJOuwohPGmkcNtIZruxk()
				{
					IList<CustomController> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					for (int i = 0; i < count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstAxis();
						if (controllerPollingInfo.success)
						{
							controllerPollingInfo.playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x06001248 RID: 4680 RVA: 0x0001ED52 File Offset: 0x0001CF52
				private IEnumerable<ControllerPollingInfo> LGSgdmJOjlkjuUIhqJlJlvefOAwHA()
				{
					IList<CustomController> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					int num;
					for (int i = 0; i < count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllElements())
						{
							yield return new ControllerPollingInfo(controllerPollingInfo)
							{
								playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
							};
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001249 RID: 4681 RVA: 0x0001ED62 File Offset: 0x0001CF62
				private IEnumerable<ControllerPollingInfo> bJnqPtrOqJjWDMswNJeWOyZUhqFX()
				{
					IList<CustomController> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					int num;
					for (int i = 0; i < count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllElementsDown())
						{
							yield return new ControllerPollingInfo(controllerPollingInfo)
							{
								playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
							};
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x0600124A RID: 4682 RVA: 0x0001ED72 File Offset: 0x0001CF72
				private IEnumerable<ControllerPollingInfo> gJNPHeLHRqaZDPKIyKoaxlCYqalN()
				{
					IList<CustomController> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					int num;
					for (int i = 0; i < count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllButtons())
						{
							yield return new ControllerPollingInfo(controllerPollingInfo)
							{
								playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
							};
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x0600124B RID: 4683 RVA: 0x0001ED82 File Offset: 0x0001CF82
				private IEnumerable<ControllerPollingInfo> AJDtwVckJiKnjjaPaLvaWoCssEuR()
				{
					IList<CustomController> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					int num;
					for (int i = 0; i < count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllButtonsDown())
						{
							yield return new ControllerPollingInfo(controllerPollingInfo)
							{
								playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
							};
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x0600124C RID: 4684 RVA: 0x0001ED92 File Offset: 0x0001CF92
				private IEnumerable<ControllerPollingInfo> IWGQAxGINjHAncfwJYlKspNOrtzhA()
				{
					IList<CustomController> list = this.qaphobdakVIaivvjFduTdrrmNmbFb.ytYcitcurDDokHPGIrJBrudLJieF.RTfeXhWFTRbWRGnydjYCEjaPcnfB;
					int count = list.Count;
					int num;
					for (int i = 0; i < count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllAxes())
						{
							yield return new ControllerPollingInfo(controllerPollingInfo)
							{
								playerId = this.QoPzDigcAwRaeDvSAhRZwZAfJjYR.HmgGGbdglhzdnCdelKEWIQOfpoRbc
							};
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x04000A94 RID: 2708
				private readonly Player QoPzDigcAwRaeDvSAhRZwZAfJjYR;

				// Token: 0x04000A95 RID: 2709
				private readonly Player.ControllerHelper qaphobdakVIaivvjFduTdrrmNmbFb;

				// Token: 0x04000A96 RID: 2710
				private readonly int TJBlqEMqdAobgIXGnGqmmgxkkdye;
			}

			// Token: 0x02000190 RID: 400
			[CompilerGenerated]
			[Serializable]
			private sealed class VdZnmdUcuVAIiDPHChjwWejaqyAn
			{
				// Token: 0x06001303 RID: 4867 RVA: 0x0001F48E File Offset: 0x0001D68E
				internal void NgPfdAEMzspmWTEXKUfQekzjXvun(Exception A_1)
				{
					ReInput.HandleCallbackException("Player.ControllerHelper.ControllerAddedEvent", A_1);
				}

				// Token: 0x06001304 RID: 4868 RVA: 0x0001F49B File Offset: 0x0001D69B
				internal void fGMvFZUEjSsmGImHRAPTMGSrxfag(Exception A_1)
				{
					ReInput.HandleCallbackException("Player.ControllerHelper.ControllerRemovedEvent", A_1);
				}

				// Token: 0x04000B2D RID: 2861
				public static readonly Player.ControllerHelper.VdZnmdUcuVAIiDPHChjwWejaqyAn <>9 = new Player.ControllerHelper.VdZnmdUcuVAIiDPHChjwWejaqyAn();

				// Token: 0x04000B2E RID: 2862
				public static Action<Exception> <>9__23_0;

				// Token: 0x04000B2F RID: 2863
				public static Action<Exception> <>9__23_1;
			}
		}
	}
}
