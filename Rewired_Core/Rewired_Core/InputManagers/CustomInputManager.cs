using System;
using System.Collections.Generic;
using Rewired.Config;
using Rewired.Data.Mapping;
using Rewired.Interfaces;
using Rewired.Platforms;
using Rewired.Platforms.Custom;
using Rewired.Utils;

namespace Rewired.InputManagers
{
	// Token: 0x020001FB RID: 507
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal class CustomInputManager : PlatformInputManager
	{
		// Token: 0x0600184A RID: 6218 RVA: 0x0007BC60 File Offset: 0x00079E60
		public CustomInputManager(CustomInputSource A_1, UpdateLoopSetting A_2, Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> A_3, Func<int> A_4)
		{
			this.vlEaTwJHipDxiDTFaQYUnwdaaFeAD = A_1;
			this.VnmmjYFpKKNjbFQmYemlTCcWNYVg = A_3;
			this.UlVKSjvJNewvqEIUVMoLrWDFiTpL = A_4;
			this.cXEkpRTOpvcdAAiKYFUsbsMRCNJk = this;
			try
			{
				this.gLewQicHKRzcwLVguIMGNytgzUOL = new Action<int, ControllerDataUpdater>(this.UpdateControllerData);
				A_1.HXthKcBabojwhJZinuNzYUXyTYNo += new Action(this.SystemDeviceConnected);
				A_1.aOaxiPrKWBeBhzuDASrUlKoTqAqF += new Action(this.SystemDeviceDisconnected);
			}
			catch (Exception)
			{
				this.OnDestroy();
				throw;
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x0600184B RID: 6219 RVA: 0x00022EAF File Offset: 0x000210AF
		[CustomObfuscation(rename = false)]
		public override int deviceCount
		{
			get
			{
				return this.DvQFvJCEeJLWmaxBypKjhwiIrqhfb;
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x0600184C RID: 6220 RVA: 0x00022EB7 File Offset: 0x000210B7
		[CustomObfuscation(rename = false)]
		public override PlatformInputManager primaryInputManager
		{
			get
			{
				return this.cXEkpRTOpvcdAAiKYFUsbsMRCNJk;
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x0600184D RID: 6221 RVA: 0x0001534B File Offset: 0x0001354B
		[CustomObfuscation(rename = false)]
		public override IInputSource inputSource
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x0600184E RID: 6222 RVA: 0x00022EBF File Offset: 0x000210BF
		[CustomObfuscation(rename = false)]
		public override InputSource inputSourceType
		{
			get
			{
				return this.vlEaTwJHipDxiDTFaQYUnwdaaFeAD.wlZLrdRieZhXTiSIujorIzkcOGmQ;
			}
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x00022ECC File Offset: 0x000210CC
		[CustomObfuscation(rename = false)]
		public override void Initialize()
		{
			this.fBGufrXFKkbPovkbWTiJhyOVUpxJ = new CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT();
			this.iSTjeGCfVygFUgOZOXyTsxQPTSiV = new List<CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT>();
			this.bbMcCABNdPULEUjKOCipSBSTBOyAA = true;
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x00022EEB File Offset: 0x000210EB
		[CustomObfuscation(rename = false)]
		public override void Update(UpdateLoopType updateLoop)
		{
			this.HIKEzoEdGpNEQfkipkxcWkjdmhcN = updateLoop;
			if (!this.vlEaTwJHipDxiDTFaQYUnwdaaFeAD.isReady)
			{
				return;
			}
			this.vlEaTwJHipDxiDTFaQYUnwdaaFeAD.Update();
			if (this.bbMcCABNdPULEUjKOCipSBSTBOyAA)
			{
				this.eYlvPYGBBYzYcJyRJGhkgMayBFux();
			}
			this.TMxNiWkzBSieGplKtHKuLlHryDuE();
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x00022F21 File Offset: 0x00021121
		[CustomObfuscation(rename = false)]
		public override void OnDestroy()
		{
			if (this.vlEaTwJHipDxiDTFaQYUnwdaaFeAD != null)
			{
				this.vlEaTwJHipDxiDTFaQYUnwdaaFeAD.Dispose();
			}
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x00022F36 File Offset: 0x00021136
		[CustomObfuscation(rename = false)]
		public override Action<int, ControllerDataUpdater> GetInputDataUpdateDelegate()
		{
			return this.gLewQicHKRzcwLVguIMGNytgzUOL;
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x0007BCE4 File Offset: 0x00079EE4
		[CustomObfuscation(rename = false)]
		public override void UpdateControllerData(int inputManagerId, ControllerDataUpdater data)
		{
			for (int i = 0; i < this.DvQFvJCEeJLWmaxBypKjhwiIrqhfb; i++)
			{
				if (this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i].inputManagerId == inputManagerId)
				{
					this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i].FillData(data);
					return;
				}
			}
			Logger.LogError("Invalid joystick Id " + inputManagerId.ToString() + "!");
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x00022F3E File Offset: 0x0002113E
		[CustomObfuscation(rename = false)]
		public override void SystemDeviceConnected()
		{
			this.bbMcCABNdPULEUjKOCipSBSTBOyAA = true;
			if (this._SystemDeviceConnectedEvent != null)
			{
				this._SystemDeviceConnectedEvent.Invoke();
			}
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x00022F5A File Offset: 0x0002115A
		[CustomObfuscation(rename = false)]
		public override void SystemDeviceDisconnected()
		{
			this.bbMcCABNdPULEUjKOCipSBSTBOyAA = true;
			if (this._SystemDeviceDisconnectedEvent != null)
			{
				this._SystemDeviceDisconnectedEvent.Invoke();
			}
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x00011D31 File Offset: 0x0000FF31
		[CustomObfuscation(rename = false)]
		public override void SetUnityJoystickId(int joystickId, int unityJoystickIndex)
		{
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x0001534B File Offset: 0x0001354B
		[CustomObfuscation(rename = false)]
		public override IUnifiedMouseSource GetUnifiedMouseSource()
		{
			return null;
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x0001534B File Offset: 0x0001354B
		[CustomObfuscation(rename = false)]
		public override IUnifiedKeyboardSource GetUnifiedKeyboardSource()
		{
			return null;
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x0007BD44 File Offset: 0x00079F44
		private void eEQZFvdEwxCDgpPhghaIdNFXpejWA(CustomInputSource.Joystick[] A_1)
		{
			int num = 0;
			List<CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT> list = this.iSTjeGCfVygFUgOZOXyTsxQPTSiV;
			int dvQFvJCEeJLWmaxBypKjhwiIrqhfb = this.DvQFvJCEeJLWmaxBypKjhwiIrqhfb;
			this.iSTjeGCfVygFUgOZOXyTsxQPTSiV = new List<CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT>();
			for (int i = 0; i < A_1.Length; i++)
			{
				if (A_1[i] != null)
				{
					CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT fzrvikwzDstPcmWllBAEkfyTTaPT = new CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT(this.vlEaTwJHipDxiDTFaQYUnwdaaFeAD, A_1[i].systemId, A_1[i].unityId, A_1[i], this.vlEaTwJHipDxiDTFaQYUnwdaaFeAD.wlZLrdRieZhXTiSIujorIzkcOGmQ, A_1[i].extension, this.VnmmjYFpKKNjbFQmYemlTCcWNYVg);
					this.iSTjeGCfVygFUgOZOXyTsxQPTSiV.Add(fzrvikwzDstPcmWllBAEkfyTTaPT);
					num++;
				}
			}
			this.DvQFvJCEeJLWmaxBypKjhwiIrqhfb = num;
			this.cDLGDxfahLaMxbDRGKhOQlELxjHsA(dvQFvJCEeJLWmaxBypKjhwiIrqhfb, num, list, this.iSTjeGCfVygFUgOZOXyTsxQPTSiV);
			for (int j = 0; j < num; j++)
			{
				if (this._UpdateControllerInfoEvent != null)
				{
					this._UpdateControllerInfoEvent.Invoke(new UpdateControllerInfoEventArgs(this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[j]));
				}
			}
			this.xpQsVkEffxIEPbBxqkpkwmNZmUow(list, this.iSTjeGCfVygFUgOZOXyTsxQPTSiV, false);
			this.xpQsVkEffxIEPbBxqkpkwmNZmUow(this.iSTjeGCfVygFUgOZOXyTsxQPTSiV, list, true);
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x0007BE30 File Offset: 0x0007A030
		private void TMxNiWkzBSieGplKtHKuLlHryDuE()
		{
			for (int i = 0; i < this.DvQFvJCEeJLWmaxBypKjhwiIrqhfb; i++)
			{
				this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i].Update();
			}
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x0007BE60 File Offset: 0x0007A060
		private void cDLGDxfahLaMxbDRGKhOQlELxjHsA(int A_1, int A_2, List<CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT> A_3, List<CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT> A_4)
		{
			if (A_2 > 0)
			{
				A_4.Sort(new Comparison<CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT>(CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT.zHnHjlFDRrEAuLYTZNAAOqrLqUZO));
			}
			if (A_1 > 0 && A_2 > 0)
			{
				this.egPkQaUvIFqjLaeADBTiUnnDCojp(A_2, A_4, A_1, A_3, CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.QOveFauDBedbPiLPYuxWuIwcGWxGb.Exact);
				if (this.vlEaTwJHipDxiDTFaQYUnwdaaFeAD.useApproximateMatching)
				{
					this.egPkQaUvIFqjLaeADBTiUnnDCojp(A_2, A_4, A_1, A_3, CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.QOveFauDBedbPiLPYuxWuIwcGWxGb.Approximate);
				}
			}
			this.mtRtYVyWzojkCMOqybQcgPlQxzyn(A_2, A_4, CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.QOveFauDBedbPiLPYuxWuIwcGWxGb.Exact);
			if (this.vlEaTwJHipDxiDTFaQYUnwdaaFeAD.useApproximateMatching)
			{
				this.mtRtYVyWzojkCMOqybQcgPlQxzyn(A_2, A_4, CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.QOveFauDBedbPiLPYuxWuIwcGWxGb.Approximate);
			}
			for (int i = 0; i < A_2; i++)
			{
				CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT fzrvikwzDstPcmWllBAEkfyTTaPT = A_4[i];
				if (fzrvikwzDstPcmWllBAEkfyTTaPT != null && fzrvikwzDstPcmWllBAEkfyTTaPT.inputManagerId < 0)
				{
					fzrvikwzDstPcmWllBAEkfyTTaPT.inputManagerId = this.FPtRPdpElsjxWHjfIsrZwHGsIEXEA(A_4);
					fzrvikwzDstPcmWllBAEkfyTTaPT.rewiredId = ReInput.GetNewJoystickId();
					this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.XDkWtdIRpYmqsRLMnYYZFeZOYzGh(fzrvikwzDstPcmWllBAEkfyTTaPT);
				}
			}
			A_4.Sort(new Comparison<CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT>(CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT.SAhwPrHbaVdrdadYHZINsBelzcxx));
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x0007BF30 File Offset: 0x0007A130
		private void ZJmKzYAcBWFLbnUOkfAaIcxiDSRKA(List<CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT> A_1, int A_2, int A_3)
		{
			int count = A_1.Count;
			for (int i = 0; i < count; i++)
			{
				if (i != A_2 && A_1[i] != null && A_1[i].inputManagerId == A_3)
				{
					A_1[i].inputManagerId = -1;
				}
			}
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x0007BF7C File Offset: 0x0007A17C
		private bool BABUsasDLArOPNfCHssPFaxvSONk(List<CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT> A_1, int A_2)
		{
			int count = A_1.Count;
			for (int i = 0; i < count; i++)
			{
				if (A_1[i] != null && A_1[i].inputManagerId == A_2)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x0007BFB8 File Offset: 0x0007A1B8
		private int FPtRPdpElsjxWHjfIsrZwHGsIEXEA(List<CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT> A_1)
		{
			int num = 0;
			for (;;)
			{
				bool flag = false;
				int count = A_1.Count;
				for (int i = 0; i < count; i++)
				{
					if (A_1[i] != null && A_1[i].inputManagerId == num)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					break;
				}
				num++;
			}
			return num;
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x0007C004 File Offset: 0x0007A204
		private bool HBUSdMvhHdLRWhnxObuTBxwzYTeY(List<CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT> A_1, int A_2)
		{
			if (A_1 == null)
			{
				return false;
			}
			for (int i = 0; i < A_1.Count; i++)
			{
				if (A_1[i].rewiredId == A_2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x0007C03C File Offset: 0x0007A23C
		private void egPkQaUvIFqjLaeADBTiUnnDCojp(int A_1, List<CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT> A_2, int A_3, List<CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT> A_4, CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.QOveFauDBedbPiLPYuxWuIwcGWxGb A_5)
		{
			int num = ((A_5 == CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.QOveFauDBedbPiLPYuxWuIwcGWxGb.Exact) ? 2 : 1);
			for (int i = 0; i < A_1; i++)
			{
				CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT fzrvikwzDstPcmWllBAEkfyTTaPT = A_2[i];
				if (fzrvikwzDstPcmWllBAEkfyTTaPT != null && fzrvikwzDstPcmWllBAEkfyTTaPT.inputManagerId < 0)
				{
					for (int j = 0; j < A_3; j++)
					{
						CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT fzrvikwzDstPcmWllBAEkfyTTaPT2 = A_4[j];
						if (fzrvikwzDstPcmWllBAEkfyTTaPT2 != null && !this.HBUSdMvhHdLRWhnxObuTBxwzYTeY(A_2, fzrvikwzDstPcmWllBAEkfyTTaPT2.rewiredId) && fzrvikwzDstPcmWllBAEkfyTTaPT.kDrsWkMmAXAdaUqGRIoDPUeKTcGO(fzrvikwzDstPcmWllBAEkfyTTaPT2) >= num)
						{
							fzrvikwzDstPcmWllBAEkfyTTaPT.inputManagerId = fzrvikwzDstPcmWllBAEkfyTTaPT2.inputManagerId;
							fzrvikwzDstPcmWllBAEkfyTTaPT.rewiredId = fzrvikwzDstPcmWllBAEkfyTTaPT2.rewiredId;
							this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.XDkWtdIRpYmqsRLMnYYZFeZOYzGh(fzrvikwzDstPcmWllBAEkfyTTaPT);
						}
					}
				}
			}
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x0007C0D0 File Offset: 0x0007A2D0
		private void mtRtYVyWzojkCMOqybQcgPlQxzyn(int A_1, List<CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT> A_2, CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.QOveFauDBedbPiLPYuxWuIwcGWxGb A_3)
		{
			for (int i = 0; i < A_1; i++)
			{
				CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT fzrvikwzDstPcmWllBAEkfyTTaPT = A_2[i];
				if (fzrvikwzDstPcmWllBAEkfyTTaPT != null && fzrvikwzDstPcmWllBAEkfyTTaPT.inputManagerId < 0)
				{
					CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.vHEnGjvEjIQUCTdsAfZTcVFhOffC vHEnGjvEjIQUCTdsAfZTcVFhOffC = null;
					foreach (CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.vHEnGjvEjIQUCTdsAfZTcVFhOffC vHEnGjvEjIQUCTdsAfZTcVFhOffC2 in this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.EwuVocvtFhGmFmtGkdWPubhJEtWi(fzrvikwzDstPcmWllBAEkfyTTaPT, A_3))
					{
						if (!this.HBUSdMvhHdLRWhnxObuTBxwzYTeY(A_2, vHEnGjvEjIQUCTdsAfZTcVFhOffC2.gxOjfQMnwQucXEtioEavKZpGQMfv) && vHEnGjvEjIQUCTdsAfZTcVFhOffC2.imPLhtjrmTZjBwVizOAOtvxnHHyA >= 0)
						{
							vHEnGjvEjIQUCTdsAfZTcVFhOffC = vHEnGjvEjIQUCTdsAfZTcVFhOffC2;
							break;
						}
					}
					if (vHEnGjvEjIQUCTdsAfZTcVFhOffC != null)
					{
						int num = vHEnGjvEjIQUCTdsAfZTcVFhOffC.imPLhtjrmTZjBwVizOAOtvxnHHyA;
						if (!this.BABUsasDLArOPNfCHssPFaxvSONk(A_2, num))
						{
							num = this.FPtRPdpElsjxWHjfIsrZwHGsIEXEA(A_2);
							vHEnGjvEjIQUCTdsAfZTcVFhOffC.imPLhtjrmTZjBwVizOAOtvxnHHyA = num;
						}
						fzrvikwzDstPcmWllBAEkfyTTaPT.inputManagerId = num;
						fzrvikwzDstPcmWllBAEkfyTTaPT.rewiredId = vHEnGjvEjIQUCTdsAfZTcVFhOffC.gxOjfQMnwQucXEtioEavKZpGQMfv;
						this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.XDkWtdIRpYmqsRLMnYYZFeZOYzGh(fzrvikwzDstPcmWllBAEkfyTTaPT);
					}
				}
			}
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x0007C1B4 File Offset: 0x0007A3B4
		private void eYlvPYGBBYzYcJyRJGhkgMayBFux()
		{
			CustomInputSource.Joystick[] array = this.vlEaTwJHipDxiDTFaQYUnwdaaFeAD.EZKypCYZOeRqjzPDloKzjvuLbYMV();
			if (this.FvRTDiDvPgdrEIwCTpErxHrvfdmC(array))
			{
				this.eEQZFvdEwxCDgpPhghaIdNFXpejWA(array);
			}
			this.bbMcCABNdPULEUjKOCipSBSTBOyAA = false;
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x0007C1E4 File Offset: 0x0007A3E4
		private bool FvRTDiDvPgdrEIwCTpErxHrvfdmC(CustomInputSource.Joystick[] A_1)
		{
			int num = A_1.Length;
			int count = this.iSTjeGCfVygFUgOZOXyTsxQPTSiV.Count;
			if (num != count)
			{
				return true;
			}
			for (int i = 0; i < num; i++)
			{
				if (A_1[i] != null)
				{
					long? systemId = A_1[i].systemId;
					bool flag = false;
					for (int j = 0; j < count; j++)
					{
						if (this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[j] != null)
						{
							long? num2 = systemId;
							long? num3 = this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[j].systemId;
							if ((num2.GetValueOrDefault() == num3.GetValueOrDefault()) & (num2 != null == (num3 != null)))
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						return true;
					}
				}
			}
			for (int k = 0; k < count; k++)
			{
				if (this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[k] != null)
				{
					long? systemId2 = this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[k].systemId;
					bool flag2 = false;
					for (int l = 0; l < num; l++)
					{
						if (A_1[l] != null)
						{
							long? num3 = systemId2;
							long? num2 = A_1[l].systemId;
							if ((num3.GetValueOrDefault() == num2.GetValueOrDefault()) & (num3 != null == (num2 != null)))
							{
								flag2 = true;
								break;
							}
						}
					}
					if (!flag2)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x0007C318 File Offset: 0x0007A518
		private void xpQsVkEffxIEPbBxqkpkwmNZmUow(List<CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT> A_1, List<CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT> A_2, bool A_3)
		{
			if (A_1 == null)
			{
				return;
			}
			int num = ((A_1 != null) ? A_1.Count : 0);
			int num2 = ((A_2 != null) ? A_2.Count : 0);
			for (int i = 0; i < num; i++)
			{
				CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT fzrvikwzDstPcmWllBAEkfyTTaPT = A_1[i];
				if (fzrvikwzDstPcmWllBAEkfyTTaPT != null)
				{
					bool flag = false;
					if (A_2 != null)
					{
						for (int j = 0; j < num2; j++)
						{
							CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT fzrvikwzDstPcmWllBAEkfyTTaPT2 = A_2[j];
							if (fzrvikwzDstPcmWllBAEkfyTTaPT2 != null && fzrvikwzDstPcmWllBAEkfyTTaPT.rewiredId == fzrvikwzDstPcmWllBAEkfyTTaPT2.rewiredId)
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						this.TFeSlEUbTlXAQYHKPWUvKpNoDnsM(A_1[i], A_3);
					}
				}
			}
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x00022F76 File Offset: 0x00021176
		private void TFeSlEUbTlXAQYHKPWUvKpNoDnsM(CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT A_1, bool A_2)
		{
			if (A_2)
			{
				A_1.jNAYRuYupUWiWFsHhUDrMaLZjnng();
			}
			this.qIBMszwElsjIHIWwKqCWNWaUahXj(A_1, A_2);
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x00022F89 File Offset: 0x00021189
		private void qIBMszwElsjIHIWwKqCWNWaUahXj(CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT A_1, bool A_2)
		{
			if (A_2)
			{
				if (this._DeviceConnectedEvent != null)
				{
					this._DeviceConnectedEvent.Invoke(A_1.ToBridgedController());
					return;
				}
			}
			else if (this._DeviceDisconnectedEvent != null)
			{
				this._DeviceDisconnectedEvent.Invoke(A_1.ToControllerDisconnectedEventArgs());
			}
		}

		// Token: 0x04000F17 RID: 3863
		private List<CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT> iSTjeGCfVygFUgOZOXyTsxQPTSiV;

		// Token: 0x04000F18 RID: 3864
		private int DvQFvJCEeJLWmaxBypKjhwiIrqhfb;

		// Token: 0x04000F19 RID: 3865
		private CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT fBGufrXFKkbPovkbWTiJhyOVUpxJ;

		// Token: 0x04000F1A RID: 3866
		private UpdateLoopType HIKEzoEdGpNEQfkipkxcWkjdmhcN;

		// Token: 0x04000F1B RID: 3867
		private Action<int, ControllerDataUpdater> gLewQicHKRzcwLVguIMGNytgzUOL;

		// Token: 0x04000F1C RID: 3868
		private PlatformInputManager cXEkpRTOpvcdAAiKYFUsbsMRCNJk;

		// Token: 0x04000F1D RID: 3869
		private CustomInputSource vlEaTwJHipDxiDTFaQYUnwdaaFeAD;

		// Token: 0x04000F1E RID: 3870
		private bool bbMcCABNdPULEUjKOCipSBSTBOyAA;

		// Token: 0x04000F1F RID: 3871
		private Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> VnmmjYFpKKNjbFQmYemlTCcWNYVg;

		// Token: 0x04000F20 RID: 3872
		private Func<int> UlVKSjvJNewvqEIUVMoLrWDFiTpL;

		// Token: 0x020001FC RID: 508
		private class FZRVIKWzDstPcmWllBAEkfyTTaPT : IInputManagerJoystick, IInputManagerJoystickPublic
		{
			// Token: 0x17000545 RID: 1349
			// (get) Token: 0x06001867 RID: 6247 RVA: 0x00022FC1 File Offset: 0x000211C1
			public int AvoSnKXNIKIhHipZNqbPoBVMMcse
			{
				get
				{
					if (this.KiSaRBHKMywUcfzgotveIUBZgool == null)
					{
						return 0;
					}
					return this.KiSaRBHKMywUcfzgotveIUBZgool.buttonCount;
				}
			}

			// Token: 0x17000546 RID: 1350
			// (get) Token: 0x06001868 RID: 6248 RVA: 0x00022FD8 File Offset: 0x000211D8
			public int LHBxYsXBLidFtkItFCQHFIRiEKohB
			{
				get
				{
					if (this.KiSaRBHKMywUcfzgotveIUBZgool == null)
					{
						return 0;
					}
					return this.KiSaRBHKMywUcfzgotveIUBZgool.axisCount;
				}
			}

			// Token: 0x17000547 RID: 1351
			// (get) Token: 0x06001869 RID: 6249 RVA: 0x00022FEF File Offset: 0x000211EF
			// (set) Token: 0x0600186A RID: 6250 RVA: 0x00022FF7 File Offset: 0x000211F7
			[CustomObfuscation(rename = false)]
			public int rewiredId
			{
				get
				{
					return this.jZYwilpkjmPeixqrDbqOmITkArVs;
				}
				set
				{
					this.jZYwilpkjmPeixqrDbqOmITkArVs = value;
				}
			}

			// Token: 0x17000548 RID: 1352
			// (get) Token: 0x0600186B RID: 6251 RVA: 0x00023000 File Offset: 0x00021200
			// (set) Token: 0x0600186C RID: 6252 RVA: 0x00023008 File Offset: 0x00021208
			[CustomObfuscation(rename = false)]
			public int inputManagerId
			{
				get
				{
					return this.sKhvTTZIufEdoDZboFYwalzeSdncA;
				}
				set
				{
					this.sKhvTTZIufEdoDZboFYwalzeSdncA = value;
				}
			}

			// Token: 0x17000549 RID: 1353
			// (get) Token: 0x0600186D RID: 6253 RVA: 0x0007C3A4 File Offset: 0x0007A5A4
			[CustomObfuscation(rename = false)]
			public string name
			{
				get
				{
					string text = ((!string.IsNullOrEmpty(this.KiSaRBHKMywUcfzgotveIUBZgool.customName)) ? this.KiSaRBHKMywUcfzgotveIUBZgool.customName : this.narFYrASpTORiVvAHnQPSmRtmJjYA);
					if (text == "Unknown Controller")
					{
						text = this.XzelDyNwykabQDIwPYkakWHySIJG;
					}
					return text;
				}
			}

			// Token: 0x1700054A RID: 1354
			// (get) Token: 0x0600186E RID: 6254 RVA: 0x00023011 File Offset: 0x00021211
			[CustomObfuscation(rename = false)]
			public long? systemId
			{
				get
				{
					return this.rGqGtUBhGfYDHpMQSoLSEkEeiHCcc;
				}
			}

			// Token: 0x1700054B RID: 1355
			// (get) Token: 0x0600186F RID: 6255 RVA: 0x00023019 File Offset: 0x00021219
			[CustomObfuscation(rename = false)]
			public int unityId
			{
				get
				{
					return this.oymfhKIAXGXvWtCjgDEBTdNTyWbH;
				}
			}

			// Token: 0x1700054C RID: 1356
			// (get) Token: 0x06001870 RID: 6256 RVA: 0x00023021 File Offset: 0x00021221
			[CustomObfuscation(rename = false)]
			public Guid instanceGuid
			{
				get
				{
					if (this.rGqGtUBhGfYDHpMQSoLSEkEeiHCcc == null)
					{
						return Guid.Empty;
					}
					return MiscTools.CreateGuidHashSHA1(this.name + "_" + this.rGqGtUBhGfYDHpMQSoLSEkEeiHCcc.ToString());
				}
			}

			// Token: 0x1700054D RID: 1357
			// (get) Token: 0x06001871 RID: 6257 RVA: 0x0002305C File Offset: 0x0002125C
			[CustomObfuscation(rename = false)]
			public Guid persistentGuid
			{
				get
				{
					return this.instanceGuid;
				}
			}

			// Token: 0x1700054E RID: 1358
			// (get) Token: 0x06001872 RID: 6258 RVA: 0x00023064 File Offset: 0x00021264
			[CustomObfuscation(rename = false)]
			public Controller.Extension extension
			{
				get
				{
					return this.pOzQHFNghsxaWYhslJtrJkCHccVH;
				}
			}

			// Token: 0x06001873 RID: 6259 RVA: 0x00011D31 File Offset: 0x0000FF31
			[CustomObfuscation(rename = false)]
			public void SetVibration(float amount, int motorIndex)
			{
			}

			// Token: 0x06001874 RID: 6260 RVA: 0x00011D31 File Offset: 0x0000FF31
			[CustomObfuscation(rename = false)]
			public void StopVibration()
			{
			}

			// Token: 0x06001875 RID: 6261 RVA: 0x0007C3EC File Offset: 0x0007A5EC
			public FZRVIKWzDstPcmWllBAEkfyTTaPT(CustomInputSource A_1, long? A_2, int A_3, CustomInputSource.Joystick A_4, InputSource A_5, Controller.Extension A_6, Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> A_7)
			{
				this.vlEaTwJHipDxiDTFaQYUnwdaaFeAD = A_1;
				this.wlZLrdRieZhXTiSIujorIzkcOGmQ = A_5;
				this.rGqGtUBhGfYDHpMQSoLSEkEeiHCcc = A_2;
				this.KiSaRBHKMywUcfzgotveIUBZgool = A_4;
				this.oymfhKIAXGXvWtCjgDEBTdNTyWbH = A_3;
				this.pOzQHFNghsxaWYhslJtrJkCHccVH = A_6;
				this.VnmmjYFpKKNjbFQmYemlTCcWNYVg = A_7;
				this.sKhvTTZIufEdoDZboFYwalzeSdncA = -1;
				this.jZYwilpkjmPeixqrDbqOmITkArVs = -1;
				this.jNAYRuYupUWiWFsHhUDrMaLZjnng();
				this.jFLbtXlruTSdjJGSPomDWDfHSBJs();
				this.jhJNxiBmRBJvbXNXBgisvfmMZrBP = this.jFRrwseBEkEHprWciuqausBhNhMQ.hardwareMapIdentifier.guid;
				this.narFYrASpTORiVvAHnQPSmRtmJjYA = this.jFRrwseBEkEHprWciuqausBhNhMQ.controllerName;
				this.dHMTFwIpueAPudQStdmgbEdpOMTuA = new float[this.zZjWwYZInyqUlrargVncKPWdDpefA];
				this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA = new bool[this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb];
				this.Update();
			}

			// Token: 0x06001876 RID: 6262 RVA: 0x0002306C File Offset: 0x0002126C
			public void jNAYRuYupUWiWFsHhUDrMaLZjnng()
			{
				this.XzelDyNwykabQDIwPYkakWHySIJG = this.KiSaRBHKMywUcfzgotveIUBZgool.deviceName;
			}

			// Token: 0x06001877 RID: 6263 RVA: 0x0002307F File Offset: 0x0002127F
			[CustomObfuscation(rename = false)]
			public void Update()
			{
				if (!this.KiSaRBHKMywUcfzgotveIUBZgool.isConnected)
				{
					return;
				}
				this.sfKBwtebnTKqNcSqLPmtrdYBGwkm();
				this.RTcZLuNiNXGOovzixFVWmhqOQbjJ();
			}

			// Token: 0x06001878 RID: 6264 RVA: 0x0007C4A0 File Offset: 0x0007A6A0
			public int kDrsWkMmAXAdaUqGRIoDPUeKTcGO(CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT A_1)
			{
				if (A_1.XzelDyNwykabQDIwPYkakWHySIJG == this.XzelDyNwykabQDIwPYkakWHySIJG)
				{
					long? num = A_1.rGqGtUBhGfYDHpMQSoLSEkEeiHCcc;
					long? num2 = this.rGqGtUBhGfYDHpMQSoLSEkEeiHCcc;
					if ((num.GetValueOrDefault() == num2.GetValueOrDefault()) & (num != null == (num2 != null)))
					{
						return 2;
					}
				}
				if (A_1.XzelDyNwykabQDIwPYkakWHySIJG == this.XzelDyNwykabQDIwPYkakWHySIJG)
				{
					return 1;
				}
				return 0;
			}

			// Token: 0x06001879 RID: 6265 RVA: 0x0007C50C File Offset: 0x0007A70C
			private void KBygSLQpPSoGRcLtXqzDwknEfVyl(BridgedControllerHWInfo A_1)
			{
				A_1.inputManagerSource = this.wlZLrdRieZhXTiSIujorIzkcOGmQ;
				A_1.inputSource = this.wlZLrdRieZhXTiSIujorIzkcOGmQ;
				A_1.hardwareIdentifier = this.xUCYJUUSvSfxyPydZpPbcqesNwIM();
				A_1.hardwareAxisCount = this.zZjWwYZInyqUlrargVncKPWdDpefA;
				A_1.hardwareButtonCount = this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb;
				A_1.hardwareHatCount = 0;
				A_1.hw_productName = this.XzelDyNwykabQDIwPYkakWHySIJG;
				A_1.hw_supportsVibration = this.KiSaRBHKMywUcfzgotveIUBZgool.supportsVibration;
			}

			// Token: 0x0600187A RID: 6266 RVA: 0x0007C57C File Offset: 0x0007A77C
			private void KBygSLQpPSoGRcLtXqzDwknEfVyl(BridgedController A_1)
			{
				this.KBygSLQpPSoGRcLtXqzDwknEfVyl(A_1);
				A_1.sourceJoystick = this;
				A_1.gameHardwareMap = this.jFRrwseBEkEHprWciuqausBhNhMQ.ToGameHardwareControllerMap();
				A_1.instanceName = this.XzelDyNwykabQDIwPYkakWHySIJG;
				A_1.productName = this.XzelDyNwykabQDIwPYkakWHySIJG;
				A_1.isXInputDevice = false;
				A_1.axisCount = this.zZjWwYZInyqUlrargVncKPWdDpefA;
				A_1.buttonCount = this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb;
				A_1.controllerTypeGuid = this.jhJNxiBmRBJvbXNXBgisvfmMZrBP;
				A_1.customInputSource = this.vlEaTwJHipDxiDTFaQYUnwdaaFeAD;
				A_1.controllerExtension = this.pOzQHFNghsxaWYhslJtrJkCHccVH;
			}

			// Token: 0x0600187B RID: 6267 RVA: 0x0007C604 File Offset: 0x0007A804
			[CustomObfuscation(rename = false)]
			public void FillData(ControllerDataUpdater dataUpdater)
			{
				if (this.zZjWwYZInyqUlrargVncKPWdDpefA != dataUpdater.axisCount || this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb != dataUpdater.buttonCount)
				{
					throw new Exception("This controller signature does not match the data object!");
				}
				for (int i = 0; i < this.zZjWwYZInyqUlrargVncKPWdDpefA; i++)
				{
					dataUpdater.axisValues[i] = this.dHMTFwIpueAPudQStdmgbEdpOMTuA[i];
				}
				for (int j = 0; j < this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb; j++)
				{
					dataUpdater.buttonValues[j] = this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA[j];
				}
				if (this.lXFeftKlnwmQRDmrieJBndoYLgDk && !dataUpdater.hasReceivedInput)
				{
					dataUpdater.hasReceivedInput = true;
				}
			}

			// Token: 0x0600187C RID: 6268 RVA: 0x0007C694 File Offset: 0x0007A894
			public BridgedControllerHWInfo rYGrUGWkwnACWXhDrlkpjkLeMNll()
			{
				BridgedControllerHWInfo bridgedControllerHWInfo = new BridgedControllerHWInfo();
				this.KBygSLQpPSoGRcLtXqzDwknEfVyl(bridgedControllerHWInfo);
				return bridgedControllerHWInfo;
			}

			// Token: 0x0600187D RID: 6269 RVA: 0x0007C6B0 File Offset: 0x0007A8B0
			[CustomObfuscation(rename = false)]
			public BridgedController ToBridgedController()
			{
				BridgedController bridgedController = new BridgedController();
				this.KBygSLQpPSoGRcLtXqzDwknEfVyl(bridgedController);
				return bridgedController;
			}

			// Token: 0x0600187E RID: 6270 RVA: 0x0002309B File Offset: 0x0002129B
			[CustomObfuscation(rename = false)]
			public ControllerDisconnectedEventArgs ToControllerDisconnectedEventArgs()
			{
				return new ControllerDisconnectedEventArgs(this.jZYwilpkjmPeixqrDbqOmITkArVs);
			}

			// Token: 0x0600187F RID: 6271 RVA: 0x0007C6CC File Offset: 0x0007A8CC
			private void sfKBwtebnTKqNcSqLPmtrdYBGwkm()
			{
				HardwareJoystickMap.Platform_Custom.Axis[] axes = ((HardwareJoystickMap.Platform_Custom)this.jFRrwseBEkEHprWciuqausBhNhMQ.map).Axes;
				if (axes == null)
				{
					return;
				}
				for (int i = 0; i < axes.Length; i++)
				{
					if (axes[i] != null)
					{
						if (i >= this.zZjWwYZInyqUlrargVncKPWdDpefA)
						{
							throw new Exception("Number of axes in hardware map does not match number of axes found in controller!");
						}
						this.dHMTFwIpueAPudQStdmgbEdpOMTuA[i] = this.cxXCmhMcdojLErRUUhYxgIQZuqfj(axes[i]);
						if (!this.lXFeftKlnwmQRDmrieJBndoYLgDk && this.dHMTFwIpueAPudQStdmgbEdpOMTuA[i] != 0f)
						{
							this.lXFeftKlnwmQRDmrieJBndoYLgDk = true;
						}
					}
				}
			}

			// Token: 0x06001880 RID: 6272 RVA: 0x0007C74C File Offset: 0x0007A94C
			private void RTcZLuNiNXGOovzixFVWmhqOQbjJ()
			{
				HardwareJoystickMap.Platform_Custom.Button[] buttons = ((HardwareJoystickMap.Platform_Custom)this.jFRrwseBEkEHprWciuqausBhNhMQ.map).Buttons;
				if (buttons == null)
				{
					return;
				}
				for (int i = 0; i < buttons.Length; i++)
				{
					if (i >= this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb)
					{
						throw new Exception("Number of buttons in hardware map does not match number of buttons found in controller!");
					}
					this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA[i] = this.WVQtuQyuxFzOOleDuDTkRIEzEuydA(buttons[i]);
					if (!this.lXFeftKlnwmQRDmrieJBndoYLgDk && this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA[i])
					{
						this.lXFeftKlnwmQRDmrieJBndoYLgDk = true;
					}
				}
			}

			// Token: 0x06001881 RID: 6273 RVA: 0x0007C7C0 File Offset: 0x0007A9C0
			private bool WVQtuQyuxFzOOleDuDTkRIEzEuydA(HardwareJoystickMap.Platform_Custom.Button A_1)
			{
				if (A_1.sourceType == 0)
				{
					return this.WVQtuQyuxFzOOleDuDTkRIEzEuydA(A_1.sourceButton);
				}
				if (A_1.sourceType == 1)
				{
					float num = this.cxXCmhMcdojLErRUUhYxgIQZuqfj(A_1.sourceAxis);
					return MathTools.Abs(num) > A_1.axisDeadZone && (A_1.sourceAxisPole != Pole.Positive || num >= 0f) && (A_1.sourceAxisPole != Pole.Negative || num <= 0f);
				}
				return false;
			}

			// Token: 0x06001882 RID: 6274 RVA: 0x00018704 File Offset: 0x00016904
			private bool rJIGtsipFwlNiTlFzUKAYyMGJzZi(float A_1, float A_2)
			{
				return MathTools.IsNear(A_2, A_1, 0.1f);
			}

			// Token: 0x06001883 RID: 6275 RVA: 0x0007C830 File Offset: 0x0007AA30
			private float cxXCmhMcdojLErRUUhYxgIQZuqfj(HardwareJoystickMap.Platform_Custom.Axis A_1)
			{
				if (A_1.sourceType == 1)
				{
					return this.cxXCmhMcdojLErRUUhYxgIQZuqfj(A_1.sourceAxis);
				}
				if (A_1.sourceType != 0)
				{
					throw new NotImplementedException();
				}
				if (!this.WVQtuQyuxFzOOleDuDTkRIEzEuydA(A_1.sourceButton))
				{
					return 0f;
				}
				float num;
				if (A_1.buttonAxisContribution == Pole.Positive)
				{
					num = 1f;
				}
				else
				{
					num = -1f;
				}
				return num;
			}

			// Token: 0x06001884 RID: 6276 RVA: 0x000230A8 File Offset: 0x000212A8
			private float cxXCmhMcdojLErRUUhYxgIQZuqfj(int A_1)
			{
				return this.KiSaRBHKMywUcfzgotveIUBZgool.GetAxisValue(A_1);
			}

			// Token: 0x06001885 RID: 6277 RVA: 0x000230B6 File Offset: 0x000212B6
			private bool WVQtuQyuxFzOOleDuDTkRIEzEuydA(int A_1)
			{
				return this.KiSaRBHKMywUcfzgotveIUBZgool.GetButtonValue(A_1);
			}

			// Token: 0x06001886 RID: 6278 RVA: 0x0007C88C File Offset: 0x0007AA8C
			private void jFLbtXlruTSdjJGSPomDWDfHSBJs()
			{
				this.jFRrwseBEkEHprWciuqausBhNhMQ = this.VnmmjYFpKKNjbFQmYemlTCcWNYVg.Invoke(this.rYGrUGWkwnACWXhDrlkpjkLeMNll());
				if (this.jFRrwseBEkEHprWciuqausBhNhMQ == null)
				{
					Logger.LogError("Default hardware map not found!");
					return;
				}
				this.zZjWwYZInyqUlrargVncKPWdDpefA = this.jFRrwseBEkEHprWciuqausBhNhMQ.axisCount;
				this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb = this.jFRrwseBEkEHprWciuqausBhNhMQ.buttonCount;
			}

			// Token: 0x06001887 RID: 6279 RVA: 0x000230C4 File Offset: 0x000212C4
			private void ZTWiBzcCEkIzMSuBbhWrvmIpBkuAA()
			{
				Array.Clear(this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA, 0, this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA.Length);
				Array.Clear(this.dHMTFwIpueAPudQStdmgbEdpOMTuA, 0, this.dHMTFwIpueAPudQStdmgbEdpOMTuA.Length);
			}

			// Token: 0x06001888 RID: 6280 RVA: 0x0007C8E8 File Offset: 0x0007AAE8
			private string xUCYJUUSvSfxyPydZpPbcqesNwIM()
			{
				if (ReInput.currentPlatform == Platform.Webplayer)
				{
					return InputTools.FormatHardwareIdentifierString(string.Format("{0}{1}{2}{3}", new object[]
					{
						ReInput.currentPlatform.ToString(),
						ReInput.webplayerPlatform.ToString(),
						this.wlZLrdRieZhXTiSIujorIzkcOGmQ.ToString(),
						this.XzelDyNwykabQDIwPYkakWHySIJG
					}));
				}
				return InputTools.FormatHardwareIdentifierString(string.Format("{0}{1}{2}", ReInput.currentPlatform.ToString(), this.wlZLrdRieZhXTiSIujorIzkcOGmQ.ToString(), this.XzelDyNwykabQDIwPYkakWHySIJG));
			}

			// Token: 0x06001889 RID: 6281 RVA: 0x000230EE File Offset: 0x000212EE
			public static int SAhwPrHbaVdrdadYHZINsBelzcxx(CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT A_0, CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT A_1)
			{
				if (A_0.sKhvTTZIufEdoDZboFYwalzeSdncA < A_1.sKhvTTZIufEdoDZboFYwalzeSdncA)
				{
					return -1;
				}
				if (A_0.sKhvTTZIufEdoDZboFYwalzeSdncA > A_1.sKhvTTZIufEdoDZboFYwalzeSdncA)
				{
					return 1;
				}
				return 0;
			}

			// Token: 0x0600188A RID: 6282 RVA: 0x0007C998 File Offset: 0x0007AB98
			public static int zHnHjlFDRrEAuLYTZNAAOqrLqUZO(CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT A_0, CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT A_1)
			{
				long? num = A_0.rGqGtUBhGfYDHpMQSoLSEkEeiHCcc;
				long? num2 = A_1.rGqGtUBhGfYDHpMQSoLSEkEeiHCcc;
				if ((num.GetValueOrDefault() < num2.GetValueOrDefault()) & ((num != null) & (num2 != null)))
				{
					return -1;
				}
				num2 = A_0.rGqGtUBhGfYDHpMQSoLSEkEeiHCcc;
				num = A_1.rGqGtUBhGfYDHpMQSoLSEkEeiHCcc;
				if ((num2.GetValueOrDefault() > num.GetValueOrDefault()) & ((num2 != null) & (num != null)))
				{
					return 1;
				}
				return 0;
			}

			// Token: 0x04000F21 RID: 3873
			private readonly InputSource wlZLrdRieZhXTiSIujorIzkcOGmQ;

			// Token: 0x04000F22 RID: 3874
			private readonly CustomInputSource vlEaTwJHipDxiDTFaQYUnwdaaFeAD;

			// Token: 0x04000F23 RID: 3875
			private readonly Controller.Extension pOzQHFNghsxaWYhslJtrJkCHccVH;

			// Token: 0x04000F24 RID: 3876
			private int jZYwilpkjmPeixqrDbqOmITkArVs;

			// Token: 0x04000F25 RID: 3877
			private int sKhvTTZIufEdoDZboFYwalzeSdncA;

			// Token: 0x04000F26 RID: 3878
			private long? rGqGtUBhGfYDHpMQSoLSEkEeiHCcc;

			// Token: 0x04000F27 RID: 3879
			private int oymfhKIAXGXvWtCjgDEBTdNTyWbH;

			// Token: 0x04000F28 RID: 3880
			public Guid jhJNxiBmRBJvbXNXBgisvfmMZrBP;

			// Token: 0x04000F29 RID: 3881
			public string narFYrASpTORiVvAHnQPSmRtmJjYA;

			// Token: 0x04000F2A RID: 3882
			public string XzelDyNwykabQDIwPYkakWHySIJG;

			// Token: 0x04000F2B RID: 3883
			private int zZjWwYZInyqUlrargVncKPWdDpefA;

			// Token: 0x04000F2C RID: 3884
			private int iDYAHgITsXYbPFbMGjEmOEpRCJqCb;

			// Token: 0x04000F2D RID: 3885
			private float[] dHMTFwIpueAPudQStdmgbEdpOMTuA;

			// Token: 0x04000F2E RID: 3886
			private bool[] XzeBQDpDOtEQzGBDRxriHJPDpBDYA;

			// Token: 0x04000F2F RID: 3887
			private HardwareJoystickMap_InputManager jFRrwseBEkEHprWciuqausBhNhMQ;

			// Token: 0x04000F30 RID: 3888
			public CustomInputSource.Joystick KiSaRBHKMywUcfzgotveIUBZgool;

			// Token: 0x04000F31 RID: 3889
			private bool lXFeftKlnwmQRDmrieJBndoYLgDk;

			// Token: 0x04000F32 RID: 3890
			private Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> VnmmjYFpKKNjbFQmYemlTCcWNYVg;
		}

		// Token: 0x020001FD RID: 509
		private class xlWsdoKlsgJqLPqWCUoMmTfkamRT
		{
			// Token: 0x0600188B RID: 6283 RVA: 0x00023111 File Offset: 0x00021311
			public xlWsdoKlsgJqLPqWCUoMmTfkamRT()
			{
				this.HLqYFnrOrcGyIqtNUbujVtjuCbbY = new List<CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.vHEnGjvEjIQUCTdsAfZTcVFhOffC>();
			}

			// Token: 0x1700054F RID: 1359
			// (get) Token: 0x0600188C RID: 6284 RVA: 0x00023124 File Offset: 0x00021324
			public int wgnAONpkIEXkoTKPvuHuqNIPoOEL
			{
				get
				{
					return this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count;
				}
			}

			// Token: 0x0600188D RID: 6285 RVA: 0x0007CA0C File Offset: 0x0007AC0C
			public void XDkWtdIRpYmqsRLMnYYZFeZOYzGh(CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT A_1)
			{
				if (A_1 == null)
				{
					return;
				}
				int count = this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count;
				for (int i = 0; i < count; i++)
				{
					if (this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].kDrsWkMmAXAdaUqGRIoDPUeKTcGO(A_1, CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.QOveFauDBedbPiLPYuxWuIwcGWxGb.Exact))
					{
						this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].gxOjfQMnwQucXEtioEavKZpGQMfv = A_1.rewiredId;
						this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].KSSOgsJmflaNLtDLhjxPEzWFXZqOA = A_1.systemId;
						this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].iUUIJuQriZlcfaqsuHUjuDtbEqjJ = A_1.XzelDyNwykabQDIwPYkakWHySIJG;
						this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].imPLhtjrmTZjBwVizOAOtvxnHHyA = A_1.inputManagerId;
						this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].iDYAHgITsXYbPFbMGjEmOEpRCJqCb = A_1.AvoSnKXNIKIhHipZNqbPoBVMMcse;
						this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].zZjWwYZInyqUlrargVncKPWdDpefA = A_1.LHBxYsXBLidFtkItFCQHFIRiEKohB;
						this.jceCPGakghWzhNGryBCwgNPcNqsTA(A_1.rewiredId, i);
						return;
					}
				}
				this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Add(new CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.vHEnGjvEjIQUCTdsAfZTcVFhOffC(A_1.rewiredId, A_1.systemId, A_1.XzelDyNwykabQDIwPYkakWHySIJG, A_1.inputManagerId, A_1.AvoSnKXNIKIhHipZNqbPoBVMMcse, A_1.LHBxYsXBLidFtkItFCQHFIRiEKohB));
				this.jceCPGakghWzhNGryBCwgNPcNqsTA(A_1.rewiredId, this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count - 1);
			}

			// Token: 0x0600188E RID: 6286 RVA: 0x0007CB38 File Offset: 0x0007AD38
			public bool oirkpidGrGGBVBwILhlOiBoRmAJx(CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT A_1, CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.QOveFauDBedbPiLPYuxWuIwcGWxGb A_2)
			{
				int count = this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count;
				for (int i = 0; i < count; i++)
				{
					if (this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].kDrsWkMmAXAdaUqGRIoDPUeKTcGO(A_1, A_2))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x0600188F RID: 6287 RVA: 0x00023131 File Offset: 0x00021331
			public IEnumerable<CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.vHEnGjvEjIQUCTdsAfZTcVFhOffC> EwuVocvtFhGmFmtGkdWPubhJEtWi(CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT A_1, CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.QOveFauDBedbPiLPYuxWuIwcGWxGb A_2)
			{
				int count = this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count;
				int num;
				for (int i = 0; i < count; i = num + 1)
				{
					if (this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].kDrsWkMmAXAdaUqGRIoDPUeKTcGO(A_1, A_2))
					{
						yield return this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i];
					}
					num = i;
				}
				yield break;
			}

			// Token: 0x06001890 RID: 6288 RVA: 0x0007CB78 File Offset: 0x0007AD78
			public int oduEuuzBeozCZJTpbQBXwPaWLmhB(CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.vHEnGjvEjIQUCTdsAfZTcVFhOffC A_1)
			{
				int count = this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count;
				for (int i = 0; i < count; i++)
				{
					if (this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i] == A_1)
					{
						return i;
					}
				}
				return -1;
			}

			// Token: 0x06001891 RID: 6289 RVA: 0x0007CBB0 File Offset: 0x0007ADB0
			private void jceCPGakghWzhNGryBCwgNPcNqsTA(int A_1, int A_2)
			{
				for (int i = this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count - 1; i >= 0; i--)
				{
					if (i != A_2 && this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].gxOjfQMnwQucXEtioEavKZpGQMfv == A_1)
					{
						this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.RemoveAt(i);
					}
				}
			}

			// Token: 0x04000F33 RID: 3891
			private List<CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.vHEnGjvEjIQUCTdsAfZTcVFhOffC> HLqYFnrOrcGyIqtNUbujVtjuCbbY;

			// Token: 0x020001FE RID: 510
			public enum QOveFauDBedbPiLPYuxWuIwcGWxGb
			{
				// Token: 0x04000F35 RID: 3893
				Exact,
				// Token: 0x04000F36 RID: 3894
				Approximate
			}

			// Token: 0x020001FF RID: 511
			public class vHEnGjvEjIQUCTdsAfZTcVFhOffC
			{
				// Token: 0x06001892 RID: 6290 RVA: 0x0002314F File Offset: 0x0002134F
				public vHEnGjvEjIQUCTdsAfZTcVFhOffC(int A_1, long? A_2, string A_3, int A_4, int A_5, int A_6)
				{
					this.gxOjfQMnwQucXEtioEavKZpGQMfv = A_1;
					this.KSSOgsJmflaNLtDLhjxPEzWFXZqOA = A_2;
					this.iUUIJuQriZlcfaqsuHUjuDtbEqjJ = A_3;
					this.imPLhtjrmTZjBwVizOAOtvxnHHyA = A_4;
					this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb = A_5;
					this.zZjWwYZInyqUlrargVncKPWdDpefA = A_6;
				}

				// Token: 0x06001893 RID: 6291 RVA: 0x0007CBFC File Offset: 0x0007ADFC
				public bool kDrsWkMmAXAdaUqGRIoDPUeKTcGO(CustomInputManager.FZRVIKWzDstPcmWllBAEkfyTTaPT A_1, CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.QOveFauDBedbPiLPYuxWuIwcGWxGb A_2)
				{
					if (A_1.rewiredId == this.gxOjfQMnwQucXEtioEavKZpGQMfv)
					{
						return true;
					}
					if (A_1.AvoSnKXNIKIhHipZNqbPoBVMMcse != this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb)
					{
						return false;
					}
					if (A_1.LHBxYsXBLidFtkItFCQHFIRiEKohB != this.zZjWwYZInyqUlrargVncKPWdDpefA)
					{
						return false;
					}
					if (A_2 == CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.QOveFauDBedbPiLPYuxWuIwcGWxGb.Exact)
					{
						long? kssogsJmflaNLtDLhjxPEzWFXZqOA = this.KSSOgsJmflaNLtDLhjxPEzWFXZqOA;
						long? systemId = A_1.systemId;
						return ((kssogsJmflaNLtDLhjxPEzWFXZqOA.GetValueOrDefault() == systemId.GetValueOrDefault()) & (kssogsJmflaNLtDLhjxPEzWFXZqOA != null == (systemId != null))) && this.iUUIJuQriZlcfaqsuHUjuDtbEqjJ == A_1.XzelDyNwykabQDIwPYkakWHySIJG;
					}
					if (A_2 == CustomInputManager.xlWsdoKlsgJqLPqWCUoMmTfkamRT.QOveFauDBedbPiLPYuxWuIwcGWxGb.Approximate)
					{
						return this.iUUIJuQriZlcfaqsuHUjuDtbEqjJ == A_1.XzelDyNwykabQDIwPYkakWHySIJG;
					}
					throw new NotImplementedException();
				}

				// Token: 0x04000F37 RID: 3895
				public int gxOjfQMnwQucXEtioEavKZpGQMfv;

				// Token: 0x04000F38 RID: 3896
				public long? KSSOgsJmflaNLtDLhjxPEzWFXZqOA;

				// Token: 0x04000F39 RID: 3897
				public string iUUIJuQriZlcfaqsuHUjuDtbEqjJ;

				// Token: 0x04000F3A RID: 3898
				public int imPLhtjrmTZjBwVizOAOtvxnHHyA;

				// Token: 0x04000F3B RID: 3899
				public int iDYAHgITsXYbPFbMGjEmOEpRCJqCb;

				// Token: 0x04000F3C RID: 3900
				public int zZjWwYZInyqUlrargVncKPWdDpefA;
			}
		}
	}
}
