using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Rewired;
using Rewired.Config;
using Rewired.Data;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using Rewired.Utils.Classes.Utility;
using UnityEngine;

// Token: 0x020000F1 RID: 241
internal sealed class HHUgoGscljksMCrhxeFKtowFweVp
{
	// Token: 0x060007C4 RID: 1988 RVA: 0x00048CD0 File Offset: 0x00046ED0
	internal HHUgoGscljksMCrhxeFKtowFweVp(int A_1, InputAction A_2, InputBehavior A_3, ConfigVars A_4)
	{
		this.TJBlqEMqdAobgIXGnGqmmgxkkdye = ReInput._id;
		HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS = A_4;
		this.KQmbrMECOMiHTPKZaCzqyypWvGSMA = A_1;
		this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = A_2.id;
		this.cThpMIMwABeOIHYQbsAbNnnwbFLm = A_2.name;
		this.pfdBrGfeARcNaLseTjJwfNfcAtOLb = A_3;
		this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX = new HHUgoGscljksMCrhxeFKtowFweVp.oDjdHgeyWTuHRIbaxbZDzAqAVpiR(A_4.updateLoop, A_3);
		this.RxDrNxNSyvppRbKaZLVfSOdVfNMHA = new JhpdQNjdGnKKlQSlIFbmXqCkBJkVA[4];
		ArrayTools.Populate<JhpdQNjdGnKKlQSlIFbmXqCkBJkVA>(this.RxDrNxNSyvppRbKaZLVfSOdVfNMHA);
		this.cJqeHNnFkOGSkCogkACtvHNQRqLO = new List<InputActionSourceData>();
		this.NixrVHzcTwxxHlvCCiegQPMQKwF = new ReadOnlyCollection<InputActionSourceData>(this.cJqeHNnFkOGSkCogkACtvHNQRqLO);
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x000177C4 File Offset: 0x000159C4
	internal static void BxFsoUOyNVwLDLLbLjzUbBsunfss(ConfigVars A_0)
	{
		HHUgoGscljksMCrhxeFKtowFweVp.JyTDvOTYiYDgPWDGrSeZMWFlBndB = new HHUgoGscljksMCrhxeFKtowFweVp.oFLUVigEOoYZjIsRAxcaxruwvLTs(A_0.updateLoop);
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x000177D6 File Offset: 0x000159D6
	internal static void KugBbCRUzbhILBSSnPeCTNFOZwzsA(UpdateLoopType A_0)
	{
		HHUgoGscljksMCrhxeFKtowFweVp.taWidEuRhgNywGetdyZSJGZvgjcb = A_0;
		HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA = ReInput.unscaledTime;
		HHUgoGscljksMCrhxeFKtowFweVp.hPvtopWHZUAjaGAYDndfkObvfAFhA = (float)ReInput.unscaledDeltaTime;
		HHUgoGscljksMCrhxeFKtowFweVp.NaGsRkvGwbCNkFCwJcWeZnPEkrFgA = ReInput.absFrame;
		HHUgoGscljksMCrhxeFKtowFweVp.JyTDvOTYiYDgPWDGrSeZMWFlBndB.sMzIgxCaWnuthtAAuOevslEJdEPJ(A_0);
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x00017808 File Offset: 0x00015A08
	internal static void LTBRsVAEJqOGhsfXJfmRrQTJeuDu()
	{
		HHUgoGscljksMCrhxeFKtowFweVp.JyTDvOTYiYDgPWDGrSeZMWFlBndB.lWvKTMoUfYKBzWkjOsIuiyMIrHHi();
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x00048D74 File Offset: 0x00046F74
	private void aqbAONICYMVkLqxIEFDnZeYwcSGS()
	{
		this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.KxicVKTPQnFXDetMJfdEBYeaywGdc = HHUgoGscljksMCrhxeFKtowFweVp.taWidEuRhgNywGetdyZSJGZvgjcb;
		this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.WAruGOgYbtGhdxIbNbVnEmWvrkOqA();
		this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.ZrzjUrzHXFolZuEkSZiBTjJAFWqiA();
		if (this.xcLYNknZWucisREoKitdADsgpsadA != 0f)
		{
			this.xcLYNknZWucisREoKitdADsgpsadA = 0f;
		}
		if (this.DXidolzXETsoVoHDMMaqiCWsgqJU != 0f)
		{
			this.DXidolzXETsoVoHDMMaqiCWsgqJU = 0f;
		}
		if (this.EssmJtiqZrKEREFSWTQchyiTHxqQ != ButtonStateFlags.Off)
		{
			this.EssmJtiqZrKEREFSWTQchyiTHxqQ = ButtonStateFlags.Off;
		}
		if (this.zZHNpBDOAozFhJLoQqOOsrmdVVcR != ButtonStateFlags.Off)
		{
			this.zZHNpBDOAozFhJLoQqOOsrmdVVcR = ButtonStateFlags.Off;
		}
		if (this.VxRavQNKYgCEnHafVSbQaxGDbaYN != 0f)
		{
			this.VxRavQNKYgCEnHafVSbQaxGDbaYN = 0f;
		}
		if (this.OIqMqdMNgUMpGKzLDOiMoDZygBKI)
		{
			this.OIqMqdMNgUMpGKzLDOiMoDZygBKI = false;
		}
		if (this.hTGdpXlPkaBOZLdDMOEwjgWYhAuQ != 0f)
		{
			this.hTGdpXlPkaBOZLdDMOEwjgWYhAuQ = 0f;
		}
		if (this.eThQSyZnzXrRhjvBJDMnHZAZqIHH != 0f)
		{
			this.eThQSyZnzXrRhjvBJDMnHZAZqIHH = 0f;
		}
		if (this.ymaXxMhAqHCUhLVQkbuBiNbFZVFQ != AxisCoordinateMode.Absolute)
		{
			this.ymaXxMhAqHCUhLVQkbuBiNbFZVFQ = AxisCoordinateMode.Absolute;
		}
		if (this.yZLYPKvACFzXLkPkAErERkRklZwo != AxisCoordinateMode.Absolute)
		{
			this.yZLYPKvACFzXLkPkAErERkRklZwo = AxisCoordinateMode.Absolute;
		}
		if (this.gNsPgIPtDrHikzaeLBFWjMWHOsnX > 0)
		{
			this.qkyhMkbNGdUJbInuAjKxahSrWdHj();
		}
		if (this.YszHvUJlUxwxPsiKvgAFOcQbRDzi.BuBfMPigjoBkCpTaEmigdqnMWOUkA)
		{
			this.YszHvUJlUxwxPsiKvgAFOcQbRDzi.XAirnyQMgVEOfKycQSuOAyFtPbzG();
		}
	}

	// Token: 0x060007C9 RID: 1993 RVA: 0x00048E9C File Offset: 0x0004709C
	internal void QNrsXfXawxgYvBJEPfineuVIkaGw(bool A_1)
	{
		if (this.JPItTYoqsHJJObiVGGhkKGvzddOUA != HHUgoGscljksMCrhxeFKtowFweVp.NaGsRkvGwbCNkFCwJcWeZnPEkrFgA)
		{
			this.JPItTYoqsHJJObiVGGhkKGvzddOUA = HHUgoGscljksMCrhxeFKtowFweVp.NaGsRkvGwbCNkFCwJcWeZnPEkrFgA;
			if (this.GzpCuJNDEFlQrWAfbMJVezeYmpqT != this.nchliSkmnuQcHAffQxKaOShLRaRr)
			{
				this.GzpCuJNDEFlQrWAfbMJVezeYmpqT = this.nchliSkmnuQcHAffQxKaOShLRaRr;
			}
			if (this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
			{
				this.aqbAONICYMVkLqxIEFDnZeYwcSGS();
			}
			else if (this.nchliSkmnuQcHAffQxKaOShLRaRr == HHUgoGscljksMCrhxeFKtowFweVp.oRVNUgkBnLmQQxGWbDGJHWGxmBhQA.Disabled)
			{
				this.nchliSkmnuQcHAffQxKaOShLRaRr = HHUgoGscljksMCrhxeFKtowFweVp.oRVNUgkBnLmQQxGWbDGJHWGxmBhQA.Idle;
			}
		}
		if (!A_1)
		{
			return;
		}
		if (this.jkzNQtHlqdfnHBajsHepufjcOjCHb != HHUgoGscljksMCrhxeFKtowFweVp.NaGsRkvGwbCNkFCwJcWeZnPEkrFgA)
		{
			this.jkzNQtHlqdfnHBajsHepufjcOjCHb = HHUgoGscljksMCrhxeFKtowFweVp.NaGsRkvGwbCNkFCwJcWeZnPEkrFgA;
			if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
			{
				this.xMDutPRarjSykMyhDsCwGeTEIhSW();
				this.aqbAONICYMVkLqxIEFDnZeYwcSGS();
			}
			this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.gsyDxHicwKNLOFECiSwdSRYPicfD = HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA;
		}
		qHJVPOhKZcBxaZeivjQaaDvOEwWK ejsoVHsHILlBWcFckViIXeCAffre = HHUgoGscljksMCrhxeFKtowFweVp.EjsoVHsHILlBWcFckViIXeCAffre;
		int kqwXGEWavZsSiXfNxwxbVwhwPtzs = ejsoVHsHILlBWcFckViIXeCAffre.JCAEHmepPZPUPNoSSDwPfUThWOuB.KqwXGEWavZsSiXfNxwxbVwhwPtzs;
		this.velscsvgTaJZtgDvtvedTDLxMigf(ejsoVHsHILlBWcFckViIXeCAffre.RSWmlfbhZHOlNoAFouVXPmljbOsJA, ejsoVHsHILlBWcFckViIXeCAffre.hOlhIBolmMmsCcowOfkkCMsEhYxH, ejsoVHsHILlBWcFckViIXeCAffre.JCAEHmepPZPUPNoSSDwPfUThWOuB);
		if (ejsoVHsHILlBWcFckViIXeCAffre.DPFNZeHgCAdhNLpdBOojEJNdIkGcA == ControllerElementType.Button)
		{
			if (ejsoVHsHILlBWcFckViIXeCAffre.MhAgKoPhwMgSWsQWLotuRQRmMPwP)
			{
				if (ejsoVHsHILlBWcFckViIXeCAffre.JCAEHmepPZPUPNoSSDwPfUThWOuB._axisContribution == Pole.Positive)
				{
					HHUgoGscljksMCrhxeFKtowFweVp.kLKDIZMqaOiDMkzCMdpndfiAXcOTA(ref this.EssmJtiqZrKEREFSWTQchyiTHxqQ, ejsoVHsHILlBWcFckViIXeCAffre.PXvQIySLtXCgpdsIucWYmFbzaRueA);
				}
				else
				{
					HHUgoGscljksMCrhxeFKtowFweVp.kLKDIZMqaOiDMkzCMdpndfiAXcOTA(ref this.zZHNpBDOAozFhJLoQqOOsrmdVVcR, ejsoVHsHILlBWcFckViIXeCAffre.PXvQIySLtXCgpdsIucWYmFbzaRueA);
				}
				if (this.ymaXxMhAqHCUhLVQkbuBiNbFZVFQ == AxisCoordinateMode.Absolute)
				{
					this.xcLYNknZWucisREoKitdADsgpsadA += ejsoVHsHILlBWcFckViIXeCAffre.tkanFLmeRPeexFzEtxjzudHDkIbNA;
					return;
				}
			}
			else
			{
				if (ejsoVHsHILlBWcFckViIXeCAffre.JCAEHmepPZPUPNoSSDwPfUThWOuB._axisContribution == Pole.Positive)
				{
					HHUgoGscljksMCrhxeFKtowFweVp.kLKDIZMqaOiDMkzCMdpndfiAXcOTA(ref this.EssmJtiqZrKEREFSWTQchyiTHxqQ, ejsoVHsHILlBWcFckViIXeCAffre.PXvQIySLtXCgpdsIucWYmFbzaRueA);
				}
				else
				{
					HHUgoGscljksMCrhxeFKtowFweVp.kLKDIZMqaOiDMkzCMdpndfiAXcOTA(ref this.zZHNpBDOAozFhJLoQqOOsrmdVVcR, ejsoVHsHILlBWcFckViIXeCAffre.PXvQIySLtXCgpdsIucWYmFbzaRueA);
				}
				if (ejsoVHsHILlBWcFckViIXeCAffre.tkanFLmeRPeexFzEtxjzudHDkIbNA != 0f)
				{
					this.VxRavQNKYgCEnHafVSbQaxGDbaYN += (float)((int)(1f * MathTools.Sign(ejsoVHsHILlBWcFckViIXeCAffre.tkanFLmeRPeexFzEtxjzudHDkIbNA)));
					this.YszHvUJlUxwxPsiKvgAFOcQbRDzi.NZcHunOZCJickppIGyDyvVCUUohB(ejsoVHsHILlBWcFckViIXeCAffre);
				}
				if ((ejsoVHsHILlBWcFckViIXeCAffre.PXvQIySLtXCgpdsIucWYmFbzaRueA & ButtonStateFlags.On) != ButtonStateFlags.Off)
				{
					this.OIqMqdMNgUMpGKzLDOiMoDZygBKI = true;
					return;
				}
			}
			return;
		}
		if (ejsoVHsHILlBWcFckViIXeCAffre.DPFNZeHgCAdhNLpdBOojEJNdIkGcA != ControllerElementType.Axis)
		{
			throw new NotImplementedException();
		}
		ControllerType qObjmOgjslXFJfPpZEpfkQcUwLBr = ejsoVHsHILlBWcFckViIXeCAffre.qObjmOgjslXFJfPpZEpfkQcUwLBr;
		if (qObjmOgjslXFJfPpZEpfkQcUwLBr != ControllerType.Mouse)
		{
			if (qObjmOgjslXFJfPpZEpfkQcUwLBr == ControllerType.Joystick)
			{
				this.CTdiMkVwVgCQBDODYJBZzMbafCHd(ejsoVHsHILlBWcFckViIXeCAffre, this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.joystickAxisSensitivity);
				return;
			}
			if (qObjmOgjslXFJfPpZEpfkQcUwLBr != ControllerType.Custom)
			{
				throw new NotImplementedException();
			}
			this.CTdiMkVwVgCQBDODYJBZzMbafCHd(ejsoVHsHILlBWcFckViIXeCAffre, this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.customControllerAxisSensitivity);
			return;
		}
		else
		{
			if ((kqwXGEWavZsSiXfNxwxbVwhwPtzs < 2 && this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.mouseXYAxisMode == MouseXYAxisMode.DigitalAxis) || (kqwXGEWavZsSiXfNxwxbVwhwPtzs > 1 && this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.mouseOtherAxisMode == MouseOtherAxisMode.DigitalAxis))
			{
				this.SdMCuzfaBuYPAyeUrDnrdYFjjIld(ejsoVHsHILlBWcFckViIXeCAffre, 0f, true);
				return;
			}
			if (kqwXGEWavZsSiXfNxwxbVwhwPtzs < 2)
			{
				if (this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.mouseXYAxisMode == MouseXYAxisMode.MouseAxis)
				{
					this.hTGdpXlPkaBOZLdDMOEwjgWYhAuQ += ejsoVHsHILlBWcFckViIXeCAffre.tkanFLmeRPeexFzEtxjzudHDkIbNA * this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.mouseXYAxisSensitivity;
				}
				else if (this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.mouseXYAxisMode == MouseXYAxisMode.ScreenPositionDelta || this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.mouseXYAxisMode == MouseXYAxisMode.Speed)
				{
					float num;
					float num2;
					if (this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.mouseXYAxisDeltaCalc == MouseXYAxisDeltaCalc.Normal)
					{
						num = (float)Screen.width;
						num2 = (float)Screen.height;
					}
					else if (this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.mouseXYAxisDeltaCalc == MouseXYAxisDeltaCalc.ScreenWidth)
					{
						num = (float)Screen.width;
						num2 = num;
					}
					else
					{
						if (this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.mouseXYAxisDeltaCalc != MouseXYAxisDeltaCalc.ScreenHeight)
						{
							throw new NotImplementedException();
						}
						num2 = (float)Screen.height;
						num = num2;
					}
					HHUgoGscljksMCrhxeFKtowFweVp.oFLUVigEOoYZjIsRAxcaxruwvLTs.jzkslzfkfgBzcbfSVAquVhvvyLcw jzkslzfkfgBzcbfSVAquVhvvyLcw = HHUgoGscljksMCrhxeFKtowFweVp.JyTDvOTYiYDgPWDGrSeZMWFlBndB.VRdhmsDTgHDxxhMhuNwmSoLJNySB;
					if (kqwXGEWavZsSiXfNxwxbVwhwPtzs == 0)
					{
						float x = jzkslzfkfgBzcbfSVAquVhvvyLcw.tHAwRsTGCaxNapMvoPwNQducyHkd.x;
						if (x != 0f)
						{
							float num3 = x / num;
							if (this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.mouseXYAxisMode == MouseXYAxisMode.Speed)
							{
								num3 /= HHUgoGscljksMCrhxeFKtowFweVp.hPvtopWHZUAjaGAYDndfkObvfAFhA;
							}
							this.hTGdpXlPkaBOZLdDMOEwjgWYhAuQ += num3;
						}
					}
					else
					{
						float y = jzkslzfkfgBzcbfSVAquVhvvyLcw.tHAwRsTGCaxNapMvoPwNQducyHkd.y;
						if (y != 0f)
						{
							float num4 = y / num2;
							if (this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.mouseXYAxisMode == MouseXYAxisMode.Speed)
							{
								num4 /= HHUgoGscljksMCrhxeFKtowFweVp.hPvtopWHZUAjaGAYDndfkObvfAFhA;
							}
							this.hTGdpXlPkaBOZLdDMOEwjgWYhAuQ += num4;
						}
					}
				}
			}
			else if (this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.mouseOtherAxisMode == MouseOtherAxisMode.MouseAxis)
			{
				this.hTGdpXlPkaBOZLdDMOEwjgWYhAuQ += ejsoVHsHILlBWcFckViIXeCAffre.tkanFLmeRPeexFzEtxjzudHDkIbNA * this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.mouseOtherAxisSensitivity;
			}
			this.SdMCuzfaBuYPAyeUrDnrdYFjjIld(ejsoVHsHILlBWcFckViIXeCAffre, this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonDeadZone, false);
			return;
		}
	}

	// Token: 0x060007CA RID: 1994 RVA: 0x00049274 File Offset: 0x00047474
	private void CTdiMkVwVgCQBDODYJBZzMbafCHd(qHJVPOhKZcBxaZeivjQaaDvOEwWK A_1, float A_2)
	{
		float num = A_1.tkanFLmeRPeexFzEtxjzudHDkIbNA * A_2;
		if (A_1.fhCPoXpeZpYyQyNVMCzRXrbzIcKy)
		{
			if (A_1.VUAURzgYItUJxhbjSfthpVWNwKbC == AxisCoordinateMode.Absolute)
			{
				if (this.ymaXxMhAqHCUhLVQkbuBiNbFZVFQ == AxisCoordinateMode.Absolute)
				{
					this.xcLYNknZWucisREoKitdADsgpsadA += num;
				}
			}
			else if (A_1.VUAURzgYItUJxhbjSfthpVWNwKbC == AxisCoordinateMode.Relative)
			{
				if (this.ymaXxMhAqHCUhLVQkbuBiNbFZVFQ != AxisCoordinateMode.Relative)
				{
					this.xcLYNknZWucisREoKitdADsgpsadA = num;
					this.ymaXxMhAqHCUhLVQkbuBiNbFZVFQ = AxisCoordinateMode.Relative;
				}
				else
				{
					this.xcLYNknZWucisREoKitdADsgpsadA = MathTools.MaxMagnitude(this.xcLYNknZWucisREoKitdADsgpsadA, num);
				}
			}
		}
		else if (A_1.VUAURzgYItUJxhbjSfthpVWNwKbC == AxisCoordinateMode.Absolute)
		{
			if (this.yZLYPKvACFzXLkPkAErERkRklZwo == AxisCoordinateMode.Absolute && MathTools.Abs(num) > MathTools.Abs(this.DXidolzXETsoVoHDMMaqiCWsgqJU))
			{
				this.DXidolzXETsoVoHDMMaqiCWsgqJU = num;
			}
		}
		else if (A_1.VUAURzgYItUJxhbjSfthpVWNwKbC == AxisCoordinateMode.Relative)
		{
			if (this.yZLYPKvACFzXLkPkAErERkRklZwo != AxisCoordinateMode.Relative)
			{
				this.DXidolzXETsoVoHDMMaqiCWsgqJU = num;
				this.yZLYPKvACFzXLkPkAErERkRklZwo = AxisCoordinateMode.Relative;
			}
			else if (MathTools.Abs(num) > MathTools.Abs(this.DXidolzXETsoVoHDMMaqiCWsgqJU))
			{
				this.DXidolzXETsoVoHDMMaqiCWsgqJU = num;
			}
		}
		this.SdMCuzfaBuYPAyeUrDnrdYFjjIld(A_1, this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonDeadZone, false);
	}

	// Token: 0x060007CB RID: 1995 RVA: 0x0004936C File Offset: 0x0004756C
	private void SdMCuzfaBuYPAyeUrDnrdYFjjIld(qHJVPOhKZcBxaZeivjQaaDvOEwWK A_1, float A_2, bool A_3)
	{
		hPCMdqNysxGmTqHnhsoweeYEmpIv hPCMdqNysxGmTqHnhsoweeYEmpIv = hPCMdqNysxGmTqHnhsoweeYEmpIv.zGwDmtaXxZbcLfHBruumaeCulPbnA(A_1.JCAEHmepPZPUPNoSSDwPfUThWOuB.HmgGGbdglhzdnCdelKEWIQOfpoRbc);
		if (A_1.JCAEHmepPZPUPNoSSDwPfUThWOuB._axisRange == AxisRange.Full)
		{
			if (MathTools.Abs(A_1.tkanFLmeRPeexFzEtxjzudHDkIbNA) > A_2)
			{
				hPCMdqNysxGmTqHnhsoweeYEmpIv.AcWgrJtVEVncSrEyixHVPKhekuHN(HHUgoGscljksMCrhxeFKtowFweVp.taWidEuRhgNywGetdyZSJGZvgjcb, A_1.tkanFLmeRPeexFzEtxjzudHDkIbNA > 0f);
			}
			ButtonStateFlags buttonStateFlags = hPCMdqNysxGmTqHnhsoweeYEmpIv.OczBVPkJRIGnrtlUKHPAzbqVGkKJ(true);
			ButtonStateFlags buttonStateFlags2 = hPCMdqNysxGmTqHnhsoweeYEmpIv.OczBVPkJRIGnrtlUKHPAzbqVGkKJ(false);
			HHUgoGscljksMCrhxeFKtowFweVp.kLKDIZMqaOiDMkzCMdpndfiAXcOTA(ref this.EssmJtiqZrKEREFSWTQchyiTHxqQ, buttonStateFlags);
			HHUgoGscljksMCrhxeFKtowFweVp.kLKDIZMqaOiDMkzCMdpndfiAXcOTA(ref this.zZHNpBDOAozFhJLoQqOOsrmdVVcR, buttonStateFlags2);
			if (A_3 && ((buttonStateFlags & ButtonStateFlags.On) != ButtonStateFlags.Off || (buttonStateFlags2 & ButtonStateFlags.On) != ButtonStateFlags.Off))
			{
				if (A_1.tkanFLmeRPeexFzEtxjzudHDkIbNA != 0f)
				{
					this.VxRavQNKYgCEnHafVSbQaxGDbaYN += (float)((int)(1f * MathTools.Sign(A_1.tkanFLmeRPeexFzEtxjzudHDkIbNA)));
					this.YszHvUJlUxwxPsiKvgAFOcQbRDzi.NZcHunOZCJickppIGyDyvVCUUohB(A_1);
				}
				this.OIqMqdMNgUMpGKzLDOiMoDZygBKI = true;
				return;
			}
		}
		else
		{
			ButtonStateFlags buttonStateFlags3;
			if (A_1.JCAEHmepPZPUPNoSSDwPfUThWOuB._axisContribution == Pole.Positive)
			{
				if (A_1.tkanFLmeRPeexFzEtxjzudHDkIbNA > A_2)
				{
					hPCMdqNysxGmTqHnhsoweeYEmpIv.AcWgrJtVEVncSrEyixHVPKhekuHN(HHUgoGscljksMCrhxeFKtowFweVp.taWidEuRhgNywGetdyZSJGZvgjcb, true);
				}
				buttonStateFlags3 = hPCMdqNysxGmTqHnhsoweeYEmpIv.OczBVPkJRIGnrtlUKHPAzbqVGkKJ(true);
				HHUgoGscljksMCrhxeFKtowFweVp.kLKDIZMqaOiDMkzCMdpndfiAXcOTA(ref this.EssmJtiqZrKEREFSWTQchyiTHxqQ, buttonStateFlags3);
			}
			else
			{
				if (MathTools.Abs(A_1.tkanFLmeRPeexFzEtxjzudHDkIbNA) > A_2)
				{
					hPCMdqNysxGmTqHnhsoweeYEmpIv.AcWgrJtVEVncSrEyixHVPKhekuHN(HHUgoGscljksMCrhxeFKtowFweVp.taWidEuRhgNywGetdyZSJGZvgjcb, false);
				}
				buttonStateFlags3 = hPCMdqNysxGmTqHnhsoweeYEmpIv.OczBVPkJRIGnrtlUKHPAzbqVGkKJ(false);
				HHUgoGscljksMCrhxeFKtowFweVp.kLKDIZMqaOiDMkzCMdpndfiAXcOTA(ref this.zZHNpBDOAozFhJLoQqOOsrmdVVcR, buttonStateFlags3);
			}
			if (A_3)
			{
				if (A_1.tkanFLmeRPeexFzEtxjzudHDkIbNA != 0f)
				{
					this.VxRavQNKYgCEnHafVSbQaxGDbaYN += (float)((int)(1f * MathTools.Sign(A_1.tkanFLmeRPeexFzEtxjzudHDkIbNA)));
					this.YszHvUJlUxwxPsiKvgAFOcQbRDzi.NZcHunOZCJickppIGyDyvVCUUohB(A_1);
				}
				if ((buttonStateFlags3 & ButtonStateFlags.On) != ButtonStateFlags.Off)
				{
					this.OIqMqdMNgUMpGKzLDOiMoDZygBKI = true;
				}
			}
		}
	}

	// Token: 0x060007CC RID: 1996 RVA: 0x000494EC File Offset: 0x000476EC
	internal void FztljzEGqeBIAsXyoDCmvwnVAMYQ()
	{
		if (this.JPItTYoqsHJJObiVGGhkKGvzddOUA != HHUgoGscljksMCrhxeFKtowFweVp.NaGsRkvGwbCNkFCwJcWeZnPEkrFgA)
		{
			this.qwresUJGguFSoGtISFKYRTgZxJSJA(false);
			return;
		}
		if (this.nchliSkmnuQcHAffQxKaOShLRaRr == HHUgoGscljksMCrhxeFKtowFweVp.oRVNUgkBnLmQQxGWbDGJHWGxmBhQA.Idle)
		{
			return;
		}
		HHUgoGscljksMCrhxeFKtowFweVp.oDjdHgeyWTuHRIbaxbZDzAqAVpiR.kJUuHgYllqAtzAlEyfwtZNsyVvHHA vrdhmsDTgHDxxhMhuNwmSoLJNySB = this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB;
		vrdhmsDTgHDxxhMhuNwmSoLJNySB.PXvQIySLtXCgpdsIucWYmFbzaRueA = this.EssmJtiqZrKEREFSWTQchyiTHxqQ;
		vrdhmsDTgHDxxhMhuNwmSoLJNySB.rgcBJokogGoZuRiXWLKjnhSASaeC = this.zZHNpBDOAozFhJLoQqOOsrmdVVcR;
		if (this.hTGdpXlPkaBOZLdDMOEwjgWYhAuQ != 0f)
		{
			vrdhmsDTgHDxxhMhuNwmSoLJNySB.wkiEFCPFgHHJLNGSVdtGaxVDIkcL = this.hTGdpXlPkaBOZLdDMOEwjgWYhAuQ;
			vrdhmsDTgHDxxhMhuNwmSoLJNySB.VUAURzgYItUJxhbjSfthpVWNwKbC = AxisCoordinateMode.Relative;
		}
		else if (this.DXidolzXETsoVoHDMMaqiCWsgqJU != 0f)
		{
			vrdhmsDTgHDxxhMhuNwmSoLJNySB.wkiEFCPFgHHJLNGSVdtGaxVDIkcL = this.DXidolzXETsoVoHDMMaqiCWsgqJU;
			vrdhmsDTgHDxxhMhuNwmSoLJNySB.VUAURzgYItUJxhbjSfthpVWNwKbC = this.yZLYPKvACFzXLkPkAErERkRklZwo;
		}
		else
		{
			float num = MathTools.Clamp(this.xcLYNknZWucisREoKitdADsgpsadA, -1f, 1f);
			vrdhmsDTgHDxxhMhuNwmSoLJNySB.wkiEFCPFgHHJLNGSVdtGaxVDIkcL = num;
			vrdhmsDTgHDxxhMhuNwmSoLJNySB.VUAURzgYItUJxhbjSfthpVWNwKbC = this.ymaXxMhAqHCUhLVQkbuBiNbFZVFQ;
		}
		if (this.nqLquGbhJsjDldPtjCQPTvPrsEMt)
		{
			vrdhmsDTgHDxxhMhuNwmSoLJNySB.ufGJQwjyjXQOrHdZfNHrNFKQSggW();
			this.nqLquGbhJsjDldPtjCQPTvPrsEMt = false;
		}
		this.iWrezLnJBreRHgBobfYHghzQPRJv();
		vrdhmsDTgHDxxhMhuNwmSoLJNySB.CirGYMgzxVkqqzTNraKLhNfKaSUpA(HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA);
		if (vrdhmsDTgHDxxhMhuNwmSoLJNySB.QjhyHPBHJbEeeJmYTsCbnGaXoKQe != null)
		{
			if (this.KFIMEuieNQxWJOsgKxKMNnbJbgTN())
			{
				vrdhmsDTgHDxxhMhuNwmSoLJNySB.QjhyHPBHJbEeeJmYTsCbnGaXoKQe.Start((double)this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonDownBuffer);
			}
			if (this.NpebnCfGuwSbdFiUSknDuVRUXXBFA())
			{
				vrdhmsDTgHDxxhMhuNwmSoLJNySB.tQSBsYyHeEaeCxeYqWlJOeBpseey.Start((double)this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonDownBuffer);
			}
		}
		vrdhmsDTgHDxxhMhuNwmSoLJNySB.JcmvUZHaNsLAYdGGecaTvjGPsSXL(this.QPXYQMTUZxAqmJSZFrkGuPimduWG(), this.JYmwhgxlSjlKPbMsEQpymLWRbnxJ(), this.yUwAFVHVaxyGWcbVslevtEvPLOZcA(), this.mSYaCBXxrxcmCpuUVXrnmsIEBwYH());
		if (this.LPuJUeorFUneQXUXyotEEnKSOspE)
		{
			this.FYLnkbTEuyUEMdgYwezriRoPCEhp();
		}
		if (this.jkzNQtHlqdfnHBajsHepufjcOjCHb != HHUgoGscljksMCrhxeFKtowFweVp.NaGsRkvGwbCNkFCwJcWeZnPEkrFgA && this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.snMpGqYzpOlahbmwudNnguJLykPY())
		{
			this.qwresUJGguFSoGtISFKYRTgZxJSJA(true);
			return;
		}
	}

	// Token: 0x060007CD RID: 1997 RVA: 0x00049668 File Offset: 0x00047868
	internal void iWrezLnJBreRHgBobfYHghzQPRJv()
	{
		if (this.YszHvUJlUxwxPsiKvgAFOcQbRDzi.BuBfMPigjoBkCpTaEmigdqnMWOUkA)
		{
			this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.RRRvemuluOaJZEfUodAlIkqPpqkmA.NZcHunOZCJickppIGyDyvVCUUohB(this.YszHvUJlUxwxPsiKvgAFOcQbRDzi);
		}
		this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.IkGAzUZydQfUWPpZiPCpViBDJOmp = MathTools.Clamp(this.VxRavQNKYgCEnHafVSbQaxGDbaYN, -1f, 1f);
		if (!this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.digitalAxisSimulation)
		{
			this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uFIMvfbfOfevUiGPfIyJWWPFFaMTA = this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.IkGAzUZydQfUWPpZiPCpViBDJOmp;
			if (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.RRRvemuluOaJZEfUodAlIkqPpqkmA.BuBfMPigjoBkCpTaEmigdqnMWOUkA)
			{
				this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.RRRvemuluOaJZEfUodAlIkqPpqkmA.XAirnyQMgVEOfKycQSuOAyFtPbzG();
			}
			return;
		}
		if (!this.OIqMqdMNgUMpGKzLDOiMoDZygBKI)
		{
			if (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uFIMvfbfOfevUiGPfIyJWWPFFaMTA != 0f && this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.digitalAxisGravity != 0f)
			{
				float num = this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.digitalAxisGravity * HHUgoGscljksMCrhxeFKtowFweVp.hPvtopWHZUAjaGAYDndfkObvfAFhA;
				if (MathTools.Abs(num) >= MathTools.Abs(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uFIMvfbfOfevUiGPfIyJWWPFFaMTA))
				{
					this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uFIMvfbfOfevUiGPfIyJWWPFFaMTA = 0f;
					this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.RRRvemuluOaJZEfUodAlIkqPpqkmA.XAirnyQMgVEOfKycQSuOAyFtPbzG();
					return;
				}
				float num2 = ((this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uFIMvfbfOfevUiGPfIyJWWPFFaMTA > 0f) ? (-1f) : 1f);
				this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uFIMvfbfOfevUiGPfIyJWWPFFaMTA = MathTools.Clamp(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uFIMvfbfOfevUiGPfIyJWWPFFaMTA + num2 * num, -1f, 1f);
				JhpdQNjdGnKKlQSlIFbmXqCkBJkVA rrrvemuluOaJZEfUodAlIkqPpqkmA = this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.RRRvemuluOaJZEfUodAlIkqPpqkmA;
				this.velscsvgTaJZtgDvtvedTDLxMigf(rrrvemuluOaJZEfUodAlIkqPpqkmA.RSWmlfbhZHOlNoAFouVXPmljbOsJA, rrrvemuluOaJZEfUodAlIkqPpqkmA.hOlhIBolmMmsCcowOfkkCMsEhYxH, rrrvemuluOaJZEfUodAlIkqPpqkmA.JCAEHmepPZPUPNoSSDwPfUThWOuB);
			}
			return;
		}
		float num3 = MathTools.Clamp(this.VxRavQNKYgCEnHafVSbQaxGDbaYN, -1f, 1f);
		float num4 = ((num3 != 0f) ? MathTools.Sign(num3) : 0f);
		float num5 = ((this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uFIMvfbfOfevUiGPfIyJWWPFFaMTA != 0f) ? MathTools.Sign(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uFIMvfbfOfevUiGPfIyJWWPFFaMTA) : 0f);
		float digitalAxisSensitivity = this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.digitalAxisSensitivity;
		if (digitalAxisSensitivity > 0f)
		{
			num3 *= digitalAxisSensitivity * HHUgoGscljksMCrhxeFKtowFweVp.hPvtopWHZUAjaGAYDndfkObvfAFhA;
		}
		if (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uFIMvfbfOfevUiGPfIyJWWPFFaMTA != 0f)
		{
			if (num3 != 0f && num4 != num5)
			{
				if (this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.digitalAxisInstantReverse)
				{
					num3 += -1f * this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uFIMvfbfOfevUiGPfIyJWWPFFaMTA;
				}
				else if (!this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.digitalAxisSnap)
				{
					num3 += this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uFIMvfbfOfevUiGPfIyJWWPFFaMTA;
				}
			}
			else
			{
				num3 += this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uFIMvfbfOfevUiGPfIyJWWPFFaMTA;
			}
		}
		else
		{
			num3 += this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uFIMvfbfOfevUiGPfIyJWWPFFaMTA;
		}
		this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uFIMvfbfOfevUiGPfIyJWWPFFaMTA = MathTools.Clamp(num3, -1f, 1f);
	}

	// Token: 0x060007CE RID: 1998 RVA: 0x00049974 File Offset: 0x00047B74
	public float AOoRHvAtxDrZUOawYzhgfxUGtzLi()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return 0f;
		}
		if (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.VUAURzgYItUJxhbjSfthpVWNwKbC == AxisCoordinateMode.Relative)
		{
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.wkiEFCPFgHHJLNGSVdtGaxVDIkcL;
		}
		return MathTools.MaxMagnitude(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.wkiEFCPFgHHJLNGSVdtGaxVDIkcL, this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uFIMvfbfOfevUiGPfIyJWWPFFaMTA);
	}

	// Token: 0x060007CF RID: 1999 RVA: 0x000499D8 File Offset: 0x00047BD8
	public float wYkkeewFhKqPTfknZryzsRxAGvHC()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return 0f;
		}
		if (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.MKLSpgBbVCFQlikipKQFarAzdgxL == AxisCoordinateMode.Relative)
		{
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.LNrtPShBrtkBhAjtCENvIXNClYroA;
		}
		return MathTools.MaxMagnitude(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.LNrtPShBrtkBhAjtCENvIXNClYroA, this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.qmhpbAbvcJLLLUYxFjdbslgYelejA);
	}

	// Token: 0x060007D0 RID: 2000 RVA: 0x00017814 File Offset: 0x00015A14
	public float MeicTXoJqVNFNzedPcjXjMqbAgTd()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return 0f;
		}
		return this.AOoRHvAtxDrZUOawYzhgfxUGtzLi() - this.wYkkeewFhKqPTfknZryzsRxAGvHC();
	}

	// Token: 0x060007D1 RID: 2001 RVA: 0x00017831 File Offset: 0x00015A31
	public double DrwGuHlAUombKIhVklIPJmEjFoQC()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return 0.0;
		}
		return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.GLlWhAYeIduDIIeCKKYzPAYtgNlA;
	}

	// Token: 0x060007D2 RID: 2002 RVA: 0x00017855 File Offset: 0x00015A55
	public double JOMninkhsxdwkXlqSDOKbFCWxEjUA()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			this.ZpQMMbbDyrTMYezOcfTRdwBlfGMF();
		}
		return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.RTNGnMGNVnEfGGPcIsFRHsyIVfQO;
	}

	// Token: 0x060007D3 RID: 2003 RVA: 0x00049A3C File Offset: 0x00047C3C
	public AxisCoordinateMode EKSsfROLguDRDUmafjUTroWmsgxU()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return AxisCoordinateMode.Absolute;
		}
		if (MathTools.Abs(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.wkiEFCPFgHHJLNGSVdtGaxVDIkcL) >= MathTools.Abs(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uFIMvfbfOfevUiGPfIyJWWPFFaMTA))
		{
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.VUAURzgYItUJxhbjSfthpVWNwKbC;
		}
		return AxisCoordinateMode.Absolute;
	}

	// Token: 0x060007D4 RID: 2004 RVA: 0x00049A94 File Offset: 0x00047C94
	public AxisCoordinateMode ajUztPqjIaQcRauVmouMIifRovaL()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return AxisCoordinateMode.Absolute;
		}
		if (MathTools.Abs(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.LNrtPShBrtkBhAjtCENvIXNClYroA) >= MathTools.Abs(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.qmhpbAbvcJLLLUYxFjdbslgYelejA))
		{
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.MKLSpgBbVCFQlikipKQFarAzdgxL;
		}
		return AxisCoordinateMode.Absolute;
	}

	// Token: 0x060007D5 RID: 2005 RVA: 0x00049AEC File Offset: 0x00047CEC
	public float HDUVcQnAqxLjyZLnhIeWjqZFcbBmA()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return 0f;
		}
		if (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.VUAURzgYItUJxhbjSfthpVWNwKbC == AxisCoordinateMode.Relative)
		{
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.wkiEFCPFgHHJLNGSVdtGaxVDIkcL;
		}
		return MathTools.MaxMagnitude(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.wkiEFCPFgHHJLNGSVdtGaxVDIkcL, this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.IkGAzUZydQfUWPpZiPCpViBDJOmp);
	}

	// Token: 0x060007D6 RID: 2006 RVA: 0x00049B50 File Offset: 0x00047D50
	public float GDnMjhbXSmlQqBJIhCZmcKhFuMhcA()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return 0f;
		}
		if (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.MKLSpgBbVCFQlikipKQFarAzdgxL == AxisCoordinateMode.Relative)
		{
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.LNrtPShBrtkBhAjtCENvIXNClYroA;
		}
		return MathTools.MaxMagnitude(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.LNrtPShBrtkBhAjtCENvIXNClYroA, this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.JqXAZlHHhyTUTuoMTIPuciLguyZJb);
	}

	// Token: 0x060007D7 RID: 2007 RVA: 0x00017875 File Offset: 0x00015A75
	public float vnrVWFAQDwSMyWOqLcPqhnDIrYQvA()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return 0f;
		}
		return this.HDUVcQnAqxLjyZLnhIeWjqZFcbBmA() - this.GDnMjhbXSmlQqBJIhCZmcKhFuMhcA();
	}

	// Token: 0x060007D8 RID: 2008 RVA: 0x00017892 File Offset: 0x00015A92
	public double KsCDfbOiqylUNRWnKwApfpidqlei()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return 0.0;
		}
		return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.pclKJwOZbcUVscmlMjYsPNaJypXK;
	}

	// Token: 0x060007D9 RID: 2009 RVA: 0x000178B6 File Offset: 0x00015AB6
	public double WPqoWkMRTsiRLVjoCuuNrBTbyNQW()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			this.ZpQMMbbDyrTMYezOcfTRdwBlfGMF();
		}
		return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.VyIqEEasOZYWrDsnGpIkVwTFgakX;
	}

	// Token: 0x060007DA RID: 2010 RVA: 0x00049BB4 File Offset: 0x00047DB4
	public AxisCoordinateMode zQcBETGSCMZAveHLRdUneQCEQfLEc()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return AxisCoordinateMode.Absolute;
		}
		if (MathTools.Abs(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.wkiEFCPFgHHJLNGSVdtGaxVDIkcL) >= MathTools.Abs(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.IkGAzUZydQfUWPpZiPCpViBDJOmp))
		{
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.VUAURzgYItUJxhbjSfthpVWNwKbC;
		}
		return AxisCoordinateMode.Absolute;
	}

	// Token: 0x060007DB RID: 2011 RVA: 0x00049C0C File Offset: 0x00047E0C
	public AxisCoordinateMode WZyvPMOWpXTIGVgAHStpyLHsmVYt()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return AxisCoordinateMode.Absolute;
		}
		if (MathTools.Abs(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.LNrtPShBrtkBhAjtCENvIXNClYroA) >= MathTools.Abs(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.JqXAZlHHhyTUTuoMTIPuciLguyZJb))
		{
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.MKLSpgBbVCFQlikipKQFarAzdgxL;
		}
		return AxisCoordinateMode.Absolute;
	}

	// Token: 0x060007DC RID: 2012 RVA: 0x00049C64 File Offset: 0x00047E64
	public bool JYmwhgxlSjlKPbMsEQpymLWRbnxJ()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (!HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue)
		{
			return (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.PXvQIySLtXCgpdsIucWYmFbzaRueA & ButtonStateFlags.On) > ButtonStateFlags.Off;
		}
		return (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.PXvQIySLtXCgpdsIucWYmFbzaRueA & ButtonStateFlags.On) != ButtonStateFlags.Off || this.mSYaCBXxrxcmCpuUVXrnmsIEBwYH();
	}

	// Token: 0x060007DD RID: 2013 RVA: 0x00049CBC File Offset: 0x00047EBC
	public bool QPXYQMTUZxAqmJSZFrkGuPimduWG()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.QjhyHPBHJbEeeJmYTsCbnGaXoKQe == null)
		{
			return this.KFIMEuieNQxWJOsgKxKMNnbJbgTN();
		}
		return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.QjhyHPBHJbEeeJmYTsCbnGaXoKQe.running || (HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue && this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.tQSBsYyHeEaeCxeYqWlJOeBpseey.running);
	}

	// Token: 0x060007DE RID: 2014 RVA: 0x00049D2C File Offset: 0x00047F2C
	public bool wvZASSfHxtfQjeUplRKNTQBafDQj()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (!HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue)
		{
			return (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.PXvQIySLtXCgpdsIucWYmFbzaRueA & ButtonStateFlags.Up) > ButtonStateFlags.Off;
		}
		return ((this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.PXvQIySLtXCgpdsIucWYmFbzaRueA & ButtonStateFlags.Up) != ButtonStateFlags.Off || (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.rgcBJokogGoZuRiXWLKjnhSASaeC & ButtonStateFlags.Up) != ButtonStateFlags.Off) && (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.PXvQIySLtXCgpdsIucWYmFbzaRueA & ButtonStateFlags.On) == ButtonStateFlags.Off && (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.rgcBJokogGoZuRiXWLKjnhSASaeC & ButtonStateFlags.On) == ButtonStateFlags.Off;
	}

	// Token: 0x060007DF RID: 2015 RVA: 0x00049DBC File Offset: 0x00047FBC
	public bool IQuofRSljRorDzLGKhZWdaBgTDCPA()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (!HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue)
		{
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.mGIebwsVPRcNlfyQEVIzBxpuywJbA.zwTAgHflTUyfsLmcPPQuwsQgzmrUA;
		}
		return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.mGIebwsVPRcNlfyQEVIzBxpuywJbA.zwTAgHflTUyfsLmcPPQuwsQgzmrUA || this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.kgjLgCNGFNBCvYhdKxkBrdFynkLQ.zwTAgHflTUyfsLmcPPQuwsQgzmrUA;
	}

	// Token: 0x060007E0 RID: 2016 RVA: 0x00049E24 File Offset: 0x00048024
	public bool NIKXMcerwGLOyYnzsylvJOUpMDPS()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (!HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue)
		{
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.mGIebwsVPRcNlfyQEVIzBxpuywJbA.kVufrXiMgLbBlKVqlbsGcNXDvnCX;
		}
		bool flag = this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.mGIebwsVPRcNlfyQEVIzBxpuywJbA.kVufrXiMgLbBlKVqlbsGcNXDvnCX;
		bool flag2 = this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.kgjLgCNGFNBCvYhdKxkBrdFynkLQ.kVufrXiMgLbBlKVqlbsGcNXDvnCX;
		return (flag || flag2) && (flag || !this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.mGIebwsVPRcNlfyQEVIzBxpuywJbA.zwTAgHflTUyfsLmcPPQuwsQgzmrUA) && (flag2 || !this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.kgjLgCNGFNBCvYhdKxkBrdFynkLQ.zwTAgHflTUyfsLmcPPQuwsQgzmrUA);
	}

	// Token: 0x060007E1 RID: 2017 RVA: 0x00049ECC File Offset: 0x000480CC
	public bool QEijzJxGMsbDVacYfDRklBMzIJxZA()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (!HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue)
		{
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.mGIebwsVPRcNlfyQEVIzBxpuywJbA.rJEotALUZlfHhdyeIbljVaLREbpM;
		}
		bool flag = this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.mGIebwsVPRcNlfyQEVIzBxpuywJbA.rJEotALUZlfHhdyeIbljVaLREbpM;
		bool flag2 = this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.kgjLgCNGFNBCvYhdKxkBrdFynkLQ.rJEotALUZlfHhdyeIbljVaLREbpM;
		return (flag || flag2) && !this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.mGIebwsVPRcNlfyQEVIzBxpuywJbA.zwTAgHflTUyfsLmcPPQuwsQgzmrUA && !this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.kgjLgCNGFNBCvYhdKxkBrdFynkLQ.zwTAgHflTUyfsLmcPPQuwsQgzmrUA;
	}

	// Token: 0x060007E2 RID: 2018 RVA: 0x000178D6 File Offset: 0x00015AD6
	public bool IKsCSeaRMdLSkvbkqSCoWlLKjbCQ()
	{
		return this.IKsCSeaRMdLSkvbkqSCoWlLKjbCQ(0f);
	}

	// Token: 0x060007E3 RID: 2019 RVA: 0x00049F6C File Offset: 0x0004816C
	public bool IKsCSeaRMdLSkvbkqSCoWlLKjbCQ(float A_1)
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (A_1 > 0f)
		{
			if (!HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue)
			{
				return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.AfEdCtTrmeRTtvIkKfCpCdNicSEsA.kMPoWtKVukqciQkhwbnAdXHDmpqrA(A_1);
			}
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.AfEdCtTrmeRTtvIkKfCpCdNicSEsA.kMPoWtKVukqciQkhwbnAdXHDmpqrA(A_1) || this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.FLHGCxYdgSbNqspYWfNoayPpZmiQA.kMPoWtKVukqciQkhwbnAdXHDmpqrA(A_1);
		}
		else
		{
			if (!HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue)
			{
				return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.mGIebwsVPRcNlfyQEVIzBxpuywJbA.iekxyjWTAjRHMowOEPHZBHIwHZmf;
			}
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.mGIebwsVPRcNlfyQEVIzBxpuywJbA.iekxyjWTAjRHMowOEPHZBHIwHZmf || this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.kgjLgCNGFNBCvYhdKxkBrdFynkLQ.iekxyjWTAjRHMowOEPHZBHIwHZmf;
		}
	}

	// Token: 0x060007E4 RID: 2020 RVA: 0x000178E3 File Offset: 0x00015AE3
	public bool qzMeMpfzhBMhLjoTwTztkFinHGWeA()
	{
		return this.qzMeMpfzhBMhLjoTwTztkFinHGWeA(0f);
	}

	// Token: 0x060007E5 RID: 2021 RVA: 0x0004A030 File Offset: 0x00048230
	public bool qzMeMpfzhBMhLjoTwTztkFinHGWeA(float A_1)
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (!this.QPXYQMTUZxAqmJSZFrkGuPimduWG())
		{
			return false;
		}
		if (!HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue)
		{
			if (A_1 > 0f)
			{
				return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.AfEdCtTrmeRTtvIkKfCpCdNicSEsA.kMPoWtKVukqciQkhwbnAdXHDmpqrA(A_1);
			}
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.mGIebwsVPRcNlfyQEVIzBxpuywJbA.iekxyjWTAjRHMowOEPHZBHIwHZmf;
		}
		else
		{
			if (A_1 > 0f)
			{
				return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.AfEdCtTrmeRTtvIkKfCpCdNicSEsA.kMPoWtKVukqciQkhwbnAdXHDmpqrA(A_1) || this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.FLHGCxYdgSbNqspYWfNoayPpZmiQA.kMPoWtKVukqciQkhwbnAdXHDmpqrA(A_1);
			}
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.mGIebwsVPRcNlfyQEVIzBxpuywJbA.iekxyjWTAjRHMowOEPHZBHIwHZmf || this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.kgjLgCNGFNBCvYhdKxkBrdFynkLQ.iekxyjWTAjRHMowOEPHZBHIwHZmf;
		}
	}

	// Token: 0x060007E6 RID: 2022 RVA: 0x000178F0 File Offset: 0x00015AF0
	public bool hqOZkinpDjgwtHJJiGaPRvDjKUep()
	{
		return this.hqOZkinpDjgwtHJJiGaPRvDjKUep(0f);
	}

	// Token: 0x060007E7 RID: 2023 RVA: 0x0004A0FC File Offset: 0x000482FC
	public bool hqOZkinpDjgwtHJJiGaPRvDjKUep(float A_1)
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (!this.wvZASSfHxtfQjeUplRKNTQBafDQj())
		{
			return false;
		}
		if (!HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue)
		{
			if (A_1 > 0f)
			{
				return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.AfEdCtTrmeRTtvIkKfCpCdNicSEsA.qAkivsDgeVqhbUyldISSDesaDWPG(A_1);
			}
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.mGIebwsVPRcNlfyQEVIzBxpuywJbA.spSYWAZPyaBsZhSiKAEKAqHtPlPs;
		}
		else
		{
			if (A_1 > 0f)
			{
				return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.AfEdCtTrmeRTtvIkKfCpCdNicSEsA.qAkivsDgeVqhbUyldISSDesaDWPG(A_1) || this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.FLHGCxYdgSbNqspYWfNoayPpZmiQA.qAkivsDgeVqhbUyldISSDesaDWPG(A_1);
			}
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.mGIebwsVPRcNlfyQEVIzBxpuywJbA.spSYWAZPyaBsZhSiKAEKAqHtPlPs || this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.kgjLgCNGFNBCvYhdKxkBrdFynkLQ.spSYWAZPyaBsZhSiKAEKAqHtPlPs;
		}
	}

	// Token: 0x060007E8 RID: 2024 RVA: 0x000178FD File Offset: 0x00015AFD
	public bool CbmqqWAHdbKISmJuddOauabpwBiu(float A_1)
	{
		return this.CbmqqWAHdbKISmJuddOauabpwBiu(A_1, 0f);
	}

	// Token: 0x060007E9 RID: 2025 RVA: 0x0004A1C8 File Offset: 0x000483C8
	public bool CbmqqWAHdbKISmJuddOauabpwBiu(float A_1, float A_2)
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (A_1 < 0f)
		{
			A_1 = 0f;
		}
		if (!this.JYmwhgxlSjlKPbMsEQpymLWRbnxJ())
		{
			return false;
		}
		double num = this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.otIEGbHjkdkeBwTgPqatSfqnGHEtA;
		if (HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue)
		{
			num = MathTools.Max(num, this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.PpjyPtntcLJGsjupUifLeBJnJjjE);
		}
		return num >= (double)A_1 && (A_2 <= 0f || num < (double)(A_1 + A_2));
	}

	// Token: 0x060007EA RID: 2026 RVA: 0x0004A248 File Offset: 0x00048448
	public bool OUKkvfExPyLxXWvHeCHObpOGmaXy(float A_1)
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (A_1 <= 0f)
		{
			return this.KFIMEuieNQxWJOsgKxKMNnbJbgTN();
		}
		if (!this.JYmwhgxlSjlKPbMsEQpymLWRbnxJ())
		{
			return false;
		}
		if (!HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue)
		{
			ButtonStateRecorder afEdCtTrmeRTtvIkKfCpCdNicSEsA = this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.AfEdCtTrmeRTtvIkKfCpCdNicSEsA;
			return afEdCtTrmeRTtvIkKfCpCdNicSEsA.ztTMDlCdMYceCpwtAZCWVIjTvPth >= (double)A_1 && ReInput.unscaledTimePrev - afEdCtTrmeRTtvIkKfCpCdNicSEsA.HqdGWujRuqJHIJGFGXBcEiNXPFeR < (double)A_1;
		}
		ButtonStateRecorder afEdCtTrmeRTtvIkKfCpCdNicSEsA2 = this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.AfEdCtTrmeRTtvIkKfCpCdNicSEsA;
		ButtonStateRecorder flhgcxYdgSbNqspYWfNoayPpZmiQA = this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.FLHGCxYdgSbNqspYWfNoayPpZmiQA;
		return (afEdCtTrmeRTtvIkKfCpCdNicSEsA2.ztTMDlCdMYceCpwtAZCWVIjTvPth >= (double)A_1 || flhgcxYdgSbNqspYWfNoayPpZmiQA.ztTMDlCdMYceCpwtAZCWVIjTvPth >= (double)A_1) && ReInput.unscaledTimePrev - afEdCtTrmeRTtvIkKfCpCdNicSEsA2.HqdGWujRuqJHIJGFGXBcEiNXPFeR < (double)A_1 && ReInput.unscaledTimePrev - flhgcxYdgSbNqspYWfNoayPpZmiQA.HqdGWujRuqJHIJGFGXBcEiNXPFeR < (double)A_1;
	}

	// Token: 0x060007EB RID: 2027 RVA: 0x0001790B File Offset: 0x00015B0B
	public bool FsDvExluBzUYOzQNWcGZEUdSsadK(float A_1)
	{
		return this.FsDvExluBzUYOzQNWcGZEUdSsadK(A_1, 0f);
	}

	// Token: 0x060007EC RID: 2028 RVA: 0x0004A310 File Offset: 0x00048510
	public bool FsDvExluBzUYOzQNWcGZEUdSsadK(float A_1, float A_2)
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (A_1 < 0f)
		{
			A_1 = 0f;
		}
		if (!this.wvZASSfHxtfQjeUplRKNTQBafDQj())
		{
			return false;
		}
		if (!HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue)
		{
			double num = ReInput.unscaledTime - this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.AfEdCtTrmeRTtvIkKfCpCdNicSEsA.TCbxVQytoyuiptmJsVCvyIAWqAov;
			return num >= (double)A_1 && (A_2 <= 0f || num < (double)(A_1 + A_2));
		}
		double num2 = ReInput.unscaledTime - MathTools.Max(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.AfEdCtTrmeRTtvIkKfCpCdNicSEsA.TCbxVQytoyuiptmJsVCvyIAWqAov, this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.FLHGCxYdgSbNqspYWfNoayPpZmiQA.TCbxVQytoyuiptmJsVCvyIAWqAov);
		return num2 >= (double)A_1 && (A_2 <= 0f || num2 < (double)(A_1 + A_2));
	}

	// Token: 0x060007ED RID: 2029 RVA: 0x00017919 File Offset: 0x00015B19
	public bool TGoGUAiTdurlSIJAKfoczQyKrRcgB()
	{
		return this.CbmqqWAHdbKISmJuddOauabpwBiu(this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonShortPressTime, this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonShortPressExpiresIn);
	}

	// Token: 0x060007EE RID: 2030 RVA: 0x00017937 File Offset: 0x00015B37
	public bool GFmCjWarsjDRgJgoRNIpqZoYZbmgA()
	{
		return this.OUKkvfExPyLxXWvHeCHObpOGmaXy(this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonShortPressTime);
	}

	// Token: 0x060007EF RID: 2031 RVA: 0x0001794A File Offset: 0x00015B4A
	public bool yNGgjkrwAdhAmFnYukObAljdwBOJB()
	{
		return this.FsDvExluBzUYOzQNWcGZEUdSsadK(this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonShortPressTime, this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonShortPressExpiresIn);
	}

	// Token: 0x060007F0 RID: 2032 RVA: 0x00017968 File Offset: 0x00015B68
	public bool NqleGXiucIogTCTCjUJQCSgCUzNwB()
	{
		return this.CbmqqWAHdbKISmJuddOauabpwBiu(this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonLongPressTime, this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonLongPressExpiresIn);
	}

	// Token: 0x060007F1 RID: 2033 RVA: 0x00017986 File Offset: 0x00015B86
	public bool YVfiJoMHTnbeSKWNpopVgFAmImZeb()
	{
		return this.OUKkvfExPyLxXWvHeCHObpOGmaXy(this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonLongPressTime);
	}

	// Token: 0x060007F2 RID: 2034 RVA: 0x00017999 File Offset: 0x00015B99
	public bool QquEhLCkBbeVawwERQSBnmRZixqsA()
	{
		return this.FsDvExluBzUYOzQNWcGZEUdSsadK(this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonLongPressTime, this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonLongPressExpiresIn);
	}

	// Token: 0x060007F3 RID: 2035 RVA: 0x0004A3D4 File Offset: 0x000485D4
	public bool dQybRgTirzLpspuEjFnZflxMarCKA()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (!HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue)
		{
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.muyJUBNjfxqOGgfeOtQfzJWlERZeA.NVoGKiIYCkGeylTQpHurLOLZFlAOA;
		}
		return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.muyJUBNjfxqOGgfeOtQfzJWlERZeA.NVoGKiIYCkGeylTQpHurLOLZFlAOA || this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.qfLbLwXolmrTiMDgwcyzVfbYSXUe.NVoGKiIYCkGeylTQpHurLOLZFlAOA;
	}

	// Token: 0x060007F4 RID: 2036 RVA: 0x0004A43C File Offset: 0x0004863C
	public bool BgnjuXqmnVvyAKHsfvYDJZOaVlKC()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (!HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue)
		{
			return (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.esKDBuOwZYOfUgIkuNJlefdEeDvHA & ButtonStateFlags.On) > ButtonStateFlags.Off;
		}
		return (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.esKDBuOwZYOfUgIkuNJlefdEeDvHA & ButtonStateFlags.On) != ButtonStateFlags.Off || this.vhcdnwdpZeqPGHfXJDlbpHrmrUkj();
	}

	// Token: 0x060007F5 RID: 2037 RVA: 0x0004A494 File Offset: 0x00048694
	public double uWpTsUqIAdnSYmcnJRWLBnywPNHx()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return 0.0;
		}
		if (!HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue)
		{
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.otIEGbHjkdkeBwTgPqatSfqnGHEtA;
		}
		return MathTools.Max(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.otIEGbHjkdkeBwTgPqatSfqnGHEtA, this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.PpjyPtntcLJGsjupUifLeBJnJjjE);
	}

	// Token: 0x060007F6 RID: 2038 RVA: 0x0004A4F8 File Offset: 0x000486F8
	public double OUcJwrKYegsVUIWaquYWBYqYDNsd()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			this.ZpQMMbbDyrTMYezOcfTRdwBlfGMF();
		}
		if (!HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue)
		{
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uWVzQoAPdAAvLsOZsemtJxBbBQxkA;
		}
		return MathTools.Min(this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.uWVzQoAPdAAvLsOZsemtJxBbBQxkA, this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.DvnguiZUwEJLMOWEOHZCnwLTgkEY);
	}

	// Token: 0x060007F7 RID: 2039 RVA: 0x0004A558 File Offset: 0x00048758
	private bool KFIMEuieNQxWJOsgKxKMNnbJbgTN()
	{
		if (!HHUgoGscljksMCrhxeFKtowFweVp.HOFDMvkspYOSlLZuZxycEuVxZqKS.activateActionButtonsOnNegativeValue)
		{
			return (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.PXvQIySLtXCgpdsIucWYmFbzaRueA & ButtonStateFlags.Down) > ButtonStateFlags.Off;
		}
		return ((this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.PXvQIySLtXCgpdsIucWYmFbzaRueA & ButtonStateFlags.Down) != ButtonStateFlags.Off || (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.rgcBJokogGoZuRiXWLKjnhSASaeC & ButtonStateFlags.Down) != ButtonStateFlags.Off) && ((this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.PXvQIySLtXCgpdsIucWYmFbzaRueA & ButtonStateFlags.On) == ButtonStateFlags.Off || (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.PXvQIySLtXCgpdsIucWYmFbzaRueA & ButtonStateFlags.Down) != ButtonStateFlags.Off) && ((this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.rgcBJokogGoZuRiXWLKjnhSASaeC & ButtonStateFlags.On) == ButtonStateFlags.Off || (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.rgcBJokogGoZuRiXWLKjnhSASaeC & ButtonStateFlags.Down) != ButtonStateFlags.Off);
	}

	// Token: 0x060007F8 RID: 2040 RVA: 0x000179B7 File Offset: 0x00015BB7
	public bool mSYaCBXxrxcmCpuUVXrnmsIEBwYH()
	{
		return this.EIgTcAsUHvmXCCFZTudROdQYwLjO && (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.rgcBJokogGoZuRiXWLKjnhSASaeC & ButtonStateFlags.On) > ButtonStateFlags.Off;
	}

	// Token: 0x060007F9 RID: 2041 RVA: 0x000179D8 File Offset: 0x00015BD8
	public bool yUwAFVHVaxyGWcbVslevtEvPLOZcA()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.tQSBsYyHeEaeCxeYqWlJOeBpseey == null)
		{
			return this.NpebnCfGuwSbdFiUSknDuVRUXXBFA();
		}
		return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.tQSBsYyHeEaeCxeYqWlJOeBpseey.running;
	}

	// Token: 0x060007FA RID: 2042 RVA: 0x00017A17 File Offset: 0x00015C17
	public bool lRDMvuIThLAXmeslsfRMKYLRaGAj()
	{
		return this.EIgTcAsUHvmXCCFZTudROdQYwLjO && (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.rgcBJokogGoZuRiXWLKjnhSASaeC & ButtonStateFlags.Up) > ButtonStateFlags.Off;
	}

	// Token: 0x060007FB RID: 2043 RVA: 0x00017A38 File Offset: 0x00015C38
	public bool gaRDavqWyhpuhZVNVnyqGrYhbQYq()
	{
		return this.EIgTcAsUHvmXCCFZTudROdQYwLjO && this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.kgjLgCNGFNBCvYhdKxkBrdFynkLQ.zwTAgHflTUyfsLmcPPQuwsQgzmrUA;
	}

	// Token: 0x060007FC RID: 2044 RVA: 0x00017A59 File Offset: 0x00015C59
	public bool bAelivlpKnlYhGQpESsLcIklZXHA()
	{
		return this.EIgTcAsUHvmXCCFZTudROdQYwLjO && this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.kgjLgCNGFNBCvYhdKxkBrdFynkLQ.kVufrXiMgLbBlKVqlbsGcNXDvnCX;
	}

	// Token: 0x060007FD RID: 2045 RVA: 0x00017A7A File Offset: 0x00015C7A
	public bool PlbCLWZVyuKSQHSaWROjnCPFeHWQ()
	{
		return this.EIgTcAsUHvmXCCFZTudROdQYwLjO && this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.kgjLgCNGFNBCvYhdKxkBrdFynkLQ.rJEotALUZlfHhdyeIbljVaLREbpM;
	}

	// Token: 0x060007FE RID: 2046 RVA: 0x00017A9B File Offset: 0x00015C9B
	public bool axpimzQBBpWlXsHqUufCXPUqBrhI()
	{
		return this.axpimzQBBpWlXsHqUufCXPUqBrhI(0f);
	}

	// Token: 0x060007FF RID: 2047 RVA: 0x00017AA8 File Offset: 0x00015CA8
	public bool axpimzQBBpWlXsHqUufCXPUqBrhI(float A_1)
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (A_1 > 0f)
		{
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.FLHGCxYdgSbNqspYWfNoayPpZmiQA.kMPoWtKVukqciQkhwbnAdXHDmpqrA(A_1);
		}
		return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.kgjLgCNGFNBCvYhdKxkBrdFynkLQ.iekxyjWTAjRHMowOEPHZBHIwHZmf;
	}

	// Token: 0x06000800 RID: 2048 RVA: 0x00017AE8 File Offset: 0x00015CE8
	public bool qCpLSBjwmvtIplpzCtLFBMdiKMMb()
	{
		return this.qCpLSBjwmvtIplpzCtLFBMdiKMMb(0f);
	}

	// Token: 0x06000801 RID: 2049 RVA: 0x0004A608 File Offset: 0x00048808
	public bool qCpLSBjwmvtIplpzCtLFBMdiKMMb(float A_1)
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (!this.yUwAFVHVaxyGWcbVslevtEvPLOZcA())
		{
			return false;
		}
		if (A_1 > 0f)
		{
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.FLHGCxYdgSbNqspYWfNoayPpZmiQA.kMPoWtKVukqciQkhwbnAdXHDmpqrA(A_1);
		}
		return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.kgjLgCNGFNBCvYhdKxkBrdFynkLQ.iekxyjWTAjRHMowOEPHZBHIwHZmf;
	}

	// Token: 0x06000802 RID: 2050 RVA: 0x00017AF5 File Offset: 0x00015CF5
	public bool GARCpCVVDkRWUzwykupDQPvkMogx()
	{
		return this.GARCpCVVDkRWUzwykupDQPvkMogx(0f);
	}

	// Token: 0x06000803 RID: 2051 RVA: 0x0004A660 File Offset: 0x00048860
	public bool GARCpCVVDkRWUzwykupDQPvkMogx(float A_1)
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (!this.lRDMvuIThLAXmeslsfRMKYLRaGAj())
		{
			return false;
		}
		if (A_1 > 0f)
		{
			return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.FLHGCxYdgSbNqspYWfNoayPpZmiQA.qAkivsDgeVqhbUyldISSDesaDWPG(A_1);
		}
		return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.kgjLgCNGFNBCvYhdKxkBrdFynkLQ.spSYWAZPyaBsZhSiKAEKAqHtPlPs;
	}

	// Token: 0x06000804 RID: 2052 RVA: 0x00017B02 File Offset: 0x00015D02
	public bool ZWkgAjIzeleWHXopVJPFjrNisJXib(float A_1)
	{
		return this.ZWkgAjIzeleWHXopVJPFjrNisJXib(A_1, 0f);
	}

	// Token: 0x06000805 RID: 2053 RVA: 0x0004A6B8 File Offset: 0x000488B8
	public bool ZWkgAjIzeleWHXopVJPFjrNisJXib(float A_1, float A_2)
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (A_1 < 0f)
		{
			A_1 = 0f;
		}
		if (!this.mSYaCBXxrxcmCpuUVXrnmsIEBwYH())
		{
			return false;
		}
		double num = this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.PpjyPtntcLJGsjupUifLeBJnJjjE;
		return num >= (double)A_1 && (A_2 <= 0f || num < (double)(A_1 + A_2));
	}

	// Token: 0x06000806 RID: 2054 RVA: 0x0004A714 File Offset: 0x00048914
	public bool idobOaDIapqzkejoTvChFBiATXYxA(float A_1)
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (A_1 <= 0f)
		{
			return this.NpebnCfGuwSbdFiUSknDuVRUXXBFA();
		}
		if (!this.mSYaCBXxrxcmCpuUVXrnmsIEBwYH())
		{
			return false;
		}
		ButtonStateRecorder flhgcxYdgSbNqspYWfNoayPpZmiQA = this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.FLHGCxYdgSbNqspYWfNoayPpZmiQA;
		return flhgcxYdgSbNqspYWfNoayPpZmiQA.ztTMDlCdMYceCpwtAZCWVIjTvPth >= (double)A_1 && ReInput.unscaledTimePrev - flhgcxYdgSbNqspYWfNoayPpZmiQA.HqdGWujRuqJHIJGFGXBcEiNXPFeR < (double)A_1;
	}

	// Token: 0x06000807 RID: 2055 RVA: 0x00017B10 File Offset: 0x00015D10
	public bool zfeUUwsNdAjJGDftsosnfNWjByylc(float A_1)
	{
		return this.zfeUUwsNdAjJGDftsosnfNWjByylc(A_1, 0f);
	}

	// Token: 0x06000808 RID: 2056 RVA: 0x0004A774 File Offset: 0x00048974
	public bool zfeUUwsNdAjJGDftsosnfNWjByylc(float A_1, float A_2)
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return false;
		}
		if (A_1 < 0f)
		{
			A_1 = 0f;
		}
		if (!this.lRDMvuIThLAXmeslsfRMKYLRaGAj())
		{
			return false;
		}
		double num = ReInput.unscaledTime - this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.FLHGCxYdgSbNqspYWfNoayPpZmiQA.TCbxVQytoyuiptmJsVCvyIAWqAov;
		return num >= (double)A_1 && (A_2 <= 0f || num < (double)(A_1 + A_2));
	}

	// Token: 0x06000809 RID: 2057 RVA: 0x00017B1E File Offset: 0x00015D1E
	public bool lbTHqdFtzZexwlYmmXOpaXwAyaSJ()
	{
		return this.ZWkgAjIzeleWHXopVJPFjrNisJXib(this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonShortPressTime, this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonShortPressExpiresIn);
	}

	// Token: 0x0600080A RID: 2058 RVA: 0x00017B3C File Offset: 0x00015D3C
	public bool YwBHhlCpfbEVhadRWjhqTLeOoHyS()
	{
		return this.idobOaDIapqzkejoTvChFBiATXYxA(this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonShortPressTime);
	}

	// Token: 0x0600080B RID: 2059 RVA: 0x00017B4F File Offset: 0x00015D4F
	public bool ZEuimQXLwTRLXqlCkiBLhqVRVvFT()
	{
		return this.zfeUUwsNdAjJGDftsosnfNWjByylc(this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonShortPressTime, this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonShortPressExpiresIn);
	}

	// Token: 0x0600080C RID: 2060 RVA: 0x00017B6D File Offset: 0x00015D6D
	public bool UwvLjuwJpTdvLFEGXwtnCJNKSrsz()
	{
		return this.ZWkgAjIzeleWHXopVJPFjrNisJXib(this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonLongPressTime, this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonLongPressExpiresIn);
	}

	// Token: 0x0600080D RID: 2061 RVA: 0x00017B8B File Offset: 0x00015D8B
	public bool ZzXalBfuudvlJGudicYXVdSebycgb()
	{
		return this.idobOaDIapqzkejoTvChFBiATXYxA(this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonLongPressTime);
	}

	// Token: 0x0600080E RID: 2062 RVA: 0x00017B9E File Offset: 0x00015D9E
	public bool RDMccIxVSjdjnCqlhzbtIsPfVYcgA()
	{
		return this.zfeUUwsNdAjJGDftsosnfNWjByylc(this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonLongPressTime, this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonLongPressExpiresIn);
	}

	// Token: 0x0600080F RID: 2063 RVA: 0x00017BBC File Offset: 0x00015DBC
	public bool zkiUJLBGdUirnIZZWqPMLEytWvIh()
	{
		return this.EIgTcAsUHvmXCCFZTudROdQYwLjO && this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.qfLbLwXolmrTiMDgwcyzVfbYSXUe.NVoGKiIYCkGeylTQpHurLOLZFlAOA;
	}

	// Token: 0x06000810 RID: 2064 RVA: 0x00017BDD File Offset: 0x00015DDD
	public bool vhcdnwdpZeqPGHfXJDlbpHrmrUkj()
	{
		return this.EIgTcAsUHvmXCCFZTudROdQYwLjO && (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.mXdvtoPfhDMJVjfNocjznZrPBAKr & ButtonStateFlags.On) > ButtonStateFlags.Off;
	}

	// Token: 0x06000811 RID: 2065 RVA: 0x00017BFE File Offset: 0x00015DFE
	public double BYrgjbjUBypkvDFQEQuURAArTJiY()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			return 0.0;
		}
		return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.PpjyPtntcLJGsjupUifLeBJnJjjE;
	}

	// Token: 0x06000812 RID: 2066 RVA: 0x00017C22 File Offset: 0x00015E22
	public double NiOYyiWplNllxaoZXFElVwtWbUdfA()
	{
		if (!this.EIgTcAsUHvmXCCFZTudROdQYwLjO)
		{
			this.ZpQMMbbDyrTMYezOcfTRdwBlfGMF();
		}
		return this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.DvnguiZUwEJLMOWEOHZCnwLTgkEY;
	}

	// Token: 0x06000813 RID: 2067 RVA: 0x00017C42 File Offset: 0x00015E42
	private bool NpebnCfGuwSbdFiUSknDuVRUXXBFA()
	{
		return (this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.VRdhmsDTgHDxxhMhuNwmSoLJNySB.rgcBJokogGoZuRiXWLKjnhSASaeC & ButtonStateFlags.Down) > ButtonStateFlags.Off;
	}

	// Token: 0x06000814 RID: 2068 RVA: 0x0004A7DC File Offset: 0x000489DC
	public void NGbZUjZCuNacaQJqDDPXReMWMZDM()
	{
		for (int i = 0; i < this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.EvACroGDNDQSusebwItbQihMLBfJA.Length; i++)
		{
			this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.EvACroGDNDQSusebwItbQihMLBfJA[i].QjhyHPBHJbEeeJmYTsCbnGaXoKQe.Clear();
			this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.EvACroGDNDQSusebwItbQihMLBfJA[i].tQSBsYyHeEaeCxeYqWlJOeBpseey.Clear();
		}
	}

	// Token: 0x06000815 RID: 2069 RVA: 0x00017C59 File Offset: 0x00015E59
	internal InputActionEventData xNDvqdHuyuMhCRNoTEKCOsYHlsQU(UpdateLoopType A_1)
	{
		return new InputActionEventData(this, this.KQmbrMECOMiHTPKZaCzqyypWvGSMA, this.WGaCwMFnzJIRwKFtVSKYoRxdFCic, A_1);
	}

	// Token: 0x06000816 RID: 2070 RVA: 0x00017C6E File Offset: 0x00015E6E
	public IList<InputActionSourceData> apcQyEBpaPIYTZvOHQSsjcmdJsaO()
	{
		if (!this.LPuJUeorFUneQXUXyotEEnKSOspE)
		{
			this.FYLnkbTEuyUEMdgYwezriRoPCEhp();
		}
		return this.NixrVHzcTwxxHlvCCiegQPMQKwF;
	}

	// Token: 0x06000817 RID: 2071 RVA: 0x0004A830 File Offset: 0x00048A30
	public bool MbPBmxshHCOSUgiZEhJSYZHigtyg(ControllerType A_1)
	{
		if (!this.LPuJUeorFUneQXUXyotEEnKSOspE)
		{
			this.apcQyEBpaPIYTZvOHQSsjcmdJsaO();
		}
		for (int i = 0; i < this.gNsPgIPtDrHikzaeLBFWjMWHOsnX; i++)
		{
			if (this.RxDrNxNSyvppRbKaZLVfSOdVfNMHA[i].RSWmlfbhZHOlNoAFouVXPmljbOsJA.type == A_1)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000818 RID: 2072 RVA: 0x0004A878 File Offset: 0x00048A78
	public bool MbPBmxshHCOSUgiZEhJSYZHigtyg(ControllerType A_1, int A_2)
	{
		if (!this.LPuJUeorFUneQXUXyotEEnKSOspE)
		{
			this.apcQyEBpaPIYTZvOHQSsjcmdJsaO();
		}
		for (int i = 0; i < this.gNsPgIPtDrHikzaeLBFWjMWHOsnX; i++)
		{
			Controller rswmlfbhZHOlNoAFouVXPmljbOsJA = this.RxDrNxNSyvppRbKaZLVfSOdVfNMHA[i].RSWmlfbhZHOlNoAFouVXPmljbOsJA;
			if (rswmlfbhZHOlNoAFouVXPmljbOsJA.type == A_1 && rswmlfbhZHOlNoAFouVXPmljbOsJA.id == A_2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000819 RID: 2073 RVA: 0x0004A8C8 File Offset: 0x00048AC8
	public bool MbPBmxshHCOSUgiZEhJSYZHigtyg(Controller A_1)
	{
		if (!this.LPuJUeorFUneQXUXyotEEnKSOspE)
		{
			this.apcQyEBpaPIYTZvOHQSsjcmdJsaO();
		}
		for (int i = 0; i < this.gNsPgIPtDrHikzaeLBFWjMWHOsnX; i++)
		{
			if (this.RxDrNxNSyvppRbKaZLVfSOdVfNMHA[i].RSWmlfbhZHOlNoAFouVXPmljbOsJA == A_1)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600081A RID: 2074 RVA: 0x00017C84 File Offset: 0x00015E84
	internal void uaQAiMSRTNHttQZtFveCeMbunbih()
	{
		this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.uaQAiMSRTNHttQZtFveCeMbunbih();
	}

	// Token: 0x0600081B RID: 2075 RVA: 0x00017C91 File Offset: 0x00015E91
	private void xMDutPRarjSykMyhDsCwGeTEIhSW()
	{
		if (this.GzpCuJNDEFlQrWAfbMJVezeYmpqT == HHUgoGscljksMCrhxeFKtowFweVp.oRVNUgkBnLmQQxGWbDGJHWGxmBhQA.Disabled)
		{
			this.nqLquGbhJsjDldPtjCQPTvPrsEMt = true;
		}
		this.nchliSkmnuQcHAffQxKaOShLRaRr = HHUgoGscljksMCrhxeFKtowFweVp.oRVNUgkBnLmQQxGWbDGJHWGxmBhQA.Active;
		this.EIgTcAsUHvmXCCFZTudROdQYwLjO = true;
	}

	// Token: 0x0600081C RID: 2076 RVA: 0x00017CB1 File Offset: 0x00015EB1
	private void qwresUJGguFSoGtISFKYRTgZxJSJA(bool A_1)
	{
		this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.qwresUJGguFSoGtISFKYRTgZxJSJA();
		if (this.gNsPgIPtDrHikzaeLBFWjMWHOsnX > 0)
		{
			this.qkyhMkbNGdUJbInuAjKxahSrWdHj();
		}
		this.nchliSkmnuQcHAffQxKaOShLRaRr = (A_1 ? HHUgoGscljksMCrhxeFKtowFweVp.oRVNUgkBnLmQQxGWbDGJHWGxmBhQA.Idle : HHUgoGscljksMCrhxeFKtowFweVp.oRVNUgkBnLmQQxGWbDGJHWGxmBhQA.Disabled);
		this.EIgTcAsUHvmXCCFZTudROdQYwLjO = false;
	}

	// Token: 0x0600081D RID: 2077 RVA: 0x00017CE1 File Offset: 0x00015EE1
	private void ZpQMMbbDyrTMYezOcfTRdwBlfGMF()
	{
		this.WBvdbIWjnDvVhCMbkSVbNHPgBbiX.KxicVKTPQnFXDetMJfdEBYeaywGdc = HHUgoGscljksMCrhxeFKtowFweVp.taWidEuRhgNywGetdyZSJGZvgjcb;
	}

	// Token: 0x0600081E RID: 2078 RVA: 0x00017CF3 File Offset: 0x00015EF3
	private void qkyhMkbNGdUJbInuAjKxahSrWdHj()
	{
		this.gNsPgIPtDrHikzaeLBFWjMWHOsnX = 0;
		if (this.LPuJUeorFUneQXUXyotEEnKSOspE)
		{
			this.cJqeHNnFkOGSkCogkACtvHNQRqLO.Clear();
		}
	}

	// Token: 0x0600081F RID: 2079 RVA: 0x0004A908 File Offset: 0x00048B08
	private void velscsvgTaJZtgDvtvedTDLxMigf(Controller A_1, ControllerMap A_2, ActionElementMap A_3)
	{
		if (this.gNsPgIPtDrHikzaeLBFWjMWHOsnX + 1 > this.RxDrNxNSyvppRbKaZLVfSOdVfNMHA.Length)
		{
			this.qjjeIqXwnytgSLHMRszmClYiijRt();
		}
		JhpdQNjdGnKKlQSlIFbmXqCkBJkVA jhpdQNjdGnKKlQSlIFbmXqCkBJkVA = this.RxDrNxNSyvppRbKaZLVfSOdVfNMHA[this.gNsPgIPtDrHikzaeLBFWjMWHOsnX];
		jhpdQNjdGnKKlQSlIFbmXqCkBJkVA.BuBfMPigjoBkCpTaEmigdqnMWOUkA = true;
		jhpdQNjdGnKKlQSlIFbmXqCkBJkVA.RSWmlfbhZHOlNoAFouVXPmljbOsJA = A_1;
		jhpdQNjdGnKKlQSlIFbmXqCkBJkVA.hOlhIBolmMmsCcowOfkkCMsEhYxH = A_2;
		jhpdQNjdGnKKlQSlIFbmXqCkBJkVA.JCAEHmepPZPUPNoSSDwPfUThWOuB = A_3;
		this.gNsPgIPtDrHikzaeLBFWjMWHOsnX++;
	}

	// Token: 0x06000820 RID: 2080 RVA: 0x0004A964 File Offset: 0x00048B64
	private void qjjeIqXwnytgSLHMRszmClYiijRt()
	{
		ArrayTools.Expand<JhpdQNjdGnKKlQSlIFbmXqCkBJkVA>(ref this.RxDrNxNSyvppRbKaZLVfSOdVfNMHA, 4);
		int num = this.gNsPgIPtDrHikzaeLBFWjMWHOsnX + 4;
		for (int i = this.gNsPgIPtDrHikzaeLBFWjMWHOsnX; i < num; i++)
		{
			this.RxDrNxNSyvppRbKaZLVfSOdVfNMHA[i] = new JhpdQNjdGnKKlQSlIFbmXqCkBJkVA();
		}
	}

	// Token: 0x06000821 RID: 2081 RVA: 0x0004A9A4 File Offset: 0x00048BA4
	private void FYLnkbTEuyUEMdgYwezriRoPCEhp()
	{
		if (!this.LPuJUeorFUneQXUXyotEEnKSOspE)
		{
			this.LPuJUeorFUneQXUXyotEEnKSOspE = true;
		}
		for (int i = 0; i < this.gNsPgIPtDrHikzaeLBFWjMWHOsnX; i++)
		{
			this.cJqeHNnFkOGSkCogkACtvHNQRqLO.Add(new InputActionSourceData(this.RxDrNxNSyvppRbKaZLVfSOdVfNMHA[i]));
		}
	}

	// Token: 0x06000822 RID: 2082 RVA: 0x00017D0F File Offset: 0x00015F0F
	private static void kLKDIZMqaOiDMkzCMdpndfiAXcOTA(ref ButtonStateFlags A_0, ButtonStateFlags A_1)
	{
		if (A_0 == ButtonStateFlags.Off)
		{
			A_0 = A_1;
			return;
		}
		if ((A_1 & ButtonStateFlags.Down) == ButtonStateFlags.Off)
		{
			if ((A_1 & ButtonStateFlags.On) != ButtonStateFlags.Off)
			{
				A_0 = ButtonStateFlags.On;
			}
			return;
		}
		if ((A_0 & ButtonStateFlags.On) != ButtonStateFlags.Off && (A_0 & ButtonStateFlags.Down) == ButtonStateFlags.Off)
		{
			return;
		}
		A_0 = ButtonStateFlags.On | ButtonStateFlags.Down;
	}

	// Token: 0x04000632 RID: 1586
	internal readonly string cThpMIMwABeOIHYQbsAbNnnwbFLm;

	// Token: 0x04000633 RID: 1587
	internal readonly int WGaCwMFnzJIRwKFtVSKYoRxdFCic;

	// Token: 0x04000634 RID: 1588
	internal readonly int KQmbrMECOMiHTPKZaCzqyypWvGSMA;

	// Token: 0x04000635 RID: 1589
	private readonly int TJBlqEMqdAobgIXGnGqmmgxkkdye;

	// Token: 0x04000636 RID: 1590
	private InputBehavior pfdBrGfeARcNaLseTjJwfNfcAtOLb;

	// Token: 0x04000637 RID: 1591
	private HHUgoGscljksMCrhxeFKtowFweVp.oDjdHgeyWTuHRIbaxbZDzAqAVpiR WBvdbIWjnDvVhCMbkSVbNHPgBbiX;

	// Token: 0x04000638 RID: 1592
	private static ConfigVars HOFDMvkspYOSlLZuZxycEuVxZqKS;

	// Token: 0x04000639 RID: 1593
	private static HHUgoGscljksMCrhxeFKtowFweVp.oFLUVigEOoYZjIsRAxcaxruwvLTs JyTDvOTYiYDgPWDGrSeZMWFlBndB;

	// Token: 0x0400063A RID: 1594
	private static UpdateLoopType taWidEuRhgNywGetdyZSJGZvgjcb;

	// Token: 0x0400063B RID: 1595
	private static double ArobuAcpSviRbKzEUMpchASmGRJJA;

	// Token: 0x0400063C RID: 1596
	private static float hPvtopWHZUAjaGAYDndfkObvfAFhA;

	// Token: 0x0400063D RID: 1597
	private static uint NaGsRkvGwbCNkFCwJcWeZnPEkrFgA;

	// Token: 0x0400063E RID: 1598
	private float xcLYNknZWucisREoKitdADsgpsadA;

	// Token: 0x0400063F RID: 1599
	private float DXidolzXETsoVoHDMMaqiCWsgqJU;

	// Token: 0x04000640 RID: 1600
	private float hTGdpXlPkaBOZLdDMOEwjgWYhAuQ;

	// Token: 0x04000641 RID: 1601
	private float eThQSyZnzXrRhjvBJDMnHZAZqIHH;

	// Token: 0x04000642 RID: 1602
	private ButtonStateFlags EssmJtiqZrKEREFSWTQchyiTHxqQ;

	// Token: 0x04000643 RID: 1603
	private ButtonStateFlags zZHNpBDOAozFhJLoQqOOsrmdVVcR;

	// Token: 0x04000644 RID: 1604
	private float VxRavQNKYgCEnHafVSbQaxGDbaYN;

	// Token: 0x04000645 RID: 1605
	private bool OIqMqdMNgUMpGKzLDOiMoDZygBKI;

	// Token: 0x04000646 RID: 1606
	private AxisCoordinateMode ymaXxMhAqHCUhLVQkbuBiNbFZVFQ;

	// Token: 0x04000647 RID: 1607
	private AxisCoordinateMode yZLYPKvACFzXLkPkAErERkRklZwo;

	// Token: 0x04000648 RID: 1608
	private readonly JhpdQNjdGnKKlQSlIFbmXqCkBJkVA YszHvUJlUxwxPsiKvgAFOcQbRDzi = new JhpdQNjdGnKKlQSlIFbmXqCkBJkVA();

	// Token: 0x04000649 RID: 1609
	private uint JPItTYoqsHJJObiVGGhkKGvzddOUA;

	// Token: 0x0400064A RID: 1610
	private uint jkzNQtHlqdfnHBajsHepufjcOjCHb;

	// Token: 0x0400064B RID: 1611
	private bool nqLquGbhJsjDldPtjCQPTvPrsEMt;

	// Token: 0x0400064C RID: 1612
	private HHUgoGscljksMCrhxeFKtowFweVp.oRVNUgkBnLmQQxGWbDGJHWGxmBhQA GzpCuJNDEFlQrWAfbMJVezeYmpqT;

	// Token: 0x0400064D RID: 1613
	private const int QEZWiBUXshLIarPFGVXGfztkwAQh = 4;

	// Token: 0x0400064E RID: 1614
	private int gNsPgIPtDrHikzaeLBFWjMWHOsnX;

	// Token: 0x0400064F RID: 1615
	private JhpdQNjdGnKKlQSlIFbmXqCkBJkVA[] RxDrNxNSyvppRbKaZLVfSOdVfNMHA;

	// Token: 0x04000650 RID: 1616
	private List<InputActionSourceData> cJqeHNnFkOGSkCogkACtvHNQRqLO;

	// Token: 0x04000651 RID: 1617
	private ReadOnlyCollection<InputActionSourceData> NixrVHzcTwxxHlvCCiegQPMQKwF;

	// Token: 0x04000652 RID: 1618
	private bool LPuJUeorFUneQXUXyotEEnKSOspE;

	// Token: 0x04000653 RID: 1619
	internal bool EIgTcAsUHvmXCCFZTudROdQYwLjO;

	// Token: 0x04000654 RID: 1620
	internal HHUgoGscljksMCrhxeFKtowFweVp.oRVNUgkBnLmQQxGWbDGJHWGxmBhQA nchliSkmnuQcHAffQxKaOShLRaRr = HHUgoGscljksMCrhxeFKtowFweVp.oRVNUgkBnLmQQxGWbDGJHWGxmBhQA.Disabled;

	// Token: 0x04000655 RID: 1621
	internal static readonly qHJVPOhKZcBxaZeivjQaaDvOEwWK EjsoVHsHILlBWcFckViIXeCAffre = new qHJVPOhKZcBxaZeivjQaaDvOEwWK();

	// Token: 0x020000F2 RID: 242
	internal enum oRVNUgkBnLmQQxGWbDGJHWGxmBhQA
	{
		// Token: 0x04000657 RID: 1623
		Active,
		// Token: 0x04000658 RID: 1624
		Idle,
		// Token: 0x04000659 RID: 1625
		Disabled
	}

	// Token: 0x020000F3 RID: 243
	private class oDjdHgeyWTuHRIbaxbZDzAqAVpiR
	{
		// Token: 0x17000281 RID: 641
		// (set) Token: 0x06000823 RID: 2083 RVA: 0x00017D37 File Offset: 0x00015F37
		internal UpdateLoopType KxicVKTPQnFXDetMJfdEBYeaywGdc
		{
			set
			{
				this.hkiZjHxwdfxkUuPzzdczkVNkQyIHA = this.ilqBRPptYqpLxmvRvJCYOftcdQneA[(int)value];
				this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = this.EvACroGDNDQSusebwItbQihMLBfJA[this.hkiZjHxwdfxkUuPzzdczkVNkQyIHA];
			}
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0004A9EC File Offset: 0x00048BEC
		internal oDjdHgeyWTuHRIbaxbZDzAqAVpiR(UpdateLoopSetting A_1, InputBehavior A_2)
		{
			this.ilqBRPptYqpLxmvRvJCYOftcdQneA = new int[3];
			ArrayTools.Fill<int>(this.ilqBRPptYqpLxmvRvJCYOftcdQneA, -1);
			int num = 0;
			using (TempListPool.TList<UpdateLoopType> tlist = TempListPool.GetTList<UpdateLoopType>(3))
			{
				List<UpdateLoopType> list = tlist.list;
				EnumConverter.ToUpdateLoopTypes(A_1, list);
				for (int i = 0; i < list.Count; i++)
				{
					this.ilqBRPptYqpLxmvRvJCYOftcdQneA[(int)list[i]] = num;
					num++;
				}
			}
			this.EvACroGDNDQSusebwItbQihMLBfJA = new HHUgoGscljksMCrhxeFKtowFweVp.oDjdHgeyWTuHRIbaxbZDzAqAVpiR.kJUuHgYllqAtzAlEyfwtZNsyVvHHA[num];
			for (int j = 0; j < num; j++)
			{
				this.EvACroGDNDQSusebwItbQihMLBfJA[j] = new HHUgoGscljksMCrhxeFKtowFweVp.oDjdHgeyWTuHRIbaxbZDzAqAVpiR.kJUuHgYllqAtzAlEyfwtZNsyVvHHA(A_2);
			}
			this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = this.EvACroGDNDQSusebwItbQihMLBfJA[0];
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x0004AAA8 File Offset: 0x00048CA8
		internal bool snMpGqYzpOlahbmwudNnguJLykPY()
		{
			for (int i = 0; i < 3; i++)
			{
				if (this.ilqBRPptYqpLxmvRvJCYOftcdQneA[i] >= 0 && !this.EvACroGDNDQSusebwItbQihMLBfJA[this.ilqBRPptYqpLxmvRvJCYOftcdQneA[i]].snMpGqYzpOlahbmwudNnguJLykPY())
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x0004AAE8 File Offset: 0x00048CE8
		internal void uaQAiMSRTNHttQZtFveCeMbunbih()
		{
			for (int i = 0; i < this.EvACroGDNDQSusebwItbQihMLBfJA.Length; i++)
			{
				this.EvACroGDNDQSusebwItbQihMLBfJA[i].zAxgrLcbVrOsnhpvrdgjdrogITRN();
			}
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0004AB18 File Offset: 0x00048D18
		internal void qwresUJGguFSoGtISFKYRTgZxJSJA()
		{
			for (int i = 0; i < this.EvACroGDNDQSusebwItbQihMLBfJA.Length; i++)
			{
				this.EvACroGDNDQSusebwItbQihMLBfJA[i].qwresUJGguFSoGtISFKYRTgZxJSJA();
			}
		}

		// Token: 0x0400065A RID: 1626
		public HHUgoGscljksMCrhxeFKtowFweVp.oDjdHgeyWTuHRIbaxbZDzAqAVpiR.kJUuHgYllqAtzAlEyfwtZNsyVvHHA[] EvACroGDNDQSusebwItbQihMLBfJA;

		// Token: 0x0400065B RID: 1627
		private readonly int[] ilqBRPptYqpLxmvRvJCYOftcdQneA;

		// Token: 0x0400065C RID: 1628
		private int hkiZjHxwdfxkUuPzzdczkVNkQyIHA;

		// Token: 0x0400065D RID: 1629
		internal HHUgoGscljksMCrhxeFKtowFweVp.oDjdHgeyWTuHRIbaxbZDzAqAVpiR.kJUuHgYllqAtzAlEyfwtZNsyVvHHA VRdhmsDTgHDxxhMhuNwmSoLJNySB;

		// Token: 0x020000F4 RID: 244
		internal class kJUuHgYllqAtzAlEyfwtZNsyVvHHA
		{
			// Token: 0x17000282 RID: 642
			// (get) Token: 0x06000828 RID: 2088 RVA: 0x00017D5A File Offset: 0x00015F5A
			internal double otIEGbHjkdkeBwTgPqatSfqnGHEtA
			{
				get
				{
					return this.AfEdCtTrmeRTtvIkKfCpCdNicSEsA.ztTMDlCdMYceCpwtAZCWVIjTvPth;
				}
			}

			// Token: 0x17000283 RID: 643
			// (get) Token: 0x06000829 RID: 2089 RVA: 0x00017D67 File Offset: 0x00015F67
			internal double uWVzQoAPdAAvLsOZsemtJxBbBQxkA
			{
				get
				{
					return this.AfEdCtTrmeRTtvIkKfCpCdNicSEsA.wSnqDakDgvEezAyBGqBuULKFpgId;
				}
			}

			// Token: 0x17000284 RID: 644
			// (get) Token: 0x0600082A RID: 2090 RVA: 0x00017D74 File Offset: 0x00015F74
			internal double PpjyPtntcLJGsjupUifLeBJnJjjE
			{
				get
				{
					return this.FLHGCxYdgSbNqspYWfNoayPpZmiQA.ztTMDlCdMYceCpwtAZCWVIjTvPth;
				}
			}

			// Token: 0x17000285 RID: 645
			// (get) Token: 0x0600082B RID: 2091 RVA: 0x00017D81 File Offset: 0x00015F81
			internal double DvnguiZUwEJLMOWEOHZCnwLTgkEY
			{
				get
				{
					return this.FLHGCxYdgSbNqspYWfNoayPpZmiQA.wSnqDakDgvEezAyBGqBuULKFpgId;
				}
			}

			// Token: 0x17000286 RID: 646
			// (get) Token: 0x0600082C RID: 2092 RVA: 0x0004AB48 File Offset: 0x00048D48
			internal double GLlWhAYeIduDIIeCKKYzPAYtgNlA
			{
				get
				{
					if (this.wkiEFCPFgHHJLNGSVdtGaxVDIkcL == 0f && this.uFIMvfbfOfevUiGPfIyJWWPFFaMTA == 0f)
					{
						return 0.0;
					}
					double num = HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA - this.HEJcPsITatKgdIwuFxymqsQmLlNec;
					if (num < 0.0)
					{
						num = 0.0;
					}
					return num;
				}
			}

			// Token: 0x17000287 RID: 647
			// (get) Token: 0x0600082D RID: 2093 RVA: 0x0004ABA0 File Offset: 0x00048DA0
			internal double RTNGnMGNVnEfGGPcIsFRHsyIVfQO
			{
				get
				{
					if (this.wkiEFCPFgHHJLNGSVdtGaxVDIkcL != 0f || this.uFIMvfbfOfevUiGPfIyJWWPFFaMTA != 0f)
					{
						return 0.0;
					}
					double num = HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA - this.HEJcPsITatKgdIwuFxymqsQmLlNec;
					if (num < 0.0)
					{
						num = 0.0;
					}
					return num;
				}
			}

			// Token: 0x17000288 RID: 648
			// (get) Token: 0x0600082E RID: 2094 RVA: 0x0004ABF8 File Offset: 0x00048DF8
			internal double pclKJwOZbcUVscmlMjYsPNaJypXK
			{
				get
				{
					if (this.wkiEFCPFgHHJLNGSVdtGaxVDIkcL == 0f && this.IkGAzUZydQfUWPpZiPCpViBDJOmp == 0f)
					{
						return 0.0;
					}
					double num = HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA - this.aFPaXiPutfYCoZSReIwdzdVruXQv;
					if (num < 0.0)
					{
						num = 0.0;
					}
					return num;
				}
			}

			// Token: 0x17000289 RID: 649
			// (get) Token: 0x0600082F RID: 2095 RVA: 0x0004AC50 File Offset: 0x00048E50
			internal double VyIqEEasOZYWrDsnGpIkVwTFgakX
			{
				get
				{
					if (this.wkiEFCPFgHHJLNGSVdtGaxVDIkcL != 0f || this.IkGAzUZydQfUWPpZiPCpViBDJOmp != 0f)
					{
						return 0.0;
					}
					double num = HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA - this.aFPaXiPutfYCoZSReIwdzdVruXQv;
					if (num < 0.0)
					{
						num = 0.0;
					}
					return num;
				}
			}

			// Token: 0x06000830 RID: 2096 RVA: 0x0004ACA8 File Offset: 0x00048EA8
			internal kJUuHgYllqAtzAlEyfwtZNsyVvHHA(InputBehavior A_1)
			{
				this.pfdBrGfeARcNaLseTjJwfNfcAtOLb = A_1;
				if (A_1.buttonDownBuffer > 0f)
				{
					this.QjhyHPBHJbEeeJmYTsCbnGaXoKQe = new TimerAbs((double)A_1.buttonDownBuffer);
					this.tQSBsYyHeEaeCxeYqWlJOeBpseey = new TimerAbs((double)A_1.buttonDownBuffer);
				}
				this.AfEdCtTrmeRTtvIkKfCpCdNicSEsA = new ButtonStateRecorder();
				this.FLHGCxYdgSbNqspYWfNoayPpZmiQA = new ButtonStateRecorder();
				this.mGIebwsVPRcNlfyQEVIzBxpuywJbA = new RMXUjiVCmjiKuroMjQFhwPeZwTYf(A_1.buttonDoublePressSpeed);
				this.kgjLgCNGFNBCvYhdKxkBrdFynkLQ = new RMXUjiVCmjiKuroMjQFhwPeZwTYf(A_1.buttonDoublePressSpeed);
				this.muyJUBNjfxqOGgfeOtQfzJWlERZeA = new OrtUcckqtXDLJCmmphgyHSgvPhPaA(A_1.buttonRepeatDelay, A_1.buttonRepeatRate);
				this.qfLbLwXolmrTiMDgwcyzVfbYSXUe = new OrtUcckqtXDLJCmmphgyHSgvPhPaA(A_1.buttonRepeatDelay, A_1.buttonRepeatRate);
				this.zAxgrLcbVrOsnhpvrdgjdrogITRN();
			}

			// Token: 0x06000831 RID: 2097 RVA: 0x0004AD6C File Offset: 0x00048F6C
			internal void CirGYMgzxVkqqzTNraKLhNfKaSUpA(double A_1)
			{
				if (this.wkiEFCPFgHHJLNGSVdtGaxVDIkcL != 0f || this.uFIMvfbfOfevUiGPfIyJWWPFFaMTA != 0f)
				{
					if (this.LNrtPShBrtkBhAjtCENvIXNClYroA == 0f && this.qmhpbAbvcJLLLUYxFjdbslgYelejA == 0f)
					{
						this.HEJcPsITatKgdIwuFxymqsQmLlNec = HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA;
					}
				}
				else if (this.LNrtPShBrtkBhAjtCENvIXNClYroA != 0f || this.qmhpbAbvcJLLLUYxFjdbslgYelejA != 0f)
				{
					this.HEJcPsITatKgdIwuFxymqsQmLlNec = HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA;
				}
				if (this.wkiEFCPFgHHJLNGSVdtGaxVDIkcL != 0f || this.IkGAzUZydQfUWPpZiPCpViBDJOmp != 0f)
				{
					if (this.LNrtPShBrtkBhAjtCENvIXNClYroA == 0f && this.JqXAZlHHhyTUTuoMTIPuciLguyZJb == 0f)
					{
						this.aFPaXiPutfYCoZSReIwdzdVruXQv = HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA;
						return;
					}
				}
				else if (this.LNrtPShBrtkBhAjtCENvIXNClYroA != 0f || this.JqXAZlHHhyTUTuoMTIPuciLguyZJb != 0f)
				{
					this.aFPaXiPutfYCoZSReIwdzdVruXQv = HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA;
				}
			}

			// Token: 0x06000832 RID: 2098 RVA: 0x0004AE44 File Offset: 0x00049044
			internal void WAruGOgYbtGhdxIbNbVnEmWvrkOqA()
			{
				if (this.LNrtPShBrtkBhAjtCENvIXNClYroA != this.wkiEFCPFgHHJLNGSVdtGaxVDIkcL)
				{
					this.LNrtPShBrtkBhAjtCENvIXNClYroA = this.wkiEFCPFgHHJLNGSVdtGaxVDIkcL;
				}
				if (this.esKDBuOwZYOfUgIkuNJlefdEeDvHA != this.PXvQIySLtXCgpdsIucWYmFbzaRueA)
				{
					this.esKDBuOwZYOfUgIkuNJlefdEeDvHA = this.PXvQIySLtXCgpdsIucWYmFbzaRueA;
				}
				if (this.mXdvtoPfhDMJVjfNocjznZrPBAKr != this.rgcBJokogGoZuRiXWLKjnhSASaeC)
				{
					this.mXdvtoPfhDMJVjfNocjznZrPBAKr = this.rgcBJokogGoZuRiXWLKjnhSASaeC;
				}
				if (this.qmhpbAbvcJLLLUYxFjdbslgYelejA != this.uFIMvfbfOfevUiGPfIyJWWPFFaMTA)
				{
					this.qmhpbAbvcJLLLUYxFjdbslgYelejA = this.uFIMvfbfOfevUiGPfIyJWWPFFaMTA;
				}
				if (this.JqXAZlHHhyTUTuoMTIPuciLguyZJb != this.IkGAzUZydQfUWPpZiPCpViBDJOmp)
				{
					this.JqXAZlHHhyTUTuoMTIPuciLguyZJb = this.IkGAzUZydQfUWPpZiPCpViBDJOmp;
				}
				if (this.MKLSpgBbVCFQlikipKQFarAzdgxL != this.VUAURzgYItUJxhbjSfthpVWNwKbC)
				{
					this.MKLSpgBbVCFQlikipKQFarAzdgxL = this.VUAURzgYItUJxhbjSfthpVWNwKbC;
				}
				if (this.VUAURzgYItUJxhbjSfthpVWNwKbC != AxisCoordinateMode.Absolute)
				{
					this.VUAURzgYItUJxhbjSfthpVWNwKbC = AxisCoordinateMode.Absolute;
				}
			}

			// Token: 0x06000833 RID: 2099 RVA: 0x00017D8E File Offset: 0x00015F8E
			internal void ZrzjUrzHXFolZuEkSZiBTjJAFWqiA()
			{
				if (this.QjhyHPBHJbEeeJmYTsCbnGaXoKQe != null)
				{
					this.QjhyHPBHJbEeeJmYTsCbnGaXoKQe.Update();
					this.tQSBsYyHeEaeCxeYqWlJOeBpseey.Update();
				}
			}

			// Token: 0x06000834 RID: 2100 RVA: 0x0004AEFC File Offset: 0x000490FC
			internal void JcmvUZHaNsLAYdGGecaTvjGPsSXL(bool A_1, bool A_2, bool A_3, bool A_4)
			{
				this.AfEdCtTrmeRTtvIkKfCpCdNicSEsA.mCOoPmlqmXBcfzoXPbliQNisdEYfA(A_1, A_2, HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA);
				this.FLHGCxYdgSbNqspYWfNoayPpZmiQA.mCOoPmlqmXBcfzoXPbliQNisdEYfA(A_3, A_4, HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA);
				float buttonDoublePressSpeed = this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonDoublePressSpeed;
				this.mGIebwsVPRcNlfyQEVIzBxpuywJbA.mCOoPmlqmXBcfzoXPbliQNisdEYfA(buttonDoublePressSpeed, A_1, A_2);
				this.kgjLgCNGFNBCvYhdKxkBrdFynkLQ.mCOoPmlqmXBcfzoXPbliQNisdEYfA(buttonDoublePressSpeed, A_3, A_4);
				float buttonRepeatDelay = this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonRepeatDelay;
				float buttonRepeatRate = this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonRepeatRate;
				this.muyJUBNjfxqOGgfeOtQfzJWlERZeA.mCOoPmlqmXBcfzoXPbliQNisdEYfA(A_1, A_2, buttonRepeatDelay, buttonRepeatRate, HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA);
				this.qfLbLwXolmrTiMDgwcyzVfbYSXUe.mCOoPmlqmXBcfzoXPbliQNisdEYfA(A_3, A_4, buttonRepeatDelay, buttonRepeatRate, HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA);
			}

			// Token: 0x06000835 RID: 2101 RVA: 0x0004AF98 File Offset: 0x00049198
			internal bool snMpGqYzpOlahbmwudNnguJLykPY()
			{
				return HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA >= this.gsyDxHicwKNLOFECiSwdSRYPicfD + (double)this.pfdBrGfeARcNaLseTjJwfNfcAtOLb.buttonDoublePressSpeed + 2.0 * (double)HHUgoGscljksMCrhxeFKtowFweVp.hPvtopWHZUAjaGAYDndfkObvfAFhA && this.wkiEFCPFgHHJLNGSVdtGaxVDIkcL == 0f && this.LNrtPShBrtkBhAjtCENvIXNClYroA == 0f && this.PXvQIySLtXCgpdsIucWYmFbzaRueA != ButtonStateFlags.Off && this.esKDBuOwZYOfUgIkuNJlefdEeDvHA != ButtonStateFlags.Off && this.rgcBJokogGoZuRiXWLKjnhSASaeC != ButtonStateFlags.Off && this.mXdvtoPfhDMJVjfNocjznZrPBAKr != ButtonStateFlags.Off && this.uFIMvfbfOfevUiGPfIyJWWPFFaMTA == 0f && this.qmhpbAbvcJLLLUYxFjdbslgYelejA == 0f && this.IkGAzUZydQfUWPpZiPCpViBDJOmp == 0f && this.JqXAZlHHhyTUTuoMTIPuciLguyZJb == 0f && (this.QjhyHPBHJbEeeJmYTsCbnGaXoKQe == null || !this.QjhyHPBHJbEeeJmYTsCbnGaXoKQe.running) && (this.tQSBsYyHeEaeCxeYqWlJOeBpseey == null || !this.tQSBsYyHeEaeCxeYqWlJOeBpseey.running);
			}

			// Token: 0x06000836 RID: 2102 RVA: 0x00017DB0 File Offset: 0x00015FB0
			internal void ufGJQwjyjXQOrHdZfNHrNFKQSggW()
			{
				this.PXvQIySLtXCgpdsIucWYmFbzaRueA &= ~ButtonStateFlags.Down;
				this.rgcBJokogGoZuRiXWLKjnhSASaeC &= ~ButtonStateFlags.Down;
			}

			// Token: 0x06000837 RID: 2103 RVA: 0x0004B084 File Offset: 0x00049284
			internal void qwresUJGguFSoGtISFKYRTgZxJSJA()
			{
				if (this.wkiEFCPFgHHJLNGSVdtGaxVDIkcL != 0f || this.uFIMvfbfOfevUiGPfIyJWWPFFaMTA != 0f)
				{
					this.HEJcPsITatKgdIwuFxymqsQmLlNec = HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA;
				}
				if (this.wkiEFCPFgHHJLNGSVdtGaxVDIkcL != 0f || this.IkGAzUZydQfUWPpZiPCpViBDJOmp != 0f)
				{
					this.aFPaXiPutfYCoZSReIwdzdVruXQv = HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA;
				}
				this.wkiEFCPFgHHJLNGSVdtGaxVDIkcL = 0f;
				this.LNrtPShBrtkBhAjtCENvIXNClYroA = 0f;
				this.VUAURzgYItUJxhbjSfthpVWNwKbC = AxisCoordinateMode.Absolute;
				this.PXvQIySLtXCgpdsIucWYmFbzaRueA = ButtonStateFlags.Off;
				this.esKDBuOwZYOfUgIkuNJlefdEeDvHA = ButtonStateFlags.Off;
				this.rgcBJokogGoZuRiXWLKjnhSASaeC = ButtonStateFlags.Off;
				this.mXdvtoPfhDMJVjfNocjznZrPBAKr = ButtonStateFlags.Off;
				this.uFIMvfbfOfevUiGPfIyJWWPFFaMTA = 0f;
				this.qmhpbAbvcJLLLUYxFjdbslgYelejA = 0f;
				this.IkGAzUZydQfUWPpZiPCpViBDJOmp = 0f;
				this.JqXAZlHHhyTUTuoMTIPuciLguyZJb = 0f;
				if (this.QjhyHPBHJbEeeJmYTsCbnGaXoKQe != null)
				{
					this.QjhyHPBHJbEeeJmYTsCbnGaXoKQe.Clear();
					this.tQSBsYyHeEaeCxeYqWlJOeBpseey.Clear();
				}
				this.mGIebwsVPRcNlfyQEVIzBxpuywJbA.uaQAiMSRTNHttQZtFveCeMbunbih();
				this.kgjLgCNGFNBCvYhdKxkBrdFynkLQ.uaQAiMSRTNHttQZtFveCeMbunbih();
				this.AfEdCtTrmeRTtvIkKfCpCdNicSEsA.qwresUJGguFSoGtISFKYRTgZxJSJA(HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA);
				this.FLHGCxYdgSbNqspYWfNoayPpZmiQA.qwresUJGguFSoGtISFKYRTgZxJSJA(HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA);
				this.muyJUBNjfxqOGgfeOtQfzJWlERZeA.uaQAiMSRTNHttQZtFveCeMbunbih();
				this.qfLbLwXolmrTiMDgwcyzVfbYSXUe.uaQAiMSRTNHttQZtFveCeMbunbih();
				this.RRRvemuluOaJZEfUodAlIkqPpqkmA.XAirnyQMgVEOfKycQSuOAyFtPbzG();
			}

			// Token: 0x06000838 RID: 2104 RVA: 0x00017DD0 File Offset: 0x00015FD0
			internal void zAxgrLcbVrOsnhpvrdgjdrogITRN()
			{
				this.qwresUJGguFSoGtISFKYRTgZxJSJA();
				this.AfEdCtTrmeRTtvIkKfCpCdNicSEsA.uaQAiMSRTNHttQZtFveCeMbunbih();
				this.FLHGCxYdgSbNqspYWfNoayPpZmiQA.uaQAiMSRTNHttQZtFveCeMbunbih();
				this.HEJcPsITatKgdIwuFxymqsQmLlNec = HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA;
				this.aFPaXiPutfYCoZSReIwdzdVruXQv = HHUgoGscljksMCrhxeFKtowFweVp.ArobuAcpSviRbKzEUMpchASmGRJJA;
			}

			// Token: 0x0400065E RID: 1630
			internal double gsyDxHicwKNLOFECiSwdSRYPicfD;

			// Token: 0x0400065F RID: 1631
			private InputBehavior pfdBrGfeARcNaLseTjJwfNfcAtOLb;

			// Token: 0x04000660 RID: 1632
			internal float wkiEFCPFgHHJLNGSVdtGaxVDIkcL;

			// Token: 0x04000661 RID: 1633
			internal float LNrtPShBrtkBhAjtCENvIXNClYroA;

			// Token: 0x04000662 RID: 1634
			internal AxisCoordinateMode VUAURzgYItUJxhbjSfthpVWNwKbC;

			// Token: 0x04000663 RID: 1635
			internal AxisCoordinateMode MKLSpgBbVCFQlikipKQFarAzdgxL;

			// Token: 0x04000664 RID: 1636
			internal ButtonStateFlags PXvQIySLtXCgpdsIucWYmFbzaRueA;

			// Token: 0x04000665 RID: 1637
			internal ButtonStateFlags esKDBuOwZYOfUgIkuNJlefdEeDvHA;

			// Token: 0x04000666 RID: 1638
			internal ButtonStateFlags rgcBJokogGoZuRiXWLKjnhSASaeC;

			// Token: 0x04000667 RID: 1639
			internal ButtonStateFlags mXdvtoPfhDMJVjfNocjznZrPBAKr;

			// Token: 0x04000668 RID: 1640
			internal float uFIMvfbfOfevUiGPfIyJWWPFFaMTA;

			// Token: 0x04000669 RID: 1641
			internal float qmhpbAbvcJLLLUYxFjdbslgYelejA;

			// Token: 0x0400066A RID: 1642
			internal float IkGAzUZydQfUWPpZiPCpViBDJOmp;

			// Token: 0x0400066B RID: 1643
			internal float JqXAZlHHhyTUTuoMTIPuciLguyZJb;

			// Token: 0x0400066C RID: 1644
			private double HEJcPsITatKgdIwuFxymqsQmLlNec;

			// Token: 0x0400066D RID: 1645
			private double aFPaXiPutfYCoZSReIwdzdVruXQv;

			// Token: 0x0400066E RID: 1646
			internal RMXUjiVCmjiKuroMjQFhwPeZwTYf mGIebwsVPRcNlfyQEVIzBxpuywJbA;

			// Token: 0x0400066F RID: 1647
			internal RMXUjiVCmjiKuroMjQFhwPeZwTYf kgjLgCNGFNBCvYhdKxkBrdFynkLQ;

			// Token: 0x04000670 RID: 1648
			internal ButtonStateRecorder AfEdCtTrmeRTtvIkKfCpCdNicSEsA;

			// Token: 0x04000671 RID: 1649
			internal ButtonStateRecorder FLHGCxYdgSbNqspYWfNoayPpZmiQA;

			// Token: 0x04000672 RID: 1650
			internal OrtUcckqtXDLJCmmphgyHSgvPhPaA muyJUBNjfxqOGgfeOtQfzJWlERZeA;

			// Token: 0x04000673 RID: 1651
			internal OrtUcckqtXDLJCmmphgyHSgvPhPaA qfLbLwXolmrTiMDgwcyzVfbYSXUe;

			// Token: 0x04000674 RID: 1652
			internal TimerAbs QjhyHPBHJbEeeJmYTsCbnGaXoKQe;

			// Token: 0x04000675 RID: 1653
			internal TimerAbs tQSBsYyHeEaeCxeYqWlJOeBpseey;

			// Token: 0x04000676 RID: 1654
			internal readonly JhpdQNjdGnKKlQSlIFbmXqCkBJkVA RRRvemuluOaJZEfUodAlIkqPpqkmA = new JhpdQNjdGnKKlQSlIFbmXqCkBJkVA();
		}
	}

	// Token: 0x020000F5 RID: 245
	private class oFLUVigEOoYZjIsRAxcaxruwvLTs
	{
		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x00017E04 File Offset: 0x00016004
		internal HHUgoGscljksMCrhxeFKtowFweVp.oFLUVigEOoYZjIsRAxcaxruwvLTs.jzkslzfkfgBzcbfSVAquVhvvyLcw VRdhmsDTgHDxxhMhuNwmSoLJNySB
		{
			get
			{
				return this.KzaWIDyLEPJuUJaMjLzoNNZmSNyw;
			}
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x0004B1B8 File Offset: 0x000493B8
		internal oFLUVigEOoYZjIsRAxcaxruwvLTs(UpdateLoopSetting A_1)
		{
			this.KzaWIDyLEPJuUJaMjLzoNNZmSNyw = null;
			this.YUCfAreIdquXoBcCphMdKoWBeFuSA = new ADictionary<int, HHUgoGscljksMCrhxeFKtowFweVp.oFLUVigEOoYZjIsRAxcaxruwvLTs.jzkslzfkfgBzcbfSVAquVhvvyLcw>();
			using (TempListPool.TList<UpdateLoopType> tlist = TempListPool.GetTList<UpdateLoopType>(3))
			{
				List<UpdateLoopType> list = tlist.list;
				EnumConverter.ToUpdateLoopTypes(A_1, list);
				for (int i = 0; i < list.Count; i++)
				{
					HHUgoGscljksMCrhxeFKtowFweVp.oFLUVigEOoYZjIsRAxcaxruwvLTs.jzkslzfkfgBzcbfSVAquVhvvyLcw jzkslzfkfgBzcbfSVAquVhvvyLcw = new HHUgoGscljksMCrhxeFKtowFweVp.oFLUVigEOoYZjIsRAxcaxruwvLTs.jzkslzfkfgBzcbfSVAquVhvvyLcw();
					this.YUCfAreIdquXoBcCphMdKoWBeFuSA.Add((int)list[i], jzkslzfkfgBzcbfSVAquVhvvyLcw);
					if (this.KzaWIDyLEPJuUJaMjLzoNNZmSNyw == null)
					{
						this.KzaWIDyLEPJuUJaMjLzoNNZmSNyw = jzkslzfkfgBzcbfSVAquVhvvyLcw;
					}
				}
			}
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00017E0C File Offset: 0x0001600C
		internal void sMzIgxCaWnuthtAAuOevslEJdEPJ(UpdateLoopType A_1)
		{
			if (this.RumlBnNzCianczjvcSHqKkpzHJAZ != A_1)
			{
				this.RumlBnNzCianczjvcSHqKkpzHJAZ = A_1;
			}
			this.KzaWIDyLEPJuUJaMjLzoNNZmSNyw = this.YUCfAreIdquXoBcCphMdKoWBeFuSA[(int)A_1];
			this.KzaWIDyLEPJuUJaMjLzoNNZmSNyw.sMzIgxCaWnuthtAAuOevslEJdEPJ();
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00017E3B File Offset: 0x0001603B
		internal void lWvKTMoUfYKBzWkjOsIuiyMIrHHi()
		{
			this.KzaWIDyLEPJuUJaMjLzoNNZmSNyw.lWvKTMoUfYKBzWkjOsIuiyMIrHHi();
		}

		// Token: 0x04000677 RID: 1655
		private ADictionary<int, HHUgoGscljksMCrhxeFKtowFweVp.oFLUVigEOoYZjIsRAxcaxruwvLTs.jzkslzfkfgBzcbfSVAquVhvvyLcw> YUCfAreIdquXoBcCphMdKoWBeFuSA;

		// Token: 0x04000678 RID: 1656
		private HHUgoGscljksMCrhxeFKtowFweVp.oFLUVigEOoYZjIsRAxcaxruwvLTs.jzkslzfkfgBzcbfSVAquVhvvyLcw KzaWIDyLEPJuUJaMjLzoNNZmSNyw;

		// Token: 0x04000679 RID: 1657
		private UpdateLoopType RumlBnNzCianczjvcSHqKkpzHJAZ;

		// Token: 0x020000F6 RID: 246
		internal class jzkslzfkfgBzcbfSVAquVhvvyLcw
		{
			// Token: 0x0600083D RID: 2109 RVA: 0x00017E48 File Offset: 0x00016048
			internal void sMzIgxCaWnuthtAAuOevslEJdEPJ()
			{
				this.KqZyYqyFyZyzSmuCjpEVyJEwdzbF = ReInput.controllers.Mouse.screenPosition;
				this.tHAwRsTGCaxNapMvoPwNQducyHkd = this.KqZyYqyFyZyzSmuCjpEVyJEwdzbF - this.WHWcitosSeyvYyQTZnrlgfKlEfUiA;
			}

			// Token: 0x0600083E RID: 2110 RVA: 0x0004B248 File Offset: 0x00049448
			internal void lWvKTMoUfYKBzWkjOsIuiyMIrHHi()
			{
				this.WHWcitosSeyvYyQTZnrlgfKlEfUiA.x = this.KqZyYqyFyZyzSmuCjpEVyJEwdzbF.x;
				this.WHWcitosSeyvYyQTZnrlgfKlEfUiA.y = this.KqZyYqyFyZyzSmuCjpEVyJEwdzbF.y;
				this.WHWcitosSeyvYyQTZnrlgfKlEfUiA.z = this.KqZyYqyFyZyzSmuCjpEVyJEwdzbF.z;
			}

			// Token: 0x0400067A RID: 1658
			internal Vector3 KqZyYqyFyZyzSmuCjpEVyJEwdzbF;

			// Token: 0x0400067B RID: 1659
			internal Vector3 WHWcitosSeyvYyQTZnrlgfKlEfUiA;

			// Token: 0x0400067C RID: 1660
			internal Vector3 tHAwRsTGCaxNapMvoPwNQducyHkd;
		}
	}
}
