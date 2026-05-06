using System;
using System.Collections.Generic;
using Rewired;
using Rewired.Interfaces;
using Rewired.Internal;
using Rewired.Platforms;
using Rewired.Utils;
using Rewired.Utils.Classes.Utility;
using UnityEngine;

// Token: 0x02000003 RID: 3
internal sealed class hYRmQxuWBOqdlihGWtELLcNrXAPG : IElementIdentifierTool
{
	// Token: 0x0600001E RID: 30 RVA: 0x0000266B File Offset: 0x0000086B
	public void Initialize(GUIText text)
	{
		this.cdZxQFZnWnCQzmzvCfMCtgNxizID = text;
	}

	// Token: 0x0600001F RID: 31 RVA: 0x0000E048 File Offset: 0x0000C248
	public void Start()
	{
		if (ReInput.isEditor && ReInput.editorPlatform != EditorPlatform.Windows)
		{
			Logger.LogError("Direct Input cannot be run on this platform. You must be running the editor in Windows.");
			return;
		}
		if (ReInput.currentPlatform != Platform.Windows)
		{
			Logger.LogError("Direct Input cannot be run on this build target. Be sure Unity's build target is set to Windows Standalone.");
			return;
		}
		InputSourceWrapper<byvVUBNcCwiOuAjAkDeRcCOKUYisA> inputSourceWrapper = ReInput.primaryInputManager.inputSource as InputSourceWrapper<byvVUBNcCwiOuAjAkDeRcCOKUYisA>;
		if (inputSourceWrapper == null || inputSourceWrapper.source == null)
		{
			Logger.LogError("Unable to initialize Direct Input! You must add a Rewired Input Manager to the scene and set the input mode to Direct Input.");
			return;
		}
		this.cZPgaEBectqKfKPEEiBTpepwSQdC = inputSourceWrapper.source;
		ReInput.primaryInputManager.SystemDeviceConnectedEvent += new Action(this.WJVDDYEHMVDOJtwNYveepBundRKab);
		ReInput.primaryInputManager.SystemDeviceDisconnectedEvent += new Action(this.CeclIgLnGEeVfErfqAlUGiZNYkLK);
		this.QKXWSHlIjnlQTdhWDUrQkYPIgCJf = new TimerRealTime(1.0);
		this.QKXWSHlIjnlQTdhWDUrQkYPIgCJf.Start();
		this.aNSCXOdyNfgynMpIZLrcsvigaXolA();
		this.nhyKIqtYsGllYQbYrAuAVTNnpwyL = true;
	}

	// Token: 0x06000020 RID: 32 RVA: 0x0000E10C File Offset: 0x0000C30C
	public void Update()
	{
		if (!this.nhyKIqtYsGllYQbYrAuAVTNnpwyL)
		{
			return;
		}
		this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb = "Direct Input Joystick Element Identifier\n\n";
		this.cdZxQFZnWnCQzmzvCfMCtgNxizID.text = this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb;
		if (Input.GetKeyDown(KeyCode.A))
		{
			this.GILbxCDTAvkcXnYleHzVNrzVkVPEb = !this.GILbxCDTAvkcXnYleHzVNrzVkVPEb;
		}
		if (this.GILbxCDTAvkcXnYleHzVNrzVkVPEb)
		{
			GUIText guitext = this.cdZxQFZnWnCQzmzvCfMCtgNxizID;
			guitext.text += "All Devices:\n";
			foreach (yddwGWVyTZQqbsEZnaSatmDgbWDi yddwGWVyTZQqbsEZnaSatmDgbWDi in this.UAtQcNYEpwsfClFvmAVLeiSSDqRIA)
			{
				GUIText guitext2 = this.cdZxQFZnWnCQzmzvCfMCtgNxizID;
				guitext2.text = string.Concat(new string[]
				{
					guitext2.text,
					yddwGWVyTZQqbsEZnaSatmDgbWDi.VdMGFabTykCobQiZWcidgCWddSkNA,
					", ",
					yddwGWVyTZQqbsEZnaSatmDgbWDi.BhYtFbkIcxwijrbaVdYSMwZOEcdY.ToString(),
					", ",
					new PidVid(yddwGWVyTZQqbsEZnaSatmDgbWDi.abTrfCCKHfVNZPmhsASGYIQPGgoC).ToString(),
					", ",
					yddwGWVyTZQqbsEZnaSatmDgbWDi.ZtkpnvDuAyfGfKSNYjmFfXOccEEr.ToString(),
					", ",
					yddwGWVyTZQqbsEZnaSatmDgbWDi.BsIsfLLtygZMbUfpINbgotYPqqrD.ToString(),
					", ",
					yddwGWVyTZQqbsEZnaSatmDgbWDi.ZTAGFhJoZuNNthNBKlmMlKYMYTVtA.ToString(),
					"\n"
				});
			}
			GUIText guitext3 = this.cdZxQFZnWnCQzmzvCfMCtgNxizID;
			guitext3.text += "\n";
		}
		int ldvfueSBszhzeUvheiVmovhhsTAI = this.LDVfueSBszhzeUvheiVmovhhsTAI;
		Guid guid = this.oDrmXvnRWnYVFwpVClMskBKHIoVV;
		if (ReInput.controllers.Keyboard.GetKeyDown(KeyCode.Equals) || ReInput.controllers.Keyboard.GetKeyDown(KeyCode.Plus) || ReInput.controllers.Keyboard.GetKeyDown(KeyCode.KeypadPlus))
		{
			this.LDVfueSBszhzeUvheiVmovhhsTAI++;
		}
		if (ReInput.controllers.Keyboard.GetKeyDown(KeyCode.KeypadMinus) || ReInput.controllers.Keyboard.GetKeyDown(KeyCode.Minus))
		{
			this.LDVfueSBszhzeUvheiVmovhhsTAI--;
		}
		if (this.QKXWSHlIjnlQTdhWDUrQkYPIgCJf.Update())
		{
			int num = this.cZPgaEBectqKfKPEEiBTpepwSQdC.zQnVwiRUcQsYlRZNwQuBGAbTfqsCA(YAwIrbcXHerGohGqNHmSbWuVpsFgA.All, yAKobDdHytGnTBMfVqMedHQnyyyH.AttachedOnly);
			if (num != this.OHrSdwzOYkGHmdwTvwWNWfLuDBsj)
			{
				this.OHrSdwzOYkGHmdwTvwWNWfLuDBsj = num;
				this.OJesSkDvrXqMVTvKJLaPBOAYOLCh = true;
			}
			this.QKXWSHlIjnlQTdhWDUrQkYPIgCJf.Start();
		}
		if (this.OJesSkDvrXqMVTvKJLaPBOAYOLCh)
		{
			this.aNSCXOdyNfgynMpIZLrcsvigaXolA();
			this.OJesSkDvrXqMVTvKJLaPBOAYOLCh = false;
		}
		int num2 = ((this.OaaMDHZQSrAUvcXUTMNcHpkeSEQS != null) ? this.OaaMDHZQSrAUvcXUTMNcHpkeSEQS.Count : 0);
		if (num2 == 0)
		{
			return;
		}
		if (this.LDVfueSBszhzeUvheiVmovhhsTAI < 0)
		{
			this.LDVfueSBszhzeUvheiVmovhhsTAI = num2 - 1;
		}
		else if (this.LDVfueSBszhzeUvheiVmovhhsTAI >= num2)
		{
			this.LDVfueSBszhzeUvheiVmovhhsTAI = 0;
		}
		this.oDrmXvnRWnYVFwpVClMskBKHIoVV = this.OaaMDHZQSrAUvcXUTMNcHpkeSEQS[this.LDVfueSBszhzeUvheiVmovhhsTAI].bqtgEgdBrJZwTjmTbLNqxzFWmJNO;
		bool flag = false;
		if (ldvfueSBszhzeUvheiVmovhhsTAI != this.LDVfueSBszhzeUvheiVmovhhsTAI || guid != this.oDrmXvnRWnYVFwpVClMskBKHIoVV)
		{
			flag = true;
		}
		if (this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb == null || flag)
		{
			if (this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb != null)
			{
				this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.IdSBLDJadUwIrOcrBdgWsJCKNlfpA();
			}
			this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb = new aspeLCvPOqtDVhuduJDIPoEjGWlF(this.cZPgaEBectqKfKPEEiBTpepwSQdC, this.OaaMDHZQSrAUvcXUTMNcHpkeSEQS[this.LDVfueSBszhzeUvheiVmovhhsTAI].bqtgEgdBrJZwTjmTbLNqxzFWmJNO);
			if (this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb == null)
			{
				return;
			}
			IList<FNtRhiSCirDcdfOZTMTcvKPZAaFl> list = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.WJLoDdZorxvaJEFDDPrLArxnoat();
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if ((list[i].OUtsrsXsCVwyQGMEPHVlOoRzKIVC.sBylmCYTeXpjPeYiZCknlbGuAZIM & bYGAsIhhdkEOmCNYshlDnykqFKwf.Axis) != bYGAsIhhdkEOmCNYshlDnykqFKwf.All)
					{
						this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.fGNOQNBKbJKUhPARQjqxvGQqyDRT.jHmQeZQxXnFgMBweEXuDWAjhHfxR = new UbikDjzQYWZhEhzZarVlUzOdWBte(-65535, 65535);
					}
				}
			}
			this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.HDcgSLZWcnDUahauQaVjuuSRFttBA();
		}
		CZEaKadpDBlAwGclwgPyGgHCpZTP czeaKadpDBlAwGclwgPyGgHCpZTP;
		try
		{
			czeaKadpDBlAwGclwgPyGgHCpZTP = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.qyrdgJsdQgMwJxThSycuqlvAWKyD();
		}
		catch
		{
			czeaKadpDBlAwGclwgPyGgHCpZTP = null;
		}
		if (czeaKadpDBlAwGclwgPyGgHCpZTP == null)
		{
			return;
		}
		if (num2 > 0)
		{
			this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb = this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb + num2.ToString() + " connected devices:\n";
		}
		for (int j = 0; j < num2; j++)
		{
			this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb = this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb + this.OaaMDHZQSrAUvcXUTMNcHpkeSEQS[j].VdMGFabTykCobQiZWcidgCWddSkNA + "\n";
		}
		this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb += "\n";
		this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb = string.Concat(new string[]
		{
			this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb,
			"Current DI device ",
			this.LDVfueSBszhzeUvheiVmovhhsTAI.ToString(),
			": ",
			this.OaaMDHZQSrAUvcXUTMNcHpkeSEQS[this.LDVfueSBszhzeUvheiVmovhhsTAI].VdMGFabTykCobQiZWcidgCWddSkNA,
			"\n"
		});
		this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb += "(Press + or - to change monitored device id.)\n\n";
		this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Identifier", new PidVid(this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.JKjhkbGdIippZFVwHhDunAzMBdhd.abTrfCCKHfVNZPmhsASGYIQPGgoC));
		this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Instance GUID", this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.JKjhkbGdIippZFVwHhDunAzMBdhd.bqtgEgdBrJZwTjmTbLNqxzFWmJNO);
		this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Product Id", this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.fGNOQNBKbJKUhPARQjqxvGQqyDRT.MBPZXWqVFFCkMsOIPtanBEDElLBY);
		this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Device Type", this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.XZfzKHaEUWDGejPVqVBtAGugtiqUA.OZZapMhlhfJRtEcokvdNbCQiScWH.ToString());
		this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb += "\n";
		this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Axis Count", this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.XZfzKHaEUWDGejPVqVBtAGugtiqUA.gEsUMnGYPXDjZmCfePvHTCCmDjSj);
		this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Button Count", this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.XZfzKHaEUWDGejPVqVBtAGugtiqUA.mDqitlJAISucWInEhPjQZCbJEMooA);
		this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Hat Count", this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.XZfzKHaEUWDGejPVqVBtAGugtiqUA.FIihGGXMHPGyYoXlfGAENcLCBegAA);
		this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb += "\n";
		if (flag)
		{
			Logger.Log("Device Name: \"" + this.OaaMDHZQSrAUvcXUTMNcHpkeSEQS[this.LDVfueSBszhzeUvheiVmovhhsTAI].VdMGFabTykCobQiZWcidgCWddSkNA + "\"");
			Logger.Log("Identifier: " + new PidVid(this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.JKjhkbGdIippZFVwHhDunAzMBdhd.abTrfCCKHfVNZPmhsASGYIQPGgoC).ToString());
		}
		for (int k = 0; k < 32; k++)
		{
			int num3 = this.RkDdVVtLxlrNafQFvKiRYwsfJzfO((DirectInputAxis)k, czeaKadpDBlAwGclwgPyGgHCpZTP);
			DirectInputAxis directInputAxis = (DirectInputAxis)k;
			string text = directInputAxis.ToString();
			this.DUQjStrYKoFbHymFVnVAcGNNhFtDA(text, num3.ToString() + " (" + this.iILoKzyfhxJaZWuDKwVFNgksEBfbA(num3).ToString() + ")");
		}
		int[] array = czeaKadpDBlAwGclwgPyGgHCpZTP.zbfNUwrpptIoAuxSXPbkLOAvdECp;
		for (int l = 0; l < 4; l++)
		{
			int num4 = array[l];
			string text2 = "Hat " + l.ToString();
			this.DUQjStrYKoFbHymFVnVAcGNNhFtDA(text2, num4);
		}
		bool[] array2 = czeaKadpDBlAwGclwgPyGgHCpZTP.LvUKwXgAzNmdSRejgNvhWgcAhxQM;
		string text3 = "";
		for (int m = 0; m < 128; m++)
		{
			if (array2[m])
			{
				if (text3 != "")
				{
					text3 += ", ";
				}
				text3 += m.ToString();
			}
		}
		this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Buttons ", text3);
		this.cdZxQFZnWnCQzmzvCfMCtgNxizID.text = this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb;
	}

	// Token: 0x06000021 RID: 33 RVA: 0x0000E84C File Offset: 0x0000CA4C
	private void aNSCXOdyNfgynMpIZLrcsvigaXolA()
	{
		this.OaaMDHZQSrAUvcXUTMNcHpkeSEQS = this.cZPgaEBectqKfKPEEiBTpepwSQdC.cCyHCEgxzSJStpYXFUOpalwHDACIA(YAwIrbcXHerGohGqNHmSbWuVpsFgA.GameControl, yAKobDdHytGnTBMfVqMedHQnyyyH.AttachedOnly);
		this.UAtQcNYEpwsfClFvmAVLeiSSDqRIA = this.cZPgaEBectqKfKPEEiBTpepwSQdC.cCyHCEgxzSJStpYXFUOpalwHDACIA(YAwIrbcXHerGohGqNHmSbWuVpsFgA.All, yAKobDdHytGnTBMfVqMedHQnyyyH.AttachedOnly);
		this.OHrSdwzOYkGHmdwTvwWNWfLuDBsj = ((this.UAtQcNYEpwsfClFvmAVLeiSSDqRIA != null) ? this.UAtQcNYEpwsfClFvmAVLeiSSDqRIA.Count : 0);
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00002674 File Offset: 0x00000874
	private void WJVDDYEHMVDOJtwNYveepBundRKab()
	{
		this.QeEdDhaNOHAYjeAkUooPnVvXTwFd();
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00002674 File Offset: 0x00000874
	private void CeclIgLnGEeVfErfqAlUGiZNYkLK()
	{
		this.QeEdDhaNOHAYjeAkUooPnVvXTwFd();
	}

	// Token: 0x06000024 RID: 36 RVA: 0x0000267C File Offset: 0x0000087C
	private void QeEdDhaNOHAYjeAkUooPnVvXTwFd()
	{
		this.yRmkMAxGIOJeXQKvneVcaqCRKUbv();
		this.OJesSkDvrXqMVTvKJLaPBOAYOLCh = true;
	}

	// Token: 0x06000025 RID: 37 RVA: 0x0000268B File Offset: 0x0000088B
	private void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
	{
		this.LDVfueSBszhzeUvheiVmovhhsTAI = 0;
		this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb = null;
		this.oDrmXvnRWnYVFwpVClMskBKHIoVV = Guid.Empty;
		this.OaaMDHZQSrAUvcXUTMNcHpkeSEQS = null;
		this.UAtQcNYEpwsfClFvmAVLeiSSDqRIA = null;
		this.GILbxCDTAvkcXnYleHzVNrzVkVPEb = false;
		this.OJesSkDvrXqMVTvKJLaPBOAYOLCh = false;
		this.OHrSdwzOYkGHmdwTvwWNWfLuDBsj = 0;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x000026C9 File Offset: 0x000008C9
	private void DUQjStrYKoFbHymFVnVAcGNNhFtDA(string A_1, object A_2)
	{
		this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb = string.Concat(new string[]
		{
			this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb,
			A_1,
			" = ",
			A_2.ToString(),
			"\n"
		});
	}

	// Token: 0x06000027 RID: 39 RVA: 0x0000E89C File Offset: 0x0000CA9C
	private int RkDdVVtLxlrNafQFvKiRYwsfJzfO(DirectInputAxis A_1, CZEaKadpDBlAwGclwgPyGgHCpZTP A_2)
	{
		int num;
		switch (A_1)
		{
		case DirectInputAxis.X:
			num = A_2.cLtYDLlFQWPUbhuqeJpqePaFXfqV;
			break;
		case DirectInputAxis.Y:
			num = A_2.UydCBCEBwmBRSokMcVkvzNzVaAXH;
			break;
		case DirectInputAxis.Z:
			num = A_2.KvdfQWOaLkUCanghPmNVByMCdbns;
			break;
		case DirectInputAxis.RotationX:
			num = A_2.RQwzJAIqnMvavaAkWzOyUIjHpPtG;
			break;
		case DirectInputAxis.RotationY:
			num = A_2.SbduPZvGMFglOxiONPlslVWuUmII;
			break;
		case DirectInputAxis.RotationZ:
			num = A_2.BPsLWCeErQuRstItdhCRnXdVqLdq;
			break;
		case DirectInputAxis.Slider0:
			num = A_2.pGudsGkvABDnhKnxcHrsVeeFyYkKA[0];
			break;
		case DirectInputAxis.Slider1:
			num = A_2.pGudsGkvABDnhKnxcHrsVeeFyYkKA[1];
			break;
		case DirectInputAxis.VelocityX:
			num = A_2.fDpcnahYzbcRLytsLdcQUTJPQpgRA;
			break;
		case DirectInputAxis.VelocityY:
			num = A_2.ifDBWkCWwixQixYIxFkYoAcjolWqA;
			break;
		case DirectInputAxis.VelocityZ:
			num = A_2.ZwAGjZHtRegiDOEnyzEKcGRMbGjI;
			break;
		case DirectInputAxis.AngularVelocityX:
			num = A_2.vPWYYyvkkXuvyIJMNaJKHKXgxZQiA;
			break;
		case DirectInputAxis.AngularVelocityY:
			num = A_2.PEgZSjXIkxDOPfiChMYQaUjuzzxA;
			break;
		case DirectInputAxis.AngularVelocityZ:
			num = A_2.mDQxWFcNRwANQpEALpKKtYtscuwT;
			break;
		case DirectInputAxis.VelocitySlider0:
			num = A_2.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA[0];
			break;
		case DirectInputAxis.VelocitySlider1:
			num = A_2.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA[1];
			break;
		case DirectInputAxis.AccelerationX:
			num = A_2.LnXLbkYMjrjcBSEHZUwfGwdHUHvm;
			break;
		case DirectInputAxis.AccelerationY:
			num = A_2.psUdqHYgrcdHUjNZeYNKqvaqgXIK;
			break;
		case DirectInputAxis.AccelerationZ:
			num = A_2.QMMhxsfNBfaNBOGVbZAwpPbGLkbN;
			break;
		case DirectInputAxis.AngularAccelerationX:
			num = A_2.TUGbZHkSgKMSUIoUcuZibBvcUbPT;
			break;
		case DirectInputAxis.AngularAccelerationY:
			num = A_2.fzxdRKFrYFkAXpudFEdnVKQZfYcBA;
			break;
		case DirectInputAxis.AngularAccelerationZ:
			num = A_2.UYmLBxxuHRWgafmSMHrfxPvRbHTjA;
			break;
		case DirectInputAxis.AccelerationSlider0:
			num = A_2.EIRJCKLHfLimhdfdtoYXCldhHTDKc[0];
			break;
		case DirectInputAxis.AccelerationSlider1:
			num = A_2.EIRJCKLHfLimhdfdtoYXCldhHTDKc[1];
			break;
		case DirectInputAxis.ForceX:
			num = A_2.AZXAMSysOGSMfyoBpawTexUZmmKX;
			break;
		case DirectInputAxis.ForceY:
			num = A_2.KvyTSOnXnLdQovIwhklaXQcYjlVKA;
			break;
		case DirectInputAxis.ForceZ:
			num = A_2.XONaCMSnXMzKgPMsDEWqIzvOKkzw;
			break;
		case DirectInputAxis.TorqueX:
			num = A_2.MBiqncGTRaDradHVmJRugcbgqkbI;
			break;
		case DirectInputAxis.TorqueY:
			num = A_2.YGZLiCytEfauGidFbtGwpcOdRLdI;
			break;
		case DirectInputAxis.TorqueZ:
			num = A_2.xrPHsNOpktrunBmvdLxfzgYkexmU;
			break;
		case DirectInputAxis.ForceSlider0:
			num = A_2.GMWhroRXhVjKsvKebgiJlVMZqPzJ[0];
			break;
		case DirectInputAxis.ForceSlider1:
			num = A_2.GMWhroRXhVjKsvKebgiJlVMZqPzJ[1];
			break;
		default:
			return 0;
		}
		return num;
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00002702 File Offset: 0x00000902
	private float iILoKzyfhxJaZWuDKwVFNgksEBfbA(int A_1)
	{
		if (A_1 == 0)
		{
			return 0f;
		}
		return MathTools.Clamp((float)MathTools.Abs(A_1) / 65535f * (float)MathTools.Sign(A_1), -1f, 1f);
	}

	// Token: 0x06000029 RID: 41 RVA: 0x00002731 File Offset: 0x00000931
	public void OnDestroy()
	{
		if (this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb != null)
		{
			this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.IdSBLDJadUwIrOcrBdgWsJCKNlfpA();
		}
	}

	// Token: 0x0400000B RID: 11
	private GUIText cdZxQFZnWnCQzmzvCfMCtgNxizID;

	// Token: 0x0400000C RID: 12
	private string UPPHDCKnhTKSflFtJfwIGiFaIDbhb;

	// Token: 0x0400000D RID: 13
	private int LDVfueSBszhzeUvheiVmovhhsTAI;

	// Token: 0x0400000E RID: 14
	private byvVUBNcCwiOuAjAkDeRcCOKUYisA cZPgaEBectqKfKPEEiBTpepwSQdC;

	// Token: 0x0400000F RID: 15
	private aspeLCvPOqtDVhuduJDIPoEjGWlF GYKIuQTjKNfHXEPpHFSFfXSEdPrdb;

	// Token: 0x04000010 RID: 16
	private Guid oDrmXvnRWnYVFwpVClMskBKHIoVV;

	// Token: 0x04000011 RID: 17
	private IList<yddwGWVyTZQqbsEZnaSatmDgbWDi> OaaMDHZQSrAUvcXUTMNcHpkeSEQS;

	// Token: 0x04000012 RID: 18
	private IList<yddwGWVyTZQqbsEZnaSatmDgbWDi> UAtQcNYEpwsfClFvmAVLeiSSDqRIA;

	// Token: 0x04000013 RID: 19
	private bool GILbxCDTAvkcXnYleHzVNrzVkVPEb;

	// Token: 0x04000014 RID: 20
	private bool OJesSkDvrXqMVTvKJLaPBOAYOLCh;

	// Token: 0x04000015 RID: 21
	private bool nhyKIqtYsGllYQbYrAuAVTNnpwyL;

	// Token: 0x04000016 RID: 22
	private int OHrSdwzOYkGHmdwTvwWNWfLuDBsj;

	// Token: 0x04000017 RID: 23
	private TimerRealTime QKXWSHlIjnlQTdhWDUrQkYPIgCJf;
}
