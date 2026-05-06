using System;
using System.Collections.Generic;
using Rewired;
using Rewired.Interfaces;
using Rewired.Internal;
using Rewired.Platforms;
using Rewired.Utils;
using UnityEngine;

// Token: 0x02000004 RID: 4
internal sealed class NjbHscqfaYEPGKtMCzCmPALoCRkn : IElementIdentifierTool
{
	// Token: 0x0600002B RID: 43 RVA: 0x0000274E File Offset: 0x0000094E
	public void Initialize(GUIText text)
	{
		this.cdZxQFZnWnCQzmzvCfMCtgNxizID = text;
		this.ZiniQTFnOQUhgJSlGfJmGRsAohxU = Enum.GetNames(typeof(RawInputAxis));
		this.wQDUXRxRkhQetghmfCrNinIyZtzmA = (int[])Enum.GetValues(typeof(RawInputAxis));
	}

	// Token: 0x0600002C RID: 44 RVA: 0x0000EAA0 File Offset: 0x0000CCA0
	public void Start()
	{
		if (ReInput.isEditor && ReInput.editorPlatform != EditorPlatform.Windows)
		{
			Logger.LogError("Raw Input cannot be run on this platform. You must be running the editor in Windows.");
			return;
		}
		if (ReInput.currentPlatform != Platform.Windows)
		{
			Logger.LogError("Raw Input cannot be run on this build target. Be sure Unity's build target is set to Windows Standalone.");
			return;
		}
		this.dNkdMXPRnTQiPkPXzfcRWAlZLwJH = ReInput.primaryInputManager.inputSource as eJLbozSUjecfeEeeEwSjQuOTaORT;
		if (this.dNkdMXPRnTQiPkPXzfcRWAlZLwJH == null)
		{
			Logger.LogError("Unable to initialize Raw Input! You must add a Rewired Input Manager to the scene and set the input mode to Raw Input.");
			return;
		}
		ReInput.primaryInputManager.SystemDeviceConnectedEvent += new Action(this.WJVDDYEHMVDOJtwNYveepBundRKab);
		ReInput.primaryInputManager.SystemDeviceDisconnectedEvent += new Action(this.CeclIgLnGEeVfErfqAlUGiZNYkLK);
		this.aNSCXOdyNfgynMpIZLrcsvigaXolA();
		this.nhyKIqtYsGllYQbYrAuAVTNnpwyL = true;
	}

	// Token: 0x0600002D RID: 45 RVA: 0x0000EB3C File Offset: 0x0000CD3C
	public void Update()
	{
		if (!this.nhyKIqtYsGllYQbYrAuAVTNnpwyL)
		{
			return;
		}
		this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb = "Raw Input Joystick Element Identifier\n\n";
		this.cdZxQFZnWnCQzmzvCfMCtgNxizID.text = this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb;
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
		if (this.OJesSkDvrXqMVTvKJLaPBOAYOLCh)
		{
			this.aNSCXOdyNfgynMpIZLrcsvigaXolA();
			this.OJesSkDvrXqMVTvKJLaPBOAYOLCh = false;
		}
		int num = ((this.OaaMDHZQSrAUvcXUTMNcHpkeSEQS != null) ? this.OaaMDHZQSrAUvcXUTMNcHpkeSEQS.Count : 0);
		if (num == 0)
		{
			return;
		}
		if (this.LDVfueSBszhzeUvheiVmovhhsTAI < 0)
		{
			this.LDVfueSBszhzeUvheiVmovhhsTAI = num - 1;
		}
		else if (this.LDVfueSBszhzeUvheiVmovhhsTAI >= num)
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
				this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.Unacquire();
			}
			this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb = this.OaaMDHZQSrAUvcXUTMNcHpkeSEQS[this.LDVfueSBszhzeUvheiVmovhhsTAI];
			if (this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb == null)
			{
				return;
			}
			this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.Acquire();
		}
		bool flag2 = false;
		if (this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.vrCCzgFZdKLPSuSxApYIZEeulJSdb is RPvPKJsKVrSRHegDNaIXNZVgazQJ)
		{
			flag2 = true;
		}
		else if (!(this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.vrCCzgFZdKLPSuSxApYIZEeulJSdb is YbFyJnIzDZsqRDTQxJjulkKsEtjcA))
		{
			return;
		}
		if (num > 0)
		{
			this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb = this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb + num.ToString() + " connected devices:\n";
		}
		for (int i = 0; i < num; i++)
		{
			this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb = this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb + this.OaaMDHZQSrAUvcXUTMNcHpkeSEQS[i].VdMGFabTykCobQiZWcidgCWddSkNA + "\n";
		}
		this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb += "\n";
		this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb = string.Concat(new string[]
		{
			this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb,
			"Current RI device ",
			this.LDVfueSBszhzeUvheiVmovhhsTAI.ToString(),
			": \"",
			this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.VdMGFabTykCobQiZWcidgCWddSkNA,
			"\"\n"
		});
		this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb += "(Press + or - to change monitored device id.)\n\n";
		this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Product Name", "\"" + this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.VdMGFabTykCobQiZWcidgCWddSkNA + "\"");
		this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Is Bluetooth Device", this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.vcZuztSPdZUEcboSZeJAgUBCRaBqA);
		if (this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.vcZuztSPdZUEcboSZeJAgUBCRaBqA)
		{
			this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Bluetooth Device Name", "\"" + this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.TrCusDKGGhQuVZJIEObrBtXOmBRN + "\"");
		}
		if (flag2)
		{
			this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Using Custom Driver", "TRUE");
		}
		this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Device Type", this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.teyBQKuyxvhgrLRLyowVylsUQcVx.ToString());
		this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Identifier", new PidVid(this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.abTrfCCKHfVNZPmhsASGYIQPGgoC));
		this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Product Id", this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.MBPZXWqVFFCkMsOIPtanBEDElLBY);
		this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Vendor Id", this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.CjdcgwHeocGcDSePfNNxzYBvFqapA);
		this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb += "\n";
		this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Axis Count", this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.bZptguBEbEaHKDPNPpQgpjseflTl);
		this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Button Count", this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.mDqitlJAISucWInEhPjQZCbJEMooA);
		this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Hat Count", this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.KnqkGYdZaCqLUoEEpfgLTIZyCvmc);
		this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb += "\n";
		if (flag)
		{
			string text = "";
			text = text + "Device Name: \"" + this.OaaMDHZQSrAUvcXUTMNcHpkeSEQS[this.LDVfueSBszhzeUvheiVmovhhsTAI].VdMGFabTykCobQiZWcidgCWddSkNA + "\"\n";
			if (this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.vcZuztSPdZUEcboSZeJAgUBCRaBqA)
			{
				text = text + "Bluetooth Device Name: \"" + this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.TrCusDKGGhQuVZJIEObrBtXOmBRN + "\"\n";
			}
			text = text + "Identifier: " + new PidVid(this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.abTrfCCKHfVNZPmhsASGYIQPGgoC).ToString() + "\n";
			Logger.Log(text);
		}
		if (!flag2)
		{
			YbFyJnIzDZsqRDTQxJjulkKsEtjcA ybFyJnIzDZsqRDTQxJjulkKsEtjcA = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.vrCCzgFZdKLPSuSxApYIZEeulJSdb as YbFyJnIzDZsqRDTQxJjulkKsEtjcA;
			for (int j = 1; j < this.ZiniQTFnOQUhgJSlGfJmGRsAohxU.Length - 1; j++)
			{
				int num2 = this.RkDdVVtLxlrNafQFvKiRYwsfJzfO((RawInputAxis)this.wQDUXRxRkhQetghmfCrNinIyZtzmA[j], 0, ybFyJnIzDZsqRDTQxJjulkKsEtjcA);
				string text2 = this.ZiniQTFnOQUhgJSlGfJmGRsAohxU[j];
				try
				{
					this.DUQjStrYKoFbHymFVnVAcGNNhFtDA(text2, num2.ToString() + " (" + this.iILoKzyfhxJaZWuDKwVFNgksEBfbA(num2).ToString() + ")");
				}
				catch
				{
					this.DUQjStrYKoFbHymFVnVAcGNNhFtDA(text2, "FAILED! Axis value = " + num2.ToString());
				}
			}
			if (ybFyJnIzDZsqRDTQxJjulkKsEtjcA.cvRgPTbQOQprhmrIqazUihDLHhZc > 0)
			{
				for (int k = 0; k < ybFyJnIzDZsqRDTQxJjulkKsEtjcA.cvRgPTbQOQprhmrIqazUihDLHhZc; k++)
				{
					int num3 = this.RkDdVVtLxlrNafQFvKiRYwsfJzfO(RawInputAxis.Other, k, ybFyJnIzDZsqRDTQxJjulkKsEtjcA);
					string text3 = "Other Axis " + k.ToString();
					try
					{
						this.DUQjStrYKoFbHymFVnVAcGNNhFtDA(text3, num3.ToString() + " (" + this.iILoKzyfhxJaZWuDKwVFNgksEBfbA(num3).ToString() + ")");
					}
					catch
					{
						this.DUQjStrYKoFbHymFVnVAcGNNhFtDA(text3, "FAILED! Axis value = " + num3.ToString());
					}
				}
			}
			int[] array = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.xODtnWxOkKdpjjUPbqKVcVQoKHvJ;
			for (int l = 0; l < array.Length; l++)
			{
				int num4 = array[l];
				string text4 = "Hat " + l.ToString();
				this.DUQjStrYKoFbHymFVnVAcGNNhFtDA(text4, num4);
			}
			bool[] array2 = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.LvUKwXgAzNmdSRejgNvhWgcAhxQM;
			string text5 = "";
			for (int m = 0; m < array2.Length; m++)
			{
				if (array2[m])
				{
					if (text5 != "")
					{
						text5 += ", ";
					}
					text5 += m.ToString();
				}
			}
			this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Buttons ", text5);
		}
		else
		{
			RPvPKJsKVrSRHegDNaIXNZVgazQJ rpvPKJsKVrSRHegDNaIXNZVgazQJ = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.vrCCzgFZdKLPSuSxApYIZEeulJSdb as RPvPKJsKVrSRHegDNaIXNZVgazQJ;
			for (int n = 0; n < this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.bZptguBEbEaHKDPNPpQgpjseflTl; n++)
			{
				float num5 = rpvPKJsKVrSRHegDNaIXNZVgazQJ.RkDdVVtLxlrNafQFvKiRYwsfJzfO(n);
				string text6 = n.ToString();
				try
				{
					this.DUQjStrYKoFbHymFVnVAcGNNhFtDA(text6, num5.ToString() + " (" + rpvPKJsKVrSRHegDNaIXNZVgazQJ.xJqsJLgfGiCAukWZRvmJOrQrLLueA(n).ToString() + ")");
				}
				catch
				{
					this.DUQjStrYKoFbHymFVnVAcGNNhFtDA(text6, "FAILED! Axis value = " + num5.ToString());
				}
			}
			int[] array3 = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.xODtnWxOkKdpjjUPbqKVcVQoKHvJ;
			for (int num6 = 0; num6 < this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.KnqkGYdZaCqLUoEEpfgLTIZyCvmc; num6++)
			{
				int num7 = array3[num6];
				string text7 = "Hat " + num6.ToString();
				this.DUQjStrYKoFbHymFVnVAcGNNhFtDA(text7, num7);
			}
			for (int num8 = 0; num8 < this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.QIDnJWjxdMeMWbfOHHbciTrpwUXbA.GyroscopeCount; num8++)
			{
				int bRrzkwUKhXhamKOpqvXgwFHbhymT = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.QIDnJWjxdMeMWbfOHHbciTrpwUXbA.gyroscopes[num8].bRrzkwUKhXhamKOpqvXgwFHbhymT;
				string text8 = "";
				for (int num9 = 0; num9 < bRrzkwUKhXhamKOpqvXgwFHbhymT; num9++)
				{
					float num10 = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.QIDnJWjxdMeMWbfOHHbciTrpwUXbA.gyroscopes[num8].fMhqucJRJNsUdAJvmXXypyMclolM[num9];
					text8 = string.Concat(new string[]
					{
						text8,
						"[",
						num9.ToString(),
						"]: ",
						num10.ToString("f3")
					});
					if (num9 < bRrzkwUKhXhamKOpqvXgwFHbhymT - 1)
					{
						text8 += " ";
					}
				}
				this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Gyro " + num8.ToString(), text8);
			}
			for (int num11 = 0; num11 < this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.QIDnJWjxdMeMWbfOHHbciTrpwUXbA.AccelerometerCount; num11++)
			{
				int bRrzkwUKhXhamKOpqvXgwFHbhymT2 = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.QIDnJWjxdMeMWbfOHHbciTrpwUXbA.accelerometers[num11].bRrzkwUKhXhamKOpqvXgwFHbhymT;
				string text9 = "";
				for (int num12 = 0; num12 < bRrzkwUKhXhamKOpqvXgwFHbhymT2; num12++)
				{
					float num13 = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.QIDnJWjxdMeMWbfOHHbciTrpwUXbA.accelerometers[num11].fMhqucJRJNsUdAJvmXXypyMclolM[num12];
					text9 = string.Concat(new string[]
					{
						text9,
						"[",
						num12.ToString(),
						"]: ",
						num13.ToString("f3")
					});
					if (num12 < bRrzkwUKhXhamKOpqvXgwFHbhymT2 - 1)
					{
						text9 += " ";
					}
				}
				this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Accelerometer " + num11.ToString(), text9);
			}
			for (int num14 = 0; num14 < this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.QIDnJWjxdMeMWbfOHHbciTrpwUXbA.TouchpadCount; num14++)
			{
				liTsYutoFOvrpNKmHVndAdhSDnQZ liTsYutoFOvrpNKmHVndAdhSDnQZ = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.QIDnJWjxdMeMWbfOHHbciTrpwUXbA.touchpads[num14];
				int num15 = liTsYutoFOvrpNKmHVndAdhSDnQZ.YvDDONNkSwUpVINRGYwGOQghIGOb.Length;
				string text10 = "";
				for (int num16 = 0; num16 < num15; num16++)
				{
					liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData touchData = liTsYutoFOvrpNKmHVndAdhSDnQZ.YvDDONNkSwUpVINRGYwGOQghIGOb[num16];
					text10 = string.Concat(new string[]
					{
						text10,
						"Touch ",
						num16.ToString(),
						": Is Touching = ",
						touchData.isTouching.ToString(),
						"\n"
					});
					text10 = string.Concat(new string[]
					{
						text10,
						"Touch ",
						num16.ToString(),
						": Touch Id = ",
						touchData.touchId.ToString(),
						"\n"
					});
					text10 = string.Concat(new string[]
					{
						text10,
						"Touch ",
						num16.ToString(),
						": Position = ",
						touchData.positionX.ToString(),
						", ",
						touchData.positionY.ToString(),
						"\n"
					});
					text10 = string.Concat(new string[]
					{
						text10,
						"Touch ",
						num16.ToString(),
						": Abs Position = ",
						touchData.positionAbsX.ToString(),
						", ",
						touchData.positionAbsY.ToString(),
						" (",
						touchData.positionRawX.ToString(),
						", ",
						touchData.positionRawY.ToString(),
						")\n"
					});
				}
				this.FKlAMCvgaVZNSkJUWwQoJmOjSBYK("Touchpad " + num14.ToString(), text10);
			}
			bool[] array4 = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.LvUKwXgAzNmdSRejgNvhWgcAhxQM;
			string text11 = "";
			for (int num17 = 0; num17 < array4.Length; num17++)
			{
				if (array4[num17])
				{
					if (text11 != "")
					{
						text11 += ", ";
					}
					text11 += num17.ToString();
				}
			}
			this.DUQjStrYKoFbHymFVnVAcGNNhFtDA("Buttons ", text11);
		}
		this.cdZxQFZnWnCQzmzvCfMCtgNxizID.text = this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb;
	}

	// Token: 0x0600002E RID: 46 RVA: 0x00002786 File Offset: 0x00000986
	public void OnDestroy()
	{
		if (this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb != null)
		{
			this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.Unacquire();
		}
	}

	// Token: 0x0600002F RID: 47 RVA: 0x0000279B File Offset: 0x0000099B
	private void aNSCXOdyNfgynMpIZLrcsvigaXolA()
	{
		this.OaaMDHZQSrAUvcXUTMNcHpkeSEQS = this.dNkdMXPRnTQiPkPXzfcRWAlZLwJH.GetJoysticks<tVSaMDynmJvIIodDFfUwdLkXbzqo>();
	}

	// Token: 0x06000030 RID: 48 RVA: 0x000027AE File Offset: 0x000009AE
	private void WJVDDYEHMVDOJtwNYveepBundRKab()
	{
		this.QeEdDhaNOHAYjeAkUooPnVvXTwFd();
	}

	// Token: 0x06000031 RID: 49 RVA: 0x000027AE File Offset: 0x000009AE
	private void CeclIgLnGEeVfErfqAlUGiZNYkLK()
	{
		this.QeEdDhaNOHAYjeAkUooPnVvXTwFd();
	}

	// Token: 0x06000032 RID: 50 RVA: 0x000027B6 File Offset: 0x000009B6
	private void QeEdDhaNOHAYjeAkUooPnVvXTwFd()
	{
		this.yRmkMAxGIOJeXQKvneVcaqCRKUbv();
		this.OJesSkDvrXqMVTvKJLaPBOAYOLCh = true;
	}

	// Token: 0x06000033 RID: 51 RVA: 0x000027C5 File Offset: 0x000009C5
	private void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
	{
		this.LDVfueSBszhzeUvheiVmovhhsTAI = 0;
		this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb = null;
		this.oDrmXvnRWnYVFwpVClMskBKHIoVV = Guid.Empty;
		this.OaaMDHZQSrAUvcXUTMNcHpkeSEQS = null;
		this.GILbxCDTAvkcXnYleHzVNrzVkVPEb = false;
		this.OJesSkDvrXqMVTvKJLaPBOAYOLCh = false;
	}

	// Token: 0x06000034 RID: 52 RVA: 0x000027F5 File Offset: 0x000009F5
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

	// Token: 0x06000035 RID: 53 RVA: 0x0000282E File Offset: 0x00000A2E
	private void FKlAMCvgaVZNSkJUWwQoJmOjSBYK(string A_1, object A_2)
	{
		this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb = string.Concat(new string[]
		{
			this.UPPHDCKnhTKSflFtJfwIGiFaIDbhb,
			A_1,
			":\n",
			A_2.ToString(),
			"\n"
		});
	}

	// Token: 0x06000036 RID: 54 RVA: 0x00002867 File Offset: 0x00000A67
	private int RkDdVVtLxlrNafQFvKiRYwsfJzfO(RawInputAxis A_1, int A_2, YbFyJnIzDZsqRDTQxJjulkKsEtjcA A_3)
	{
		return A_3.RkDdVVtLxlrNafQFvKiRYwsfJzfO(A_1, A_2);
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00002702 File Offset: 0x00000902
	private float iILoKzyfhxJaZWuDKwVFNgksEBfbA(int A_1)
	{
		if (A_1 == 0)
		{
			return 0f;
		}
		return MathTools.Clamp((float)MathTools.Abs(A_1) / 65535f * (float)MathTools.Sign(A_1), -1f, 1f);
	}

	// Token: 0x04000018 RID: 24
	private GUIText cdZxQFZnWnCQzmzvCfMCtgNxizID;

	// Token: 0x04000019 RID: 25
	private string UPPHDCKnhTKSflFtJfwIGiFaIDbhb;

	// Token: 0x0400001A RID: 26
	private int LDVfueSBszhzeUvheiVmovhhsTAI;

	// Token: 0x0400001B RID: 27
	private eJLbozSUjecfeEeeEwSjQuOTaORT dNkdMXPRnTQiPkPXzfcRWAlZLwJH;

	// Token: 0x0400001C RID: 28
	private tVSaMDynmJvIIodDFfUwdLkXbzqo GYKIuQTjKNfHXEPpHFSFfXSEdPrdb;

	// Token: 0x0400001D RID: 29
	private Guid oDrmXvnRWnYVFwpVClMskBKHIoVV;

	// Token: 0x0400001E RID: 30
	private IList<tVSaMDynmJvIIodDFfUwdLkXbzqo> OaaMDHZQSrAUvcXUTMNcHpkeSEQS;

	// Token: 0x0400001F RID: 31
	private bool GILbxCDTAvkcXnYleHzVNrzVkVPEb;

	// Token: 0x04000020 RID: 32
	private bool OJesSkDvrXqMVTvKJLaPBOAYOLCh;

	// Token: 0x04000021 RID: 33
	private bool nhyKIqtYsGllYQbYrAuAVTNnpwyL;

	// Token: 0x04000022 RID: 34
	private string[] ZiniQTFnOQUhgJSlGfJmGRsAohxU;

	// Token: 0x04000023 RID: 35
	private int[] wQDUXRxRkhQetghmfCrNinIyZtzmA;
}
