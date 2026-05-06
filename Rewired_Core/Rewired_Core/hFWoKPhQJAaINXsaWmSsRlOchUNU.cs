using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Rewired;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;

// Token: 0x02000025 RID: 37
internal class hFWoKPhQJAaINXsaWmSsRlOchUNU
{
	// Token: 0x060001B1 RID: 433 RVA: 0x000391B8 File Offset: 0x000373B8
	private void ghcFXaeluEzFoqotslqiBdlfTausB()
	{
		if (this.gndUKWRWorcSDOnRbQywHuwZeDut)
		{
			return;
		}
		IList<InputAction> list = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.awgibQsNQkkwTbSqCHvQUOcPBDnq;
		int num = ((list != null) ? list.Count : 0);
		this.hOHoXvMznikBttkMvjSdezmlUvVO = new AList<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT>[num + 1];
		this.sQNVTYMCqqHMGnOsWdcBjNwvHxzy = new int[ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.nHeQDdgapjDlGtMsHeOFbFPCqZFr + 1];
		ArrayTools.Populate<AList<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT>>(this.hOHoXvMznikBttkMvjSdezmlUvVO, 0, this.hOHoXvMznikBttkMvjSdezmlUvVO.Length, new Func<AList<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT>>(hFWoKPhQJAaINXsaWmSsRlOchUNU.JnMeGKqFhRtWGNKcaiizZlyLSQyf.<>9.VDHChNTdNqtfsToOfpDtbRtPEOcy));
		for (int i = 0; i < num; i++)
		{
			this.sQNVTYMCqqHMGnOsWdcBjNwvHxzy[list[i].id] = i;
		}
		this.ENWJCAetGpBthtPYtBriddkFpsyw = num;
		this.gndUKWRWorcSDOnRbQywHuwZeDut = true;
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x0003926C File Offset: 0x0003746C
	public void zowiMSzlnnOimQzyiLEsnWWBhXx(HHUgoGscljksMCrhxeFKtowFweVp A_1, UpdateLoopType A_2)
	{
		AList<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> alist = this.hOHoXvMznikBttkMvjSdezmlUvVO[this.sQNVTYMCqqHMGnOsWdcBjNwvHxzy[A_1.WGaCwMFnzJIRwKFtVSKYoRxdFCic]];
		for (int i = 0; i < 2; i++)
		{
			if (i == 1)
			{
				alist = this.hOHoXvMznikBttkMvjSdezmlUvVO[this.ENWJCAetGpBthtPYtBriddkFpsyw];
			}
			int count = alist._count;
			if (hFWoKPhQJAaINXsaWmSsRlOchUNU.LnrLIeiuOkolbMNCKHBxPFXleezz.Length < count)
			{
				hFWoKPhQJAaINXsaWmSsRlOchUNU.LnrLIeiuOkolbMNCKHBxPFXleezz = new hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT[count + 50];
			}
			if (count > 0)
			{
				Array.Copy(alist._items, hFWoKPhQJAaINXsaWmSsRlOchUNU.LnrLIeiuOkolbMNCKHBxPFXleezz, count);
			}
			for (int j = 0; j < count; j++)
			{
				hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT nylZGHwWZSeJpykJKQwPXHrSVcvT = hFWoKPhQJAaINXsaWmSsRlOchUNU.LnrLIeiuOkolbMNCKHBxPFXleezz[j];
				if (nylZGHwWZSeJpykJKQwPXHrSVcvT != null && (A_1.EIgTcAsUHvmXCCFZTudROdQYwLjO || nylZGHwWZSeJpykJKQwPXHrSVcvT.KExcbdOOVeKtmoORGdDtGihjHjXp) && nylZGHwWZSeJpykJKQwPXHrSVcvT.KxicVKTPQnFXDetMJfdEBYeaywGdc == A_2 && (nylZGHwWZSeJpykJKQwPXHrSVcvT.szhHqjawApbIhMzwTJMBMTZJnKSg < 0 || nylZGHwWZSeJpykJKQwPXHrSVcvT.szhHqjawApbIhMzwTJMBMTZJnKSg == A_1.WGaCwMFnzJIRwKFtVSKYoRxdFCic))
				{
					bool flag = false;
					InputActionEventType pibJOtppoAmAjxodWbZaxIUySTNX = nylZGHwWZSeJpykJKQwPXHrSVcvT.PibJOtppoAmAjxodWbZaxIUySTNX;
					switch (pibJOtppoAmAjxodWbZaxIUySTNX)
					{
					case InputActionEventType.Update:
						flag = true;
						break;
					case InputActionEventType.ButtonPressed:
						if (A_1.JYmwhgxlSjlKPbMsEQpymLWRbnxJ())
						{
							flag = true;
						}
						break;
					case InputActionEventType.ButtonUnpressed:
						if (!A_1.JYmwhgxlSjlKPbMsEQpymLWRbnxJ())
						{
							flag = true;
						}
						break;
					case InputActionEventType.ButtonJustPressed:
						if (A_1.QPXYQMTUZxAqmJSZFrkGuPimduWG())
						{
							flag = true;
						}
						break;
					case InputActionEventType.ButtonJustReleased:
						if (A_1.wvZASSfHxtfQjeUplRKNTQBafDQj())
						{
							flag = true;
						}
						break;
					case InputActionEventType.ButtonDoublePressed:
					{
						float num;
						nylZGHwWZSeJpykJKQwPXHrSVcvT.vvfqpcxDXWeKqbwNMrazwyfHFcUvA(0, out num);
						if (A_1.IKsCSeaRMdLSkvbkqSCoWlLKjbCQ(num))
						{
							flag = true;
						}
						break;
					}
					case InputActionEventType.ButtonJustDoublePressed:
					{
						float num2;
						nylZGHwWZSeJpykJKQwPXHrSVcvT.vvfqpcxDXWeKqbwNMrazwyfHFcUvA(0, out num2);
						if (A_1.qzMeMpfzhBMhLjoTwTztkFinHGWeA(num2))
						{
							flag = true;
						}
						break;
					}
					case InputActionEventType.ButtonPressedForTime:
					{
						float num3;
						if (!nylZGHwWZSeJpykJKQwPXHrSVcvT.vvfqpcxDXWeKqbwNMrazwyfHFcUvA(0, out num3))
						{
							goto IL_0651;
						}
						float num4;
						nylZGHwWZSeJpykJKQwPXHrSVcvT.vvfqpcxDXWeKqbwNMrazwyfHFcUvA(1, out num4);
						if (A_1.CbmqqWAHdbKISmJuddOauabpwBiu(num3, num4))
						{
							flag = true;
						}
						break;
					}
					case InputActionEventType.ButtonJustPressedForTime:
					{
						float num5;
						if (!nylZGHwWZSeJpykJKQwPXHrSVcvT.vvfqpcxDXWeKqbwNMrazwyfHFcUvA(0, out num5))
						{
							goto IL_0651;
						}
						if (A_1.OUKkvfExPyLxXWvHeCHObpOGmaXy(num5))
						{
							flag = true;
						}
						break;
					}
					case InputActionEventType.ButtonPressedForTimeJustReleased:
					{
						float num6;
						if (!nylZGHwWZSeJpykJKQwPXHrSVcvT.vvfqpcxDXWeKqbwNMrazwyfHFcUvA(0, out num6))
						{
							goto IL_0651;
						}
						float num7;
						nylZGHwWZSeJpykJKQwPXHrSVcvT.vvfqpcxDXWeKqbwNMrazwyfHFcUvA(1, out num7);
						if (A_1.FsDvExluBzUYOzQNWcGZEUdSsadK(num6, num7))
						{
							flag = true;
						}
						break;
					}
					case InputActionEventType.ButtonShortPressed:
						if (A_1.TGoGUAiTdurlSIJAKfoczQyKrRcgB())
						{
							flag = true;
						}
						break;
					case InputActionEventType.ButtonJustShortPressed:
						if (A_1.GFmCjWarsjDRgJgoRNIpqZoYZbmgA())
						{
							flag = true;
						}
						break;
					case InputActionEventType.ButtonShortPressJustReleased:
						if (A_1.yNGgjkrwAdhAmFnYukObAljdwBOJB())
						{
							flag = true;
						}
						break;
					case InputActionEventType.ButtonLongPressed:
						if (A_1.NqleGXiucIogTCTCjUJQCSgCUzNwB())
						{
							flag = true;
						}
						break;
					case InputActionEventType.ButtonJustLongPressed:
						if (A_1.YVfiJoMHTnbeSKWNpopVgFAmImZeb())
						{
							flag = true;
						}
						break;
					case InputActionEventType.ButtonLongPressJustReleased:
						if (A_1.QquEhLCkBbeVawwERQSBnmRZixqsA())
						{
							flag = true;
						}
						break;
					case InputActionEventType.ButtonRepeating:
						if (A_1.dQybRgTirzLpspuEjFnZflxMarCKA())
						{
							flag = true;
						}
						break;
					case InputActionEventType.NegativeButtonPressed:
						if (A_1.mSYaCBXxrxcmCpuUVXrnmsIEBwYH())
						{
							flag = true;
						}
						break;
					case InputActionEventType.NegativeButtonUnpressed:
						if (!A_1.mSYaCBXxrxcmCpuUVXrnmsIEBwYH())
						{
							flag = true;
						}
						break;
					case InputActionEventType.NegativeButtonJustPressed:
						if (A_1.yUwAFVHVaxyGWcbVslevtEvPLOZcA())
						{
							flag = true;
						}
						break;
					case InputActionEventType.NegativeButtonJustReleased:
						if (A_1.lRDMvuIThLAXmeslsfRMKYLRaGAj())
						{
							flag = true;
						}
						break;
					case InputActionEventType.NegativeButtonDoublePressed:
					{
						float num8;
						nylZGHwWZSeJpykJKQwPXHrSVcvT.vvfqpcxDXWeKqbwNMrazwyfHFcUvA(0, out num8);
						if (A_1.axpimzQBBpWlXsHqUufCXPUqBrhI(num8))
						{
							flag = true;
						}
						break;
					}
					case InputActionEventType.NegativeButtonJustDoublePressed:
					{
						float num9;
						nylZGHwWZSeJpykJKQwPXHrSVcvT.vvfqpcxDXWeKqbwNMrazwyfHFcUvA(0, out num9);
						if (A_1.qCpLSBjwmvtIplpzCtLFBMdiKMMb(num9))
						{
							flag = true;
						}
						break;
					}
					case InputActionEventType.NegativeButtonPressedForTime:
					{
						float num10;
						if (!nylZGHwWZSeJpykJKQwPXHrSVcvT.vvfqpcxDXWeKqbwNMrazwyfHFcUvA(0, out num10))
						{
							goto IL_0651;
						}
						float num11;
						nylZGHwWZSeJpykJKQwPXHrSVcvT.vvfqpcxDXWeKqbwNMrazwyfHFcUvA(1, out num11);
						if (A_1.ZWkgAjIzeleWHXopVJPFjrNisJXib(num10, num11))
						{
							flag = true;
						}
						break;
					}
					case InputActionEventType.NegativeButtonJustPressedForTime:
					{
						float num12;
						if (!nylZGHwWZSeJpykJKQwPXHrSVcvT.vvfqpcxDXWeKqbwNMrazwyfHFcUvA(0, out num12))
						{
							goto IL_0651;
						}
						if (A_1.idobOaDIapqzkejoTvChFBiATXYxA(num12))
						{
							flag = true;
						}
						break;
					}
					case InputActionEventType.NegativeButtonPressedForTimeJustReleased:
					{
						float num13;
						if (!nylZGHwWZSeJpykJKQwPXHrSVcvT.vvfqpcxDXWeKqbwNMrazwyfHFcUvA(0, out num13))
						{
							goto IL_0651;
						}
						float num14;
						nylZGHwWZSeJpykJKQwPXHrSVcvT.vvfqpcxDXWeKqbwNMrazwyfHFcUvA(1, out num14);
						if (A_1.zfeUUwsNdAjJGDftsosnfNWjByylc(num13, num14))
						{
							flag = true;
						}
						break;
					}
					case InputActionEventType.NegativeButtonShortPressed:
						if (A_1.lbTHqdFtzZexwlYmmXOpaXwAyaSJ())
						{
							flag = true;
						}
						break;
					case InputActionEventType.NegativeButtonJustShortPressed:
						if (A_1.YwBHhlCpfbEVhadRWjhqTLeOoHyS())
						{
							flag = true;
						}
						break;
					case InputActionEventType.NegativeButtonShortPressJustReleased:
						if (A_1.ZEuimQXLwTRLXqlCkiBLhqVRVvFT())
						{
							flag = true;
						}
						break;
					case InputActionEventType.NegativeButtonLongPressed:
						if (A_1.UwvLjuwJpTdvLFEGXwtnCJNKSrsz())
						{
							flag = true;
						}
						break;
					case InputActionEventType.NegativeButtonJustLongPressed:
						if (A_1.ZzXalBfuudvlJGudicYXVdSebycgb())
						{
							flag = true;
						}
						break;
					case InputActionEventType.NegativeButtonLongPressJustReleased:
						if (A_1.RDMccIxVSjdjnCqlhzbtIsPfVYcgA())
						{
							flag = true;
						}
						break;
					case InputActionEventType.NegativeButtonRepeating:
						if (A_1.zkiUJLBGdUirnIZZWqPMLEytWvIh())
						{
							flag = true;
						}
						break;
					case InputActionEventType.AxisActive:
						if (!MathTools.ApproximatelyZero(A_1.AOoRHvAtxDrZUOawYzhgfxUGtzLi()))
						{
							flag = true;
						}
						break;
					case InputActionEventType.AxisInactive:
						if (MathTools.ApproximatelyZero(A_1.AOoRHvAtxDrZUOawYzhgfxUGtzLi()))
						{
							flag = true;
						}
						break;
					case InputActionEventType.AxisRawActive:
						if (!MathTools.ApproximatelyZero(A_1.HDUVcQnAqxLjyZLnhIeWjqZFcbBmA()))
						{
							flag = true;
						}
						break;
					case InputActionEventType.AxisRawInactive:
						if (MathTools.ApproximatelyZero(A_1.HDUVcQnAqxLjyZLnhIeWjqZFcbBmA()))
						{
							flag = true;
						}
						break;
					case InputActionEventType.AxisActiveOrJustInactive:
						if (!MathTools.ApproximatelyZero(A_1.AOoRHvAtxDrZUOawYzhgfxUGtzLi()) || !MathTools.ApproximatelyZero(A_1.wYkkeewFhKqPTfknZryzsRxAGvHC()))
						{
							flag = true;
						}
						break;
					case InputActionEventType.AxisRawActiveOrJustInactive:
						if (!MathTools.ApproximatelyZero(A_1.HDUVcQnAqxLjyZLnhIeWjqZFcbBmA()) || !MathTools.ApproximatelyZero(A_1.GDnMjhbXSmlQqBJIhCZmcKhFuMhcA()))
						{
							flag = true;
						}
						break;
					default:
						switch (pibJOtppoAmAjxodWbZaxIUySTNX)
						{
						case InputActionEventType.ButtonDoublePressJustReleased:
						{
							float num15;
							nylZGHwWZSeJpykJKQwPXHrSVcvT.vvfqpcxDXWeKqbwNMrazwyfHFcUvA(0, out num15);
							if (A_1.hqOZkinpDjgwtHJJiGaPRvDjKUep(num15))
							{
								flag = true;
							}
							break;
						}
						case InputActionEventType.ButtonSinglePressed:
							if (A_1.IQuofRSljRorDzLGKhZWdaBgTDCPA())
							{
								flag = true;
							}
							break;
						case InputActionEventType.ButtonJustSinglePressed:
							if (A_1.NIKXMcerwGLOyYnzsylvJOUpMDPS())
							{
								flag = true;
							}
							break;
						case InputActionEventType.ButtonSinglePressJustReleased:
							if (A_1.QEijzJxGMsbDVacYfDRklBMzIJxZA())
							{
								flag = true;
							}
							break;
						default:
							switch (pibJOtppoAmAjxodWbZaxIUySTNX)
							{
							case InputActionEventType.NegativeButtonDoublePressJustReleased:
							{
								float num16;
								nylZGHwWZSeJpykJKQwPXHrSVcvT.vvfqpcxDXWeKqbwNMrazwyfHFcUvA(0, out num16);
								if (A_1.GARCpCVVDkRWUzwykupDQPvkMogx(num16))
								{
									flag = true;
								}
								break;
							}
							case InputActionEventType.NegativeButtonSinglePressed:
								if (A_1.gaRDavqWyhpuhZVNVnyqGrYhbQYq())
								{
									flag = true;
								}
								break;
							case InputActionEventType.NegativeButtonJustSinglePressed:
								if (A_1.bAelivlpKnlYhGQpESsLcIklZXHA())
								{
									flag = true;
								}
								break;
							case InputActionEventType.NegativeButtonSinglePressJustReleased:
								if (A_1.PlbCLWZVyuKSQHSaWROjnCPFeHWQ())
								{
									flag = true;
								}
								break;
							default:
								throw new NotImplementedException();
							}
							break;
						}
						break;
					}
					try
					{
						if (flag)
						{
							InputActionEventData inputActionEventData = A_1.xNDvqdHuyuMhCRNoTEKCOsYHlsQU(A_2);
							inputActionEventData.eventType = nylZGHwWZSeJpykJKQwPXHrSVcvT.PibJOtppoAmAjxodWbZaxIUySTNX;
							nylZGHwWZSeJpykJKQwPXHrSVcvT.jNnGJKHNSsiPYfmiTSLkeXpdMqfA.Invoke(inputActionEventData);
						}
					}
					catch (Exception ex)
					{
						ReInput.HandleCallbackException("Player input event callback", ex);
					}
				}
				IL_0651:;
			}
		}
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x000398F0 File Offset: 0x00037AF0
	public void OOfzIWcAQLfUxDTsomjCKRPYGigF(Action<InputActionEventData> A_1, UpdateLoopType A_2, InputActionEventType A_3, int A_4, object[] A_5)
	{
		if (!this.gndUKWRWorcSDOnRbQywHuwZeDut)
		{
			this.ghcFXaeluEzFoqotslqiBdlfTausB();
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT nylZGHwWZSeJpykJKQwPXHrSVcvT;
		try
		{
			if (A_4 > ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.nHeQDdgapjDlGtMsHeOFbFPCqZFr)
			{
				throw new ArgumentOutOfRangeException("Invalid Action Id " + A_4.ToString());
			}
			nylZGHwWZSeJpykJKQwPXHrSVcvT = new hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT(A_1, A_2, A_3, A_4, A_5);
		}
		catch (Exception ex)
		{
			Logger.LogWarning("Failed to add Input Event delegate. Reason: " + ex.Message);
			return;
		}
		if (A_4 < 0)
		{
			this.hOHoXvMznikBttkMvjSdezmlUvVO[this.ENWJCAetGpBthtPYtBriddkFpsyw].Add(nylZGHwWZSeJpykJKQwPXHrSVcvT);
		}
		else
		{
			this.hOHoXvMznikBttkMvjSdezmlUvVO[this.sQNVTYMCqqHMGnOsWdcBjNwvHxzy[A_4]].Add(nylZGHwWZSeJpykJKQwPXHrSVcvT);
		}
		this.PDSCqriuVruZSlVtqWkGfOmcMnuT();
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x000399A0 File Offset: 0x00037BA0
	public void OOfzIWcAQLfUxDTsomjCKRPYGigF(Action<InputActionEventData> A_1, UpdateLoopType A_2, InputActionEventType A_3, object[] A_4)
	{
		if (!this.gndUKWRWorcSDOnRbQywHuwZeDut)
		{
			this.ghcFXaeluEzFoqotslqiBdlfTausB();
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT nylZGHwWZSeJpykJKQwPXHrSVcvT;
		try
		{
			nylZGHwWZSeJpykJKQwPXHrSVcvT = new hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT(A_1, A_2, A_3, -1, A_4);
		}
		catch (Exception ex)
		{
			Logger.LogWarning("Failed to add Input Event delegate. Reason: " + ex.Message);
			return;
		}
		this.hOHoXvMznikBttkMvjSdezmlUvVO[this.ENWJCAetGpBthtPYtBriddkFpsyw].Add(nylZGHwWZSeJpykJKQwPXHrSVcvT);
		this.PDSCqriuVruZSlVtqWkGfOmcMnuT();
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x00039A0C File Offset: 0x00037C0C
	public void lnPqGQTqcqaULhQZyHHBRVbypAoW(Action<InputActionEventData> A_1)
	{
		hFWoKPhQJAaINXsaWmSsRlOchUNU.IehVydMYcIebTwxSEcAnJbCZPkWU iehVydMYcIebTwxSEcAnJbCZPkWU = new hFWoKPhQJAaINXsaWmSsRlOchUNU.IehVydMYcIebTwxSEcAnJbCZPkWU();
		iehVydMYcIebTwxSEcAnJbCZPkWU.jNnGJKHNSsiPYfmiTSLkeXpdMqfA = A_1;
		if (!this.gndUKWRWorcSDOnRbQywHuwZeDut)
		{
			return;
		}
		foreach (AList<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> alist in this.hOHoXvMznikBttkMvjSdezmlUvVO)
		{
			Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> predicate;
			if ((predicate = iehVydMYcIebTwxSEcAnJbCZPkWU.DKczbHfxgzbeJKhnZuhDSvYDffUV) == null)
			{
				predicate = (iehVydMYcIebTwxSEcAnJbCZPkWU.DKczbHfxgzbeJKhnZuhDSvYDffUV = new Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT>(iehVydMYcIebTwxSEcAnJbCZPkWU.hyMApzMSjoNwfWIPsKqGDwmtleph));
			}
			alist.RemoveAll(predicate);
		}
		this.PDSCqriuVruZSlVtqWkGfOmcMnuT();
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x00039A74 File Offset: 0x00037C74
	public void lnPqGQTqcqaULhQZyHHBRVbypAoW(Action<InputActionEventData> A_1, int A_2)
	{
		hFWoKPhQJAaINXsaWmSsRlOchUNU.edxXwLavhMKRBKQepuMuyZeBBBhB edxXwLavhMKRBKQepuMuyZeBBBhB = new hFWoKPhQJAaINXsaWmSsRlOchUNU.edxXwLavhMKRBKQepuMuyZeBBBhB();
		edxXwLavhMKRBKQepuMuyZeBBBhB.jNnGJKHNSsiPYfmiTSLkeXpdMqfA = A_1;
		edxXwLavhMKRBKQepuMuyZeBBBhB.szhHqjawApbIhMzwTJMBMTZJnKSg = A_2;
		if (!this.gndUKWRWorcSDOnRbQywHuwZeDut)
		{
			return;
		}
		if (edxXwLavhMKRBKQepuMuyZeBBBhB.szhHqjawApbIhMzwTJMBMTZJnKSg > ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.nHeQDdgapjDlGtMsHeOFbFPCqZFr)
		{
			return;
		}
		foreach (AList<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> alist in this.hOHoXvMznikBttkMvjSdezmlUvVO)
		{
			Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> predicate;
			if ((predicate = edxXwLavhMKRBKQepuMuyZeBBBhB.DKczbHfxgzbeJKhnZuhDSvYDffUV) == null)
			{
				predicate = (edxXwLavhMKRBKQepuMuyZeBBBhB.DKczbHfxgzbeJKhnZuhDSvYDffUV = new Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT>(edxXwLavhMKRBKQepuMuyZeBBBhB.hyMApzMSjoNwfWIPsKqGDwmtleph));
			}
			alist.RemoveAll(predicate);
		}
		this.PDSCqriuVruZSlVtqWkGfOmcMnuT();
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x00039AF4 File Offset: 0x00037CF4
	public void lnPqGQTqcqaULhQZyHHBRVbypAoW(Action<InputActionEventData> A_1, UpdateLoopType A_2)
	{
		hFWoKPhQJAaINXsaWmSsRlOchUNU.YPLDKiPmMUmhZZCrJSooMZLnhMsK ypldkiPmMUmhZZCrJSooMZLnhMsK = new hFWoKPhQJAaINXsaWmSsRlOchUNU.YPLDKiPmMUmhZZCrJSooMZLnhMsK();
		ypldkiPmMUmhZZCrJSooMZLnhMsK.jNnGJKHNSsiPYfmiTSLkeXpdMqfA = A_1;
		ypldkiPmMUmhZZCrJSooMZLnhMsK.KxicVKTPQnFXDetMJfdEBYeaywGdc = A_2;
		if (!this.gndUKWRWorcSDOnRbQywHuwZeDut)
		{
			return;
		}
		foreach (AList<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> alist in this.hOHoXvMznikBttkMvjSdezmlUvVO)
		{
			Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> predicate;
			if ((predicate = ypldkiPmMUmhZZCrJSooMZLnhMsK.DKczbHfxgzbeJKhnZuhDSvYDffUV) == null)
			{
				predicate = (ypldkiPmMUmhZZCrJSooMZLnhMsK.DKczbHfxgzbeJKhnZuhDSvYDffUV = new Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT>(ypldkiPmMUmhZZCrJSooMZLnhMsK.hyMApzMSjoNwfWIPsKqGDwmtleph));
			}
			alist.RemoveAll(predicate);
		}
		this.PDSCqriuVruZSlVtqWkGfOmcMnuT();
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x00039B64 File Offset: 0x00037D64
	public void lnPqGQTqcqaULhQZyHHBRVbypAoW(Action<InputActionEventData> A_1, InputActionEventType A_2)
	{
		hFWoKPhQJAaINXsaWmSsRlOchUNU.AlrVKTdqvHMmFlxYErDwQBQTfIJhA alrVKTdqvHMmFlxYErDwQBQTfIJhA = new hFWoKPhQJAaINXsaWmSsRlOchUNU.AlrVKTdqvHMmFlxYErDwQBQTfIJhA();
		alrVKTdqvHMmFlxYErDwQBQTfIJhA.jNnGJKHNSsiPYfmiTSLkeXpdMqfA = A_1;
		alrVKTdqvHMmFlxYErDwQBQTfIJhA.PibJOtppoAmAjxodWbZaxIUySTNX = A_2;
		if (!this.gndUKWRWorcSDOnRbQywHuwZeDut)
		{
			return;
		}
		foreach (AList<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> alist in this.hOHoXvMznikBttkMvjSdezmlUvVO)
		{
			Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> predicate;
			if ((predicate = alrVKTdqvHMmFlxYErDwQBQTfIJhA.DKczbHfxgzbeJKhnZuhDSvYDffUV) == null)
			{
				predicate = (alrVKTdqvHMmFlxYErDwQBQTfIJhA.DKczbHfxgzbeJKhnZuhDSvYDffUV = new Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT>(alrVKTdqvHMmFlxYErDwQBQTfIJhA.hyMApzMSjoNwfWIPsKqGDwmtleph));
			}
			alist.RemoveAll(predicate);
		}
		this.PDSCqriuVruZSlVtqWkGfOmcMnuT();
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x00039BD4 File Offset: 0x00037DD4
	public void lnPqGQTqcqaULhQZyHHBRVbypAoW(Action<InputActionEventData> A_1, UpdateLoopType A_2, int A_3)
	{
		hFWoKPhQJAaINXsaWmSsRlOchUNU.KKqZCrdMQbYdhunoDpiBBDWQbttW kkqZCrdMQbYdhunoDpiBBDWQbttW = new hFWoKPhQJAaINXsaWmSsRlOchUNU.KKqZCrdMQbYdhunoDpiBBDWQbttW();
		kkqZCrdMQbYdhunoDpiBBDWQbttW.jNnGJKHNSsiPYfmiTSLkeXpdMqfA = A_1;
		kkqZCrdMQbYdhunoDpiBBDWQbttW.KxicVKTPQnFXDetMJfdEBYeaywGdc = A_2;
		kkqZCrdMQbYdhunoDpiBBDWQbttW.szhHqjawApbIhMzwTJMBMTZJnKSg = A_3;
		if (!this.gndUKWRWorcSDOnRbQywHuwZeDut)
		{
			return;
		}
		if (kkqZCrdMQbYdhunoDpiBBDWQbttW.szhHqjawApbIhMzwTJMBMTZJnKSg > ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.nHeQDdgapjDlGtMsHeOFbFPCqZFr)
		{
			return;
		}
		foreach (AList<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> alist in this.hOHoXvMznikBttkMvjSdezmlUvVO)
		{
			Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> predicate;
			if ((predicate = kkqZCrdMQbYdhunoDpiBBDWQbttW.DKczbHfxgzbeJKhnZuhDSvYDffUV) == null)
			{
				predicate = (kkqZCrdMQbYdhunoDpiBBDWQbttW.DKczbHfxgzbeJKhnZuhDSvYDffUV = new Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT>(kkqZCrdMQbYdhunoDpiBBDWQbttW.hyMApzMSjoNwfWIPsKqGDwmtleph));
			}
			alist.RemoveAll(predicate);
		}
		this.PDSCqriuVruZSlVtqWkGfOmcMnuT();
	}

	// Token: 0x060001BA RID: 442 RVA: 0x00039C5C File Offset: 0x00037E5C
	public void lnPqGQTqcqaULhQZyHHBRVbypAoW(Action<InputActionEventData> A_1, UpdateLoopType A_2, InputActionEventType A_3, int A_4)
	{
		hFWoKPhQJAaINXsaWmSsRlOchUNU.XvzDtLJWxMQWmaWTlRmhmOdzGjcGA xvzDtLJWxMQWmaWTlRmhmOdzGjcGA = new hFWoKPhQJAaINXsaWmSsRlOchUNU.XvzDtLJWxMQWmaWTlRmhmOdzGjcGA();
		xvzDtLJWxMQWmaWTlRmhmOdzGjcGA.jNnGJKHNSsiPYfmiTSLkeXpdMqfA = A_1;
		xvzDtLJWxMQWmaWTlRmhmOdzGjcGA.KxicVKTPQnFXDetMJfdEBYeaywGdc = A_2;
		xvzDtLJWxMQWmaWTlRmhmOdzGjcGA.szhHqjawApbIhMzwTJMBMTZJnKSg = A_4;
		xvzDtLJWxMQWmaWTlRmhmOdzGjcGA.PibJOtppoAmAjxodWbZaxIUySTNX = A_3;
		if (!this.gndUKWRWorcSDOnRbQywHuwZeDut)
		{
			return;
		}
		if (xvzDtLJWxMQWmaWTlRmhmOdzGjcGA.szhHqjawApbIhMzwTJMBMTZJnKSg > ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.nHeQDdgapjDlGtMsHeOFbFPCqZFr)
		{
			return;
		}
		foreach (AList<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> alist in this.hOHoXvMznikBttkMvjSdezmlUvVO)
		{
			Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> predicate;
			if ((predicate = xvzDtLJWxMQWmaWTlRmhmOdzGjcGA.DKczbHfxgzbeJKhnZuhDSvYDffUV) == null)
			{
				predicate = (xvzDtLJWxMQWmaWTlRmhmOdzGjcGA.DKczbHfxgzbeJKhnZuhDSvYDffUV = new Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT>(xvzDtLJWxMQWmaWTlRmhmOdzGjcGA.hyMApzMSjoNwfWIPsKqGDwmtleph));
			}
			alist.RemoveAll(predicate);
		}
		this.PDSCqriuVruZSlVtqWkGfOmcMnuT();
	}

	// Token: 0x060001BB RID: 443 RVA: 0x00039CEC File Offset: 0x00037EEC
	public void lnPqGQTqcqaULhQZyHHBRVbypAoW(Action<InputActionEventData> A_1, UpdateLoopType A_2, InputActionEventType A_3)
	{
		hFWoKPhQJAaINXsaWmSsRlOchUNU.gyPviiXMKqBmcizuRokUqQlmFqsHA gyPviiXMKqBmcizuRokUqQlmFqsHA = new hFWoKPhQJAaINXsaWmSsRlOchUNU.gyPviiXMKqBmcizuRokUqQlmFqsHA();
		gyPviiXMKqBmcizuRokUqQlmFqsHA.jNnGJKHNSsiPYfmiTSLkeXpdMqfA = A_1;
		gyPviiXMKqBmcizuRokUqQlmFqsHA.KxicVKTPQnFXDetMJfdEBYeaywGdc = A_2;
		gyPviiXMKqBmcizuRokUqQlmFqsHA.PibJOtppoAmAjxodWbZaxIUySTNX = A_3;
		if (!this.gndUKWRWorcSDOnRbQywHuwZeDut)
		{
			return;
		}
		foreach (AList<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> alist in this.hOHoXvMznikBttkMvjSdezmlUvVO)
		{
			Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> predicate;
			if ((predicate = gyPviiXMKqBmcizuRokUqQlmFqsHA.DKczbHfxgzbeJKhnZuhDSvYDffUV) == null)
			{
				predicate = (gyPviiXMKqBmcizuRokUqQlmFqsHA.DKczbHfxgzbeJKhnZuhDSvYDffUV = new Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT>(gyPviiXMKqBmcizuRokUqQlmFqsHA.hyMApzMSjoNwfWIPsKqGDwmtleph));
			}
			alist.RemoveAll(predicate);
		}
		this.PDSCqriuVruZSlVtqWkGfOmcMnuT();
	}

	// Token: 0x060001BC RID: 444 RVA: 0x00039D60 File Offset: 0x00037F60
	public void lnPqGQTqcqaULhQZyHHBRVbypAoW(Action<InputActionEventData> A_1, InputActionEventType A_2, int A_3)
	{
		hFWoKPhQJAaINXsaWmSsRlOchUNU.HUAFmoHbvcdAfHsLBgsyqULZqVDC huafmoHbvcdAfHsLBgsyqULZqVDC = new hFWoKPhQJAaINXsaWmSsRlOchUNU.HUAFmoHbvcdAfHsLBgsyqULZqVDC();
		huafmoHbvcdAfHsLBgsyqULZqVDC.jNnGJKHNSsiPYfmiTSLkeXpdMqfA = A_1;
		huafmoHbvcdAfHsLBgsyqULZqVDC.szhHqjawApbIhMzwTJMBMTZJnKSg = A_3;
		huafmoHbvcdAfHsLBgsyqULZqVDC.PibJOtppoAmAjxodWbZaxIUySTNX = A_2;
		if (!this.gndUKWRWorcSDOnRbQywHuwZeDut)
		{
			return;
		}
		if (huafmoHbvcdAfHsLBgsyqULZqVDC.szhHqjawApbIhMzwTJMBMTZJnKSg > ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.nHeQDdgapjDlGtMsHeOFbFPCqZFr)
		{
			return;
		}
		foreach (AList<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> alist in this.hOHoXvMznikBttkMvjSdezmlUvVO)
		{
			Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> predicate;
			if ((predicate = huafmoHbvcdAfHsLBgsyqULZqVDC.DKczbHfxgzbeJKhnZuhDSvYDffUV) == null)
			{
				predicate = (huafmoHbvcdAfHsLBgsyqULZqVDC.DKczbHfxgzbeJKhnZuhDSvYDffUV = new Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT>(huafmoHbvcdAfHsLBgsyqULZqVDC.hyMApzMSjoNwfWIPsKqGDwmtleph));
			}
			alist.RemoveAll(predicate);
		}
		this.PDSCqriuVruZSlVtqWkGfOmcMnuT();
	}

	// Token: 0x060001BD RID: 445 RVA: 0x00039DE8 File Offset: 0x00037FE8
	public void XAirnyQMgVEOfKycQSuOAyFtPbzG()
	{
		if (!this.gndUKWRWorcSDOnRbQywHuwZeDut)
		{
			return;
		}
		AList<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT>[] array = this.hOHoXvMznikBttkMvjSdezmlUvVO;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Clear();
		}
		this.PDSCqriuVruZSlVtqWkGfOmcMnuT();
	}

	// Token: 0x060001BE RID: 446 RVA: 0x00039E24 File Offset: 0x00038024
	private void PDSCqriuVruZSlVtqWkGfOmcMnuT()
	{
		int num = 0;
		for (int i = 0; i < this.hOHoXvMznikBttkMvjSdezmlUvVO.Length; i++)
		{
			num += this.hOHoXvMznikBttkMvjSdezmlUvVO[i]._count;
		}
		this.SIHEHdNYMvWpwyCgEemCPEXpbDliA = num;
	}

	// Token: 0x040000A9 RID: 169
	private static hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT[] LnrLIeiuOkolbMNCKHBxPFXleezz = new hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT[100];

	// Token: 0x040000AA RID: 170
	private bool gndUKWRWorcSDOnRbQywHuwZeDut;

	// Token: 0x040000AB RID: 171
	private AList<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT>[] hOHoXvMznikBttkMvjSdezmlUvVO;

	// Token: 0x040000AC RID: 172
	private int[] sQNVTYMCqqHMGnOsWdcBjNwvHxzy;

	// Token: 0x040000AD RID: 173
	private int ENWJCAetGpBthtPYtBriddkFpsyw;

	// Token: 0x040000AE RID: 174
	public int SIHEHdNYMvWpwyCgEemCPEXpbDliA;

	// Token: 0x02000026 RID: 38
	public class nylZGHwWZSeJpykJKQwPXHrSVcvT
	{
		// Token: 0x060001BF RID: 447 RVA: 0x00039E60 File Offset: 0x00038060
		public nylZGHwWZSeJpykJKQwPXHrSVcvT(Action<InputActionEventData> A_1, UpdateLoopType A_2, InputActionEventType A_3, int A_4, object[] A_5)
		{
			this.KxicVKTPQnFXDetMJfdEBYeaywGdc = A_2;
			this.PibJOtppoAmAjxodWbZaxIUySTNX = A_3;
			this.szhHqjawApbIhMzwTJMBMTZJnKSg = A_4;
			this.jNnGJKHNSsiPYfmiTSLkeXpdMqfA = A_1;
			this.PtSvefUAWVxzgpCgZtPeQbYmASSJ(A_5);
			if (A_3 <= InputActionEventType.ButtonUnpressed)
			{
				if (A_3 != InputActionEventType.Update && A_3 != InputActionEventType.ButtonUnpressed)
				{
					return;
				}
			}
			else if (A_3 != InputActionEventType.NegativeButtonUnpressed && A_3 != InputActionEventType.AxisInactive && A_3 != InputActionEventType.AxisRawInactive)
			{
				return;
			}
			this.KExcbdOOVeKtmoORGdDtGihjHjXp = true;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x000125BF File Offset: 0x000107BF
		public bool vvfqpcxDXWeKqbwNMrazwyfHFcUvA(int A_1, out float A_2)
		{
			if (this.rzBVRhfwJIIfcvuGvXtiHzpOkrDJ == null || this.rzBVRhfwJIIfcvuGvXtiHzpOkrDJ.Length <= A_1)
			{
				A_2 = 0f;
				return false;
			}
			A_2 = this.rzBVRhfwJIIfcvuGvXtiHzpOkrDJ[A_1];
			return true;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00039EBC File Offset: 0x000380BC
		private void PtSvefUAWVxzgpCgZtPeQbYmASSJ(object[] A_1)
		{
			InputActionEventType pibJOtppoAmAjxodWbZaxIUySTNX = this.PibJOtppoAmAjxodWbZaxIUySTNX;
			if (pibJOtppoAmAjxodWbZaxIUySTNX <= InputActionEventType.NegativeButtonPressedForTimeJustReleased)
			{
				switch (pibJOtppoAmAjxodWbZaxIUySTNX)
				{
				case InputActionEventType.ButtonDoublePressed:
				case InputActionEventType.ButtonJustDoublePressed:
					goto IL_01F2;
				case InputActionEventType.ButtonPressedForTime:
				case InputActionEventType.ButtonPressedForTimeJustReleased:
					break;
				case InputActionEventType.ButtonJustPressedForTime:
					goto IL_015A;
				default:
					switch (pibJOtppoAmAjxodWbZaxIUySTNX)
					{
					case InputActionEventType.NegativeButtonDoublePressed:
					case InputActionEventType.NegativeButtonJustDoublePressed:
						goto IL_01F2;
					case InputActionEventType.NegativeButtonPressedForTime:
					case InputActionEventType.NegativeButtonPressedForTimeJustReleased:
						break;
					case InputActionEventType.NegativeButtonJustPressedForTime:
						goto IL_015A;
					default:
						return;
					}
					break;
				}
				if (A_1 == null || A_1.Length < 1)
				{
					throw new Exception("Wrong number of arguments passed for Input event type \"" + this.PibJOtppoAmAjxodWbZaxIUySTNX.ToString() + "\". 1 required argument: time [float], 1 optional argument: expireIn [float]");
				}
				this.rzBVRhfwJIIfcvuGvXtiHzpOkrDJ = new float[2];
				if (A_1[0] is float)
				{
					this.rzBVRhfwJIIfcvuGvXtiHzpOkrDJ[0] = (float)A_1[0];
				}
				else
				{
					if (!(A_1[0] is int))
					{
						throw new Exception("Wrong argument type passed for Input event type \"" + this.PibJOtppoAmAjxodWbZaxIUySTNX.ToString() + "\". Argument 0: time [float]");
					}
					this.rzBVRhfwJIIfcvuGvXtiHzpOkrDJ[0] = (float)((int)A_1[0]);
				}
				if (A_1.Length <= 1)
				{
					return;
				}
				if (A_1[1] is float)
				{
					this.rzBVRhfwJIIfcvuGvXtiHzpOkrDJ[1] = (float)A_1[1];
					return;
				}
				if (A_1[1] is int)
				{
					this.rzBVRhfwJIIfcvuGvXtiHzpOkrDJ[1] = (float)((int)A_1[1]);
					return;
				}
				throw new Exception("Wrong argument type passed for Input event type \"" + this.PibJOtppoAmAjxodWbZaxIUySTNX.ToString() + "\". Argument 1 (optional): expireIn [float]");
				IL_015A:
				if (A_1 == null || A_1.Length < 1)
				{
					throw new Exception("Wrong number of arguments passed for Input event type \"" + this.PibJOtppoAmAjxodWbZaxIUySTNX.ToString() + "\". Requires 1 argument: time [float]");
				}
				this.rzBVRhfwJIIfcvuGvXtiHzpOkrDJ = new float[1];
				if (A_1[0] is float)
				{
					this.rzBVRhfwJIIfcvuGvXtiHzpOkrDJ[0] = (float)A_1[0];
					return;
				}
				if (A_1[0] is int)
				{
					this.rzBVRhfwJIIfcvuGvXtiHzpOkrDJ[0] = (float)((int)A_1[0]);
					return;
				}
				throw new Exception("Wrong argument type passed for Input event type \"" + this.PibJOtppoAmAjxodWbZaxIUySTNX.ToString() + "\". Argument 0: time [float]");
			}
			else if (pibJOtppoAmAjxodWbZaxIUySTNX != InputActionEventType.ButtonDoublePressJustReleased && pibJOtppoAmAjxodWbZaxIUySTNX != InputActionEventType.NegativeButtonDoublePressJustReleased)
			{
				return;
			}
			IL_01F2:
			if (A_1 == null || A_1.Length < 1)
			{
				return;
			}
			this.rzBVRhfwJIIfcvuGvXtiHzpOkrDJ = new float[1];
			if (A_1[0] is float)
			{
				this.rzBVRhfwJIIfcvuGvXtiHzpOkrDJ[0] = (float)A_1[0];
				return;
			}
			if (A_1[0] is int)
			{
				this.rzBVRhfwJIIfcvuGvXtiHzpOkrDJ[0] = (float)((int)A_1[0]);
				return;
			}
			throw new Exception("Wrong argument type passed for Input event type \"" + this.PibJOtppoAmAjxodWbZaxIUySTNX.ToString() + "\". Argument 0 (optional): time [float]");
		}

		// Token: 0x040000AF RID: 175
		public readonly Action<InputActionEventData> jNnGJKHNSsiPYfmiTSLkeXpdMqfA;

		// Token: 0x040000B0 RID: 176
		public readonly UpdateLoopType KxicVKTPQnFXDetMJfdEBYeaywGdc;

		// Token: 0x040000B1 RID: 177
		public readonly InputActionEventType PibJOtppoAmAjxodWbZaxIUySTNX;

		// Token: 0x040000B2 RID: 178
		public readonly int szhHqjawApbIhMzwTJMBMTZJnKSg;

		// Token: 0x040000B3 RID: 179
		public readonly bool KExcbdOOVeKtmoORGdDtGihjHjXp;

		// Token: 0x040000B4 RID: 180
		public float[] rzBVRhfwJIIfcvuGvXtiHzpOkrDJ;
	}

	// Token: 0x02000027 RID: 39
	[CompilerGenerated]
	[Serializable]
	private sealed class JnMeGKqFhRtWGNKcaiizZlyLSQyf
	{
		// Token: 0x060001C4 RID: 452 RVA: 0x000125F4 File Offset: 0x000107F4
		internal AList<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> VDHChNTdNqtfsToOfpDtbRtPEOcy()
		{
			return new AList<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT>();
		}

		// Token: 0x040000B5 RID: 181
		public static readonly hFWoKPhQJAaINXsaWmSsRlOchUNU.JnMeGKqFhRtWGNKcaiizZlyLSQyf <>9 = new hFWoKPhQJAaINXsaWmSsRlOchUNU.JnMeGKqFhRtWGNKcaiizZlyLSQyf();

		// Token: 0x040000B6 RID: 182
		public static Func<AList<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT>> <>9__8_0;
	}

	// Token: 0x02000028 RID: 40
	[CompilerGenerated]
	private sealed class IehVydMYcIebTwxSEcAnJbCZPkWU
	{
		// Token: 0x060001C6 RID: 454 RVA: 0x000125FB File Offset: 0x000107FB
		internal bool hyMApzMSjoNwfWIPsKqGDwmtleph(hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT A_1)
		{
			return A_1.jNnGJKHNSsiPYfmiTSLkeXpdMqfA == this.jNnGJKHNSsiPYfmiTSLkeXpdMqfA;
		}

		// Token: 0x040000B7 RID: 183
		public Action<InputActionEventData> jNnGJKHNSsiPYfmiTSLkeXpdMqfA;

		// Token: 0x040000B8 RID: 184
		public Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> DKczbHfxgzbeJKhnZuhDSvYDffUV;
	}

	// Token: 0x02000029 RID: 41
	[CompilerGenerated]
	private sealed class edxXwLavhMKRBKQepuMuyZeBBBhB
	{
		// Token: 0x060001C8 RID: 456 RVA: 0x0001260E File Offset: 0x0001080E
		internal bool hyMApzMSjoNwfWIPsKqGDwmtleph(hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT A_1)
		{
			return A_1.jNnGJKHNSsiPYfmiTSLkeXpdMqfA == this.jNnGJKHNSsiPYfmiTSLkeXpdMqfA && A_1.szhHqjawApbIhMzwTJMBMTZJnKSg == this.szhHqjawApbIhMzwTJMBMTZJnKSg;
		}

		// Token: 0x040000B9 RID: 185
		public Action<InputActionEventData> jNnGJKHNSsiPYfmiTSLkeXpdMqfA;

		// Token: 0x040000BA RID: 186
		public int szhHqjawApbIhMzwTJMBMTZJnKSg;

		// Token: 0x040000BB RID: 187
		public Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> DKczbHfxgzbeJKhnZuhDSvYDffUV;
	}

	// Token: 0x0200002A RID: 42
	[CompilerGenerated]
	private sealed class YPLDKiPmMUmhZZCrJSooMZLnhMsK
	{
		// Token: 0x060001CA RID: 458 RVA: 0x00012633 File Offset: 0x00010833
		internal bool hyMApzMSjoNwfWIPsKqGDwmtleph(hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT A_1)
		{
			return A_1.jNnGJKHNSsiPYfmiTSLkeXpdMqfA == this.jNnGJKHNSsiPYfmiTSLkeXpdMqfA && A_1.KxicVKTPQnFXDetMJfdEBYeaywGdc == this.KxicVKTPQnFXDetMJfdEBYeaywGdc;
		}

		// Token: 0x040000BC RID: 188
		public Action<InputActionEventData> jNnGJKHNSsiPYfmiTSLkeXpdMqfA;

		// Token: 0x040000BD RID: 189
		public UpdateLoopType KxicVKTPQnFXDetMJfdEBYeaywGdc;

		// Token: 0x040000BE RID: 190
		public Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> DKczbHfxgzbeJKhnZuhDSvYDffUV;
	}

	// Token: 0x0200002B RID: 43
	[CompilerGenerated]
	private sealed class AlrVKTdqvHMmFlxYErDwQBQTfIJhA
	{
		// Token: 0x060001CC RID: 460 RVA: 0x00012658 File Offset: 0x00010858
		internal bool hyMApzMSjoNwfWIPsKqGDwmtleph(hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT A_1)
		{
			return A_1.jNnGJKHNSsiPYfmiTSLkeXpdMqfA == this.jNnGJKHNSsiPYfmiTSLkeXpdMqfA && A_1.PibJOtppoAmAjxodWbZaxIUySTNX == this.PibJOtppoAmAjxodWbZaxIUySTNX;
		}

		// Token: 0x040000BF RID: 191
		public Action<InputActionEventData> jNnGJKHNSsiPYfmiTSLkeXpdMqfA;

		// Token: 0x040000C0 RID: 192
		public InputActionEventType PibJOtppoAmAjxodWbZaxIUySTNX;

		// Token: 0x040000C1 RID: 193
		public Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> DKczbHfxgzbeJKhnZuhDSvYDffUV;
	}

	// Token: 0x0200002C RID: 44
	[CompilerGenerated]
	private sealed class KKqZCrdMQbYdhunoDpiBBDWQbttW
	{
		// Token: 0x060001CE RID: 462 RVA: 0x0001267D File Offset: 0x0001087D
		internal bool hyMApzMSjoNwfWIPsKqGDwmtleph(hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT A_1)
		{
			return A_1.jNnGJKHNSsiPYfmiTSLkeXpdMqfA == this.jNnGJKHNSsiPYfmiTSLkeXpdMqfA && A_1.KxicVKTPQnFXDetMJfdEBYeaywGdc == this.KxicVKTPQnFXDetMJfdEBYeaywGdc && A_1.szhHqjawApbIhMzwTJMBMTZJnKSg == this.szhHqjawApbIhMzwTJMBMTZJnKSg;
		}

		// Token: 0x040000C2 RID: 194
		public Action<InputActionEventData> jNnGJKHNSsiPYfmiTSLkeXpdMqfA;

		// Token: 0x040000C3 RID: 195
		public UpdateLoopType KxicVKTPQnFXDetMJfdEBYeaywGdc;

		// Token: 0x040000C4 RID: 196
		public int szhHqjawApbIhMzwTJMBMTZJnKSg;

		// Token: 0x040000C5 RID: 197
		public Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> DKczbHfxgzbeJKhnZuhDSvYDffUV;
	}

	// Token: 0x0200002D RID: 45
	[CompilerGenerated]
	private sealed class XvzDtLJWxMQWmaWTlRmhmOdzGjcGA
	{
		// Token: 0x060001D0 RID: 464 RVA: 0x0003A130 File Offset: 0x00038330
		internal bool hyMApzMSjoNwfWIPsKqGDwmtleph(hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT A_1)
		{
			return A_1.jNnGJKHNSsiPYfmiTSLkeXpdMqfA == this.jNnGJKHNSsiPYfmiTSLkeXpdMqfA && A_1.KxicVKTPQnFXDetMJfdEBYeaywGdc == this.KxicVKTPQnFXDetMJfdEBYeaywGdc && A_1.szhHqjawApbIhMzwTJMBMTZJnKSg == this.szhHqjawApbIhMzwTJMBMTZJnKSg && A_1.PibJOtppoAmAjxodWbZaxIUySTNX == this.PibJOtppoAmAjxodWbZaxIUySTNX;
		}

		// Token: 0x040000C6 RID: 198
		public Action<InputActionEventData> jNnGJKHNSsiPYfmiTSLkeXpdMqfA;

		// Token: 0x040000C7 RID: 199
		public UpdateLoopType KxicVKTPQnFXDetMJfdEBYeaywGdc;

		// Token: 0x040000C8 RID: 200
		public int szhHqjawApbIhMzwTJMBMTZJnKSg;

		// Token: 0x040000C9 RID: 201
		public InputActionEventType PibJOtppoAmAjxodWbZaxIUySTNX;

		// Token: 0x040000CA RID: 202
		public Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> DKczbHfxgzbeJKhnZuhDSvYDffUV;
	}

	// Token: 0x0200002E RID: 46
	[CompilerGenerated]
	private sealed class gyPviiXMKqBmcizuRokUqQlmFqsHA
	{
		// Token: 0x060001D2 RID: 466 RVA: 0x000126B0 File Offset: 0x000108B0
		internal bool hyMApzMSjoNwfWIPsKqGDwmtleph(hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT A_1)
		{
			return A_1.jNnGJKHNSsiPYfmiTSLkeXpdMqfA == this.jNnGJKHNSsiPYfmiTSLkeXpdMqfA && A_1.KxicVKTPQnFXDetMJfdEBYeaywGdc == this.KxicVKTPQnFXDetMJfdEBYeaywGdc && A_1.PibJOtppoAmAjxodWbZaxIUySTNX == this.PibJOtppoAmAjxodWbZaxIUySTNX;
		}

		// Token: 0x040000CB RID: 203
		public Action<InputActionEventData> jNnGJKHNSsiPYfmiTSLkeXpdMqfA;

		// Token: 0x040000CC RID: 204
		public UpdateLoopType KxicVKTPQnFXDetMJfdEBYeaywGdc;

		// Token: 0x040000CD RID: 205
		public InputActionEventType PibJOtppoAmAjxodWbZaxIUySTNX;

		// Token: 0x040000CE RID: 206
		public Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> DKczbHfxgzbeJKhnZuhDSvYDffUV;
	}

	// Token: 0x0200002F RID: 47
	[CompilerGenerated]
	private sealed class HUAFmoHbvcdAfHsLBgsyqULZqVDC
	{
		// Token: 0x060001D4 RID: 468 RVA: 0x000126E3 File Offset: 0x000108E3
		internal bool hyMApzMSjoNwfWIPsKqGDwmtleph(hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT A_1)
		{
			return A_1.jNnGJKHNSsiPYfmiTSLkeXpdMqfA == this.jNnGJKHNSsiPYfmiTSLkeXpdMqfA && A_1.szhHqjawApbIhMzwTJMBMTZJnKSg == this.szhHqjawApbIhMzwTJMBMTZJnKSg && A_1.PibJOtppoAmAjxodWbZaxIUySTNX == this.PibJOtppoAmAjxodWbZaxIUySTNX;
		}

		// Token: 0x040000CF RID: 207
		public Action<InputActionEventData> jNnGJKHNSsiPYfmiTSLkeXpdMqfA;

		// Token: 0x040000D0 RID: 208
		public int szhHqjawApbIhMzwTJMBMTZJnKSg;

		// Token: 0x040000D1 RID: 209
		public InputActionEventType PibJOtppoAmAjxodWbZaxIUySTNX;

		// Token: 0x040000D2 RID: 210
		public Predicate<hFWoKPhQJAaINXsaWmSsRlOchUNU.nylZGHwWZSeJpykJKQwPXHrSVcvT> DKczbHfxgzbeJKhnZuhDSvYDffUV;
	}
}
