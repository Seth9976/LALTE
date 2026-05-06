using System;
using Rewired.Interfaces;
using Rewired.Utils;
using Rewired.Utils.Classes.Utility;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000061 RID: 97
	public sealed class Mouse : ControllerWithAxes
	{
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x00014EFF File Offset: 0x000130FF
		public Vector2 screenPosition
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return Vector2.zero;
				}
				return this.MWZulQcCDCJJOGKDVSkEjsUGfwLr;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00014F26 File Offset: 0x00013126
		public Vector2 screenPositionPrev
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return Vector2.zero;
				}
				return this.SaIvKAiSeOJLjsvQmJwrHUqihgyk;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00014F4D File Offset: 0x0001314D
		public Vector2 screenPositionDelta
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return Vector2.zero;
				}
				return this.MWZulQcCDCJJOGKDVSkEjsUGfwLr - this.SaIvKAiSeOJLjsvQmJwrHUqihgyk;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x00014F7F File Offset: 0x0001317F
		public override Guid deviceInstanceGuid
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return Guid.Empty;
				}
				return Mouse.yGrKEtoxYPPWhhusGPuDIoWzteJI;
			}
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x000423A4 File Offset: 0x000405A4
		internal Mouse(string A_1, IUnifiedMouseSource A_2)
			: this(0, A_2.inputSource, A_1, InputTools.FormatHardwareIdentifierString(A_1), A_2.axisCount, A_2.buttonCount, A_2.hardwareMap, (A_2 != null) ? A_2.controllerExtension : null, new ControllerDataUpdater(A_2.inputSource, A_2.axisCount, A_2.buttonCount, null))
		{
			this.hMLncridNvodxaJbGlkcSYRGdtgb = A_2;
			Mouse.yGrKEtoxYPPWhhusGPuDIoWzteJI = MiscTools.CreateGuidHashSHA1("[Universal Mouse]");
			this.QQrJzAxiOhqbwnvVpdTFoYZtFTOQ();
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00042418 File Offset: 0x00040618
		private Mouse(int A_1, InputSource A_2, string A_3, string A_4, int A_5, int A_6, HardwareControllerMap_Game A_7, Controller.Extension A_8, ControllerDataUpdater A_9)
			: base(A_1, A_2, A_3, A_3, A_4, ControllerType.Mouse, Consts.hardwareTypeGuid_universalMouse, A_5, A_6, null, A_7, A_8, A_9)
		{
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00014FA5 File Offset: 0x000131A5
		internal override void OicMCWIVGBeRHNWpUanMWQUIFeoy(UpdateLoopType A_1)
		{
			this.hMLncridNvodxaJbGlkcSYRGdtgb.UpdateInputData(this.SXmuuKnphwDgBhAKwmqzFkxqMfpib);
			base.OicMCWIVGBeRHNWpUanMWQUIFeoy(A_1);
			this.dlgMJBTDdRFmPNlYpemcTqlUkdbB();
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00042444 File Offset: 0x00040644
		protected override bool IsPolledAxisActive(int index, out Pole pole, out int elementIdentifierId)
		{
			pole = Pole.Positive;
			elementIdentifierId = -1;
			if (this.KCBHtYXHAOngUxvEWkZWDLVqdwqh == null)
			{
				this.KCBHtYXHAOngUxvEWkZWDLVqdwqh = new float[this._axisCount];
			}
			if (this.gaaWQUOydzMEJRlcorXLrgykdfpA == null)
			{
				this.gaaWQUOydzMEJRlcorXLrgykdfpA = new TimerAbs(1.0);
			}
			if (this.gaaWQUOydzMEJRlcorXLrgykdfpA.Update() || !this.gaaWQUOydzMEJRlcorXLrgykdfpA.running)
			{
				this.gaaWQUOydzMEJRlcorXLrgykdfpA.Start();
				Array.Clear(this.KCBHtYXHAOngUxvEWkZWDLVqdwqh, 0, this.KCBHtYXHAOngUxvEWkZWDLVqdwqh.Length);
			}
			if (ReInput.currentUpdateLoop == UpdateLoopType.OnGUI && !ReInput.configVars.GetPlatformVar_useNativeMouse())
			{
				this.KCBHtYXHAOngUxvEWkZWDLVqdwqh[index] += this.axes[index].valueRaw * 0.5f;
			}
			else
			{
				this.KCBHtYXHAOngUxvEWkZWDLVqdwqh[index] += this.axes[index].valueRaw;
			}
			float num = this.KCBHtYXHAOngUxvEWkZWDLVqdwqh[index];
			if (MathTools.Abs(num) <= this.axes[index].kIQBGOImgFOTyZNLrMICEHtCVcTUb)
			{
				return false;
			}
			pole = ((num >= 0f) ? Pole.Positive : Pole.Negative);
			elementIdentifierId = this.jFRrwseBEkEHprWciuqausBhNhMQ.axisElementIdentifierIds[index];
			if (elementIdentifierId < 0)
			{
				return false;
			}
			this.gaaWQUOydzMEJRlcorXLrgykdfpA.running = false;
			return true;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00014FC5 File Offset: 0x000131C5
		internal override void XAirnyQMgVEOfKycQSuOAyFtPbzG()
		{
			base.XAirnyQMgVEOfKycQSuOAyFtPbzG();
			if (this.gaaWQUOydzMEJRlcorXLrgykdfpA != null)
			{
				this.gaaWQUOydzMEJRlcorXLrgykdfpA.Clear();
			}
			this.MWZulQcCDCJJOGKDVSkEjsUGfwLr = Vector2.zero;
			this.SaIvKAiSeOJLjsvQmJwrHUqihgyk = Vector2.zero;
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0004256C File Offset: 0x0004076C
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
			if (A_1)
			{
				this.dlgMJBTDdRFmPNlYpemcTqlUkdbB();
				this.SaIvKAiSeOJLjsvQmJwrHUqihgyk = this.screenPosition;
			}
			return true;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x000425B8 File Offset: 0x000407B8
		private void dlgMJBTDdRFmPNlYpemcTqlUkdbB()
		{
			int currentUnityFrame = ReInput.currentUnityFrame;
			if (currentUnityFrame != this.iidhhjBMoIjtWOmIYuCqdsUceIme)
			{
				this.SaIvKAiSeOJLjsvQmJwrHUqihgyk = this.MWZulQcCDCJJOGKDVSkEjsUGfwLr;
				this.MWZulQcCDCJJOGKDVSkEjsUGfwLr = this.hMLncridNvodxaJbGlkcSYRGdtgb.mousePosition;
				this.iidhhjBMoIjtWOmIYuCqdsUceIme = currentUnityFrame;
			}
		}

		// Token: 0x04000325 RID: 805
		private TimerAbs gaaWQUOydzMEJRlcorXLrgykdfpA;

		// Token: 0x04000326 RID: 806
		private float[] KCBHtYXHAOngUxvEWkZWDLVqdwqh;

		// Token: 0x04000327 RID: 807
		private Vector2 MWZulQcCDCJJOGKDVSkEjsUGfwLr;

		// Token: 0x04000328 RID: 808
		private Vector2 SaIvKAiSeOJLjsvQmJwrHUqihgyk;

		// Token: 0x04000329 RID: 809
		private int iidhhjBMoIjtWOmIYuCqdsUceIme;

		// Token: 0x0400032A RID: 810
		private readonly IUnifiedMouseSource hMLncridNvodxaJbGlkcSYRGdtgb;

		// Token: 0x0400032B RID: 811
		private static Guid yGrKEtoxYPPWhhusGPuDIoWzteJI;
	}
}
