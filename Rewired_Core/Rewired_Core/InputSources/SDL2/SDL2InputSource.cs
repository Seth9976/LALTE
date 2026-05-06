using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Rewired.Config;
using Rewired.Interfaces;
using Rewired.Platforms;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;

namespace Rewired.InputSources.SDL2
{
	// Token: 0x020001F1 RID: 497
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class SDL2InputSource : IDisposable, IInputSource
	{
		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x060017CB RID: 6091 RVA: 0x00022A6A File Offset: 0x00020C6A
		public bool initialized
		{
			get
			{
				return this.zMDlmoGYFknBVRzXOncrlyHKBXzV;
			}
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x0007ACE4 File Offset: 0x00078EE4
		public SDL2InputSource(UpdateLoopSetting A_1, bool A_2, bool A_3, bool A_4, bool A_5)
		{
			this.BDAcyKxskvXXMYQVCgFDISVQMfEN = A_2;
			this.QEWnHCfXKbWCeTnFnouFzkvnlpDD = A_3;
			this.lrItnqRouibOxdvhipkvMioKfiBCA = A_4;
			this.APfgLufUXZxhyvcFDpXTaQTccxmEb = A_5;
			this.iSTjeGCfVygFUgOZOXyTsxQPTSiV = new ADictionary<int, AlDcCOuAMVXjUVAxzcbHrHEdIkugA>();
			this.MGhdBWQJpBHZBsIiAgfsgJCRMYnuA = new ADictionary<int, qCHeZwIlfiljAdegSECbNlubtEUO>();
			int num;
			if (UnityTools.isEditor && UnityTools.editorPlatform == EditorPlatform.OSX)
			{
				num = 25088;
			}
			else
			{
				num = 29184;
			}
			try
			{
				tXHSpTcMVHYVJDgJloKKnJSPZWvi.KWPgQmALGXFLzHuQNRIdMULwuZVFA(UnityTools.effectivePlatform);
				if (tXHSpTcMVHYVJDgJloKKnJSPZWvi.MBHBjJCFOzXdTKmavuhiNCHTlCSfA((uint)num) < 0)
				{
					throw new Exception("Failed initialize SDL2!");
				}
				this.zMDlmoGYFknBVRzXOncrlyHKBXzV = true;
				if (A_3)
				{
					this.sMJzafOvcIXJaWpkrSOOLqOioiiJ();
				}
				this.sjqDftoTHmMTMUkSgsVahwGbqALf();
				this.IacZKULjRqUIuMGYnYHGefMnkjWL = new NativeBuffer(56);
			}
			catch
			{
				this.zMDlmoGYFknBVRzXOncrlyHKBXzV = false;
				this.Dispose();
				throw;
			}
		}

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x060017CD RID: 6093 RVA: 0x0007ADAC File Offset: 0x00078FAC
		// (remove) Token: 0x060017CE RID: 6094 RVA: 0x0007ADE4 File Offset: 0x00078FE4
		private event Action _DeviceChangedEvent
		{
			[CompilerGenerated]
			add
			{
				Action action = this.QrPQdKCjZWBTOjQpKWWYMeZBbPgG;
				Action action2;
				do
				{
					action2 = action;
					Action action3 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.QrPQdKCjZWBTOjQpKWWYMeZBbPgG, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.QrPQdKCjZWBTOjQpKWWYMeZBbPgG;
				Action action2;
				do
				{
					action2 = action;
					Action action3 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.QrPQdKCjZWBTOjQpKWWYMeZBbPgG, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x060017CF RID: 6095 RVA: 0x00022A72 File Offset: 0x00020C72
		// (remove) Token: 0x060017D0 RID: 6096 RVA: 0x00022A7B File Offset: 0x00020C7B
		public event Action DeviceChangedEvent
		{
			add
			{
				this._DeviceChangedEvent += value;
			}
			remove
			{
				this._DeviceChangedEvent -= value;
			}
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x0001272D File Offset: 0x0001092D
		public void SystemDeviceConnected()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x0001272D File Offset: 0x0001092D
		public void SystemDeviceDisconnected()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x00022A84 File Offset: 0x00020C84
		public void Update()
		{
			bool flag = this.zMDlmoGYFknBVRzXOncrlyHKBXzV;
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x00022A8D File Offset: 0x00020C8D
		public void UpdateDevices(UpdateLoopType updateLoop)
		{
			if (!this.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			this.xVXJuXTjmvfpIPiccydKtVhYwRDd();
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x00022A84 File Offset: 0x00020C84
		public void UpdateFinished()
		{
			bool flag = this.zMDlmoGYFknBVRzXOncrlyHKBXzV;
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x0007AE1C File Offset: 0x0007901C
		public IList<T> GetJoysticks<T>() where T : class
		{
			if (!this.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return null;
			}
			List<BxzEMjMPxoNSUJBHkRKZnLtSFddQ> list = new List<BxzEMjMPxoNSUJBHkRKZnLtSFddQ>();
			if (this.BDAcyKxskvXXMYQVCgFDISVQMfEN)
			{
				foreach (KeyValuePair<int, AlDcCOuAMVXjUVAxzcbHrHEdIkugA> keyValuePair in this.iSTjeGCfVygFUgOZOXyTsxQPTSiV)
				{
					if (keyValuePair.Value.ZRnDkninlwCFrGuoXTDNidowPhxLA)
					{
						list.Add(keyValuePair.Value);
					}
				}
			}
			if (this.QEWnHCfXKbWCeTnFnouFzkvnlpDD)
			{
				foreach (KeyValuePair<int, qCHeZwIlfiljAdegSECbNlubtEUO> keyValuePair2 in this.MGhdBWQJpBHZBsIiAgfsgJCRMYnuA)
				{
					qCHeZwIlfiljAdegSECbNlubtEUO value = keyValuePair2.Value;
					if (value.ZRnDkninlwCFrGuoXTDNidowPhxLA)
					{
						list.Add(value);
					}
				}
			}
			return list as IList<T>;
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x00022A9E File Offset: 0x00020C9E
		private int MURxxRonBttdYNEuXVZAvmsofCD()
		{
			if (!this.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return 0;
			}
			return Math.Min(tXHSpTcMVHYVJDgJloKKnJSPZWvi.opxgawDIoqOrneoWSubiFBsHJtRcA(), 32);
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x0007AF00 File Offset: 0x00079100
		private int MFpESLayFNXLMJzHtdaaOtFCWEBo()
		{
			if (!this.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return 0;
			}
			int num = this.MURxxRonBttdYNEuXVZAvmsofCD();
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				if (!tXHSpTcMVHYVJDgJloKKnJSPZWvi.TZtlogiBAPIPRPkwJBtKfehAyuHV(i))
				{
					num2++;
				}
			}
			return num2;
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x0007AF3C File Offset: 0x0007913C
		private AlDcCOuAMVXjUVAxzcbHrHEdIkugA ndIqgirouUzueIsHJRUAjNwHerQx(int A_1)
		{
			IntPtr intPtr = tXHSpTcMVHYVJDgJloKKnJSPZWvi.agLiRFBpIisaZwmxnRPrpxZDfmAOA(A_1);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			JPSWDWWOyccZXQZmZhvVdInnbBCB jpswdwwoyccZXQZmZhvVdInnbBCB = new JPSWDWWOyccZXQZmZhvVdInnbBCB(intPtr);
			nwoycjZxFvlmJHOCdBDcaJSmvusR nwoycjZxFvlmJHOCdBDcaJSmvusR = this.qlUBvBjtzUWUUoktdMSTpBjVoqjX(A_1, jpswdwwoyccZXQZmZhvVdInnbBCB);
			if (nwoycjZxFvlmJHOCdBDcaJSmvusR == null)
			{
				tXHSpTcMVHYVJDgJloKKnJSPZWvi.jZxBMlobzrSAxKHBDchOtfmLSqJG(intPtr);
				return null;
			}
			return new AlDcCOuAMVXjUVAxzcbHrHEdIkugA(jpswdwwoyccZXQZmZhvVdInnbBCB, nwoycjZxFvlmJHOCdBDcaJSmvusR);
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x0007AF84 File Offset: 0x00079184
		private qCHeZwIlfiljAdegSECbNlubtEUO JXhXeSdkuVTHdUELKoJyRjbRzMTT(int A_1)
		{
			IntPtr intPtr = tXHSpTcMVHYVJDgJloKKnJSPZWvi.lEvhdhqzcNOtevuNemOskhKFTpsk(A_1);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			OCrnokGFqgOTthGHkQHNeDIPgyYM ocrnokGFqgOTthGHkQHNeDIPgyYM = new OCrnokGFqgOTthGHkQHNeDIPgyYM(intPtr);
			nwoycjZxFvlmJHOCdBDcaJSmvusR nwoycjZxFvlmJHOCdBDcaJSmvusR = this.mErYCtngWastxJRrArrIgSGdGKJv(A_1, ocrnokGFqgOTthGHkQHNeDIPgyYM);
			if (nwoycjZxFvlmJHOCdBDcaJSmvusR == null)
			{
				return null;
			}
			if (!nwoycjZxFvlmJHOCdBDcaJSmvusR.PZlXeZvYmaTPviSkMAKgzSucLcuc)
			{
				tXHSpTcMVHYVJDgJloKKnJSPZWvi.pxLovnRpfQcBaQcLFnIYqdewzXsB(intPtr);
				return null;
			}
			nwoycjZxFvlmJHOCdBDcaJSmvusR.cYlSikivReuEbpwKiXNaSazvYBVe = tXHSpTcMVHYVJDgJloKKnJSPZWvi.ZUkaWIdAwNHMbogQfsosNNHnOmtJ(ocrnokGFqgOTthGHkQHNeDIPgyYM);
			return new qCHeZwIlfiljAdegSECbNlubtEUO(ocrnokGFqgOTthGHkQHNeDIPgyYM, nwoycjZxFvlmJHOCdBDcaJSmvusR);
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x0007AFE4 File Offset: 0x000791E4
		private nwoycjZxFvlmJHOCdBDcaJSmvusR qlUBvBjtzUWUUoktdMSTpBjVoqjX(int A_1, JPSWDWWOyccZXQZmZhvVdInnbBCB A_2)
		{
			if (!this.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return null;
			}
			if (A_1 < 0 || A_1 >= 32)
			{
				return null;
			}
			if (A_2 == null || !A_2.IsValid)
			{
				return null;
			}
			return new nwoycjZxFvlmJHOCdBDcaJSmvusR
			{
				YzVTmTwOrxQxLqzdgInNRXYTGcZB = A_1,
				ghpOrUdHulVFvxJzRJbtvBjJgwGHA = tXHSpTcMVHYVJDgJloKKnJSPZWvi.OqyAAzJeCBHCvxuzEBbBzGdpPzteb(A_2),
				PZlXeZvYmaTPviSkMAKgzSucLcuc = tXHSpTcMVHYVJDgJloKKnJSPZWvi.TZtlogiBAPIPRPkwJBtKfehAyuHV(A_1),
				EJnjLfCGtslkjbotBInCviqMVcNV = tXHSpTcMVHYVJDgJloKKnJSPZWvi.YyJroApNwEbJbAsTwIStgZAYmDVhA(A_2),
				KSpyjgkTMBlubbHYnqiKklQABlrJA = tXHSpTcMVHYVJDgJloKKnJSPZWvi.ycmiUjznQtiHxsIpwcBdlRyltjZP(A_2),
				YwpRiXiXELrhwAtuNpaPGoomZwBu = tXHSpTcMVHYVJDgJloKKnJSPZWvi.evjzXaPOluKQteLcNbfsaHEGbeSU(A_1),
				iDYAHgITsXYbPFbMGjEmOEpRCJqCb = tXHSpTcMVHYVJDgJloKKnJSPZWvi.CEfvYIiNzfIgNlgLReeQbgtJXrHK(A_2),
				zZjWwYZInyqUlrargVncKPWdDpefA = tXHSpTcMVHYVJDgJloKKnJSPZWvi.iYttaIsPWMuBvHTrpfjLYdNCqQMV(A_2),
				UvagAbLZugugcxuTRTWBBVyzPWOu = tXHSpTcMVHYVJDgJloKKnJSPZWvi.ayhOtECnIzGEGCGUOBMgDhyMOCZQA(A_2),
				MdTCIfhXwmBGVDnWXlGLNjESXtihA = tXHSpTcMVHYVJDgJloKKnJSPZWvi.KTCbmKOMmtgwTzHtilrIiSvqCPGV(A_2)
			};
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x0007B0B0 File Offset: 0x000792B0
		private nwoycjZxFvlmJHOCdBDcaJSmvusR mErYCtngWastxJRrArrIgSGdGKJv(int A_1, OCrnokGFqgOTthGHkQHNeDIPgyYM A_2)
		{
			if (A_2 == null || !A_2.IsValid)
			{
				return null;
			}
			JPSWDWWOyccZXQZmZhvVdInnbBCB jpswdwwoyccZXQZmZhvVdInnbBCB = new JPSWDWWOyccZXQZmZhvVdInnbBCB(tXHSpTcMVHYVJDgJloKKnJSPZWvi.tQYIJqENOMlbDDAgTSFQakDNytFB(A_2));
			if (!jpswdwwoyccZXQZmZhvVdInnbBCB.IsValid)
			{
				return null;
			}
			return this.qlUBvBjtzUWUUoktdMSTpBjVoqjX(A_1, jpswdwwoyccZXQZmZhvVdInnbBCB);
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x0007B0F0 File Offset: 0x000792F0
		private void sjqDftoTHmMTMUkSgsVahwGbqALf()
		{
			for (int i = 0; i < this.MURxxRonBttdYNEuXVZAvmsofCD(); i++)
			{
				if (this.BDAcyKxskvXXMYQVCgFDISVQMfEN)
				{
					this.fnEpSvDpKrBfshGjfmavVeTzJKAt(i);
				}
				if (this.QEWnHCfXKbWCeTnFnouFzkvnlpDD)
				{
					this.lEYulELDHxQuRGyPRXwIhjTgtBO(i);
				}
			}
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x0007B130 File Offset: 0x00079330
		private void OufQpAkFvWAyoWkASakrSMAuxPcf()
		{
			if (this.QEWnHCfXKbWCeTnFnouFzkvnlpDD)
			{
				foreach (KeyValuePair<int, qCHeZwIlfiljAdegSECbNlubtEUO> keyValuePair in this.MGhdBWQJpBHZBsIiAgfsgJCRMYnuA)
				{
					qCHeZwIlfiljAdegSECbNlubtEUO value = keyValuePair.Value;
					value.HfeelFcsslKpqBVPHqxBHdEaZEWCB();
					value.Dispose();
				}
				this.MGhdBWQJpBHZBsIiAgfsgJCRMYnuA.Clear();
			}
			if (this.BDAcyKxskvXXMYQVCgFDISVQMfEN)
			{
				foreach (KeyValuePair<int, AlDcCOuAMVXjUVAxzcbHrHEdIkugA> keyValuePair2 in this.iSTjeGCfVygFUgOZOXyTsxQPTSiV)
				{
					AlDcCOuAMVXjUVAxzcbHrHEdIkugA value2 = keyValuePair2.Value;
					value2.HfeelFcsslKpqBVPHqxBHdEaZEWCB();
					value2.Dispose();
				}
				this.iSTjeGCfVygFUgOZOXyTsxQPTSiV.Clear();
			}
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x0007B204 File Offset: 0x00079404
		private bool fnEpSvDpKrBfshGjfmavVeTzJKAt(int A_1)
		{
			if (A_1 < 0 || A_1 >= 32)
			{
				return false;
			}
			if (this.QEWnHCfXKbWCeTnFnouFzkvnlpDD && tXHSpTcMVHYVJDgJloKKnJSPZWvi.TZtlogiBAPIPRPkwJBtKfehAyuHV(A_1))
			{
				return false;
			}
			AlDcCOuAMVXjUVAxzcbHrHEdIkugA alDcCOuAMVXjUVAxzcbHrHEdIkugA = this.ndIqgirouUzueIsHJRUAjNwHerQx(A_1);
			if (alDcCOuAMVXjUVAxzcbHrHEdIkugA == null)
			{
				return false;
			}
			int zmUgThtjQBjKuexIKUhtWcZyDPqiA = alDcCOuAMVXjUVAxzcbHrHEdIkugA.zmUgThtjQBjKuexIKUhtWcZyDPqiA;
			if (this.iSTjeGCfVygFUgOZOXyTsxQPTSiV.ContainsKey(zmUgThtjQBjKuexIKUhtWcZyDPqiA))
			{
				this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[zmUgThtjQBjKuexIKUhtWcZyDPqiA].HfeelFcsslKpqBVPHqxBHdEaZEWCB();
				this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[zmUgThtjQBjKuexIKUhtWcZyDPqiA] = alDcCOuAMVXjUVAxzcbHrHEdIkugA;
			}
			else
			{
				this.iSTjeGCfVygFUgOZOXyTsxQPTSiV.Add(zmUgThtjQBjKuexIKUhtWcZyDPqiA, alDcCOuAMVXjUVAxzcbHrHEdIkugA);
			}
			alDcCOuAMVXjUVAxzcbHrHEdIkugA.ghcFXaeluEzFoqotslqiBdlfTausB();
			return true;
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x00022AB6 File Offset: 0x00020CB6
		private void BtjfavjwnYkWdEtcQwJmQcxaozGN(int A_1)
		{
			if (!this.iSTjeGCfVygFUgOZOXyTsxQPTSiV.ContainsKey(A_1))
			{
				return;
			}
			this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[A_1].HfeelFcsslKpqBVPHqxBHdEaZEWCB();
			this.iSTjeGCfVygFUgOZOXyTsxQPTSiV.Remove(A_1);
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x0007B284 File Offset: 0x00079484
		private bool lEYulELDHxQuRGyPRXwIhjTgtBO(int A_1)
		{
			if (A_1 < 0 || A_1 >= 32)
			{
				return false;
			}
			if (!tXHSpTcMVHYVJDgJloKKnJSPZWvi.TZtlogiBAPIPRPkwJBtKfehAyuHV(A_1))
			{
				return false;
			}
			qCHeZwIlfiljAdegSECbNlubtEUO qCHeZwIlfiljAdegSECbNlubtEUO = this.JXhXeSdkuVTHdUELKoJyRjbRzMTT(A_1);
			if (qCHeZwIlfiljAdegSECbNlubtEUO == null)
			{
				return false;
			}
			int zmUgThtjQBjKuexIKUhtWcZyDPqiA = qCHeZwIlfiljAdegSECbNlubtEUO.zmUgThtjQBjKuexIKUhtWcZyDPqiA;
			if (this.MGhdBWQJpBHZBsIiAgfsgJCRMYnuA.ContainsKey(zmUgThtjQBjKuexIKUhtWcZyDPqiA))
			{
				this.MGhdBWQJpBHZBsIiAgfsgJCRMYnuA[zmUgThtjQBjKuexIKUhtWcZyDPqiA].HfeelFcsslKpqBVPHqxBHdEaZEWCB();
				this.MGhdBWQJpBHZBsIiAgfsgJCRMYnuA[zmUgThtjQBjKuexIKUhtWcZyDPqiA] = qCHeZwIlfiljAdegSECbNlubtEUO;
			}
			else
			{
				this.MGhdBWQJpBHZBsIiAgfsgJCRMYnuA.Add(zmUgThtjQBjKuexIKUhtWcZyDPqiA, qCHeZwIlfiljAdegSECbNlubtEUO);
			}
			qCHeZwIlfiljAdegSECbNlubtEUO.ghcFXaeluEzFoqotslqiBdlfTausB();
			return true;
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x00022AE5 File Offset: 0x00020CE5
		private void NRiUXTJZmqiJgnikwXnKugWEWwSm(int A_1)
		{
			if (!this.MGhdBWQJpBHZBsIiAgfsgJCRMYnuA.ContainsKey(A_1))
			{
				return;
			}
			this.MGhdBWQJpBHZBsIiAgfsgJCRMYnuA[A_1].HfeelFcsslKpqBVPHqxBHdEaZEWCB();
			this.MGhdBWQJpBHZBsIiAgfsgJCRMYnuA.Remove(A_1);
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x0007B2FC File Offset: 0x000794FC
		private AlDcCOuAMVXjUVAxzcbHrHEdIkugA qvSIrDVxEXICcIavfFuOZmBzbFsE(int A_1)
		{
			AlDcCOuAMVXjUVAxzcbHrHEdIkugA alDcCOuAMVXjUVAxzcbHrHEdIkugA;
			if (!this.iSTjeGCfVygFUgOZOXyTsxQPTSiV.TryGetValue(A_1, out alDcCOuAMVXjUVAxzcbHrHEdIkugA))
			{
				return null;
			}
			return alDcCOuAMVXjUVAxzcbHrHEdIkugA;
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x0007B31C File Offset: 0x0007951C
		private qCHeZwIlfiljAdegSECbNlubtEUO izStdWAvJleqxeyKuFxpyGuEGKkF(int A_1)
		{
			qCHeZwIlfiljAdegSECbNlubtEUO qCHeZwIlfiljAdegSECbNlubtEUO;
			if (!this.MGhdBWQJpBHZBsIiAgfsgJCRMYnuA.TryGetValue(A_1, out qCHeZwIlfiljAdegSECbNlubtEUO))
			{
				return null;
			}
			return qCHeZwIlfiljAdegSECbNlubtEUO;
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x0007B33C File Offset: 0x0007953C
		private void xVXJuXTjmvfpIPiccydKtVhYwRDd()
		{
			while (tXHSpTcMVHYVJDgJloKKnJSPZWvi.kmFCLpSJQMNNOnjRPqUDjjFXSDwG(this.IacZKULjRqUIuMGYnYHGefMnkjWL) != 0)
			{
				this.dCiudzHLfSSZHcdNDdAmQSwRYAoR.bDGhIcCJbvCfcxEdwJbPKKVAwDGiA(this.IacZKULjRqUIuMGYnYHGefMnkjWL);
				tXHSpTcMVHYVJDgJloKKnJSPZWvi.rdQPlpqYisvOqtkrTCclBqxVovPvA zFueuHJioSOfecYIjpSncEfZlVjs = this.dCiudzHLfSSZHcdNDdAmQSwRYAoR.zFueuHJioSOfecYIjpSncEfZlVjs;
				double realTime = ReInput.realTime;
				switch (zFueuHJioSOfecYIjpSncEfZlVjs)
				{
				case tXHSpTcMVHYVJDgJloKKnJSPZWvi.rdQPlpqYisvOqtkrTCclBqxVovPvA.SDL_JOYAXISMOTION:
					this.PYhRdousTnzWBwBGIYuSsdTfeyWj(ref this.dCiudzHLfSSZHcdNDdAmQSwRYAoR.NVMDjIsfKpvpUQYblcyASHtnGFdp, realTime);
					break;
				case tXHSpTcMVHYVJDgJloKKnJSPZWvi.rdQPlpqYisvOqtkrTCclBqxVovPvA.SDL_JOYBALLMOTION:
					this.kRXQXrQUPAMchfHzRMNllsoqOGaq(ref this.dCiudzHLfSSZHcdNDdAmQSwRYAoR.FhlgBPibrkAhhRRzvHsLUUISHQoDA, realTime);
					break;
				case tXHSpTcMVHYVJDgJloKKnJSPZWvi.rdQPlpqYisvOqtkrTCclBqxVovPvA.SDL_JOYHATMOTION:
					this.qcKCWDJlRRbubLoFRcZQifNnkvXbA(ref this.dCiudzHLfSSZHcdNDdAmQSwRYAoR.LBGdgcXbQodbCOTpVqEZrUNxnbDi, realTime);
					break;
				case tXHSpTcMVHYVJDgJloKKnJSPZWvi.rdQPlpqYisvOqtkrTCclBqxVovPvA.SDL_JOYBUTTONDOWN:
				case tXHSpTcMVHYVJDgJloKKnJSPZWvi.rdQPlpqYisvOqtkrTCclBqxVovPvA.SDL_JOYBUTTONUP:
					this.XJENFSbqPBeZpywmFRXlRQQHPUlC(ref this.dCiudzHLfSSZHcdNDdAmQSwRYAoR.rrxHZASfHZOXotuEazFAWkgOPcDG, realTime);
					break;
				case tXHSpTcMVHYVJDgJloKKnJSPZWvi.rdQPlpqYisvOqtkrTCclBqxVovPvA.SDL_JOYDEVICEADDED:
					this.cHFXpJIABmuuuLNARgWfNZowKulh(ref this.dCiudzHLfSSZHcdNDdAmQSwRYAoR.sOdwooOHkxxrejoAmHhsbiGBJxAW);
					break;
				case tXHSpTcMVHYVJDgJloKKnJSPZWvi.rdQPlpqYisvOqtkrTCclBqxVovPvA.SDL_JOYDEVICEREMOVED:
					this.ozTPthGTXYtsBEgyWtFRiavfCNpd(ref this.dCiudzHLfSSZHcdNDdAmQSwRYAoR.sOdwooOHkxxrejoAmHhsbiGBJxAW);
					break;
				default:
					switch (zFueuHJioSOfecYIjpSncEfZlVjs)
					{
					case tXHSpTcMVHYVJDgJloKKnJSPZWvi.rdQPlpqYisvOqtkrTCclBqxVovPvA.SDL_CONTROLLERAXISMOTION:
						this.ZMiyrnPiKNwbzHeqnVfZzkJzTvOl(ref this.dCiudzHLfSSZHcdNDdAmQSwRYAoR.xzjcedwboJfBdOLmfwmNePxOSKvO, realTime);
						break;
					case tXHSpTcMVHYVJDgJloKKnJSPZWvi.rdQPlpqYisvOqtkrTCclBqxVovPvA.SDL_CONTROLLERBUTTONDOWN:
					case tXHSpTcMVHYVJDgJloKKnJSPZWvi.rdQPlpqYisvOqtkrTCclBqxVovPvA.SDL_CONTROLLERBUTTONUP:
						this.klLGDoWtQlpHleWeUrnayTlTHHlC(ref this.dCiudzHLfSSZHcdNDdAmQSwRYAoR.VJmfeatHHtddDMQgxhSvfxSHJcVHA, realTime);
						break;
					case tXHSpTcMVHYVJDgJloKKnJSPZWvi.rdQPlpqYisvOqtkrTCclBqxVovPvA.SDL_CONTROLLERDEVICEADDED:
						this.BnuhUsxdJGdVfgyFUJWJOiCddAUp(ref this.dCiudzHLfSSZHcdNDdAmQSwRYAoR.WyBJPTKamGAjgknRCKKkdeNOGBiJ);
						break;
					case tXHSpTcMVHYVJDgJloKKnJSPZWvi.rdQPlpqYisvOqtkrTCclBqxVovPvA.SDL_CONTROLLERDEVICEREMOVED:
						this.xATOuxyLCczJdsOxPUlsuPeldKIjA(ref this.dCiudzHLfSSZHcdNDdAmQSwRYAoR.WyBJPTKamGAjgknRCKKkdeNOGBiJ);
						break;
					case tXHSpTcMVHYVJDgJloKKnJSPZWvi.rdQPlpqYisvOqtkrTCclBqxVovPvA.SDL_CONTROLLERDEVICEREMAPPED:
						this.ENcBYRZFqnXOLRQiRovCiJItkdDc(ref this.dCiudzHLfSSZHcdNDdAmQSwRYAoR.WyBJPTKamGAjgknRCKKkdeNOGBiJ);
						break;
					}
					break;
				}
			}
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x00022B14 File Offset: 0x00020D14
		private void PYhRdousTnzWBwBGIYuSsdTfeyWj(ref tXHSpTcMVHYVJDgJloKKnJSPZWvi.HooXhWeJEZdEVNUrSEHHETroEDBQA A_1, double A_2)
		{
			if (!this.BDAcyKxskvXXMYQVCgFDISVQMfEN)
			{
				return;
			}
			this.BIDawBITZJOPoQDoigvvmpGImZyk(A_1.EwyqOpzpZkaRtcLijCETccWViiZLA, PSPOZlBfFQISaQDvvVIkHKcMEvpq.Axis, A_1.VjfhUjaavUgZMvAhVJzYfpABHskS, A_1.tkanFLmeRPeexFzEtxjzudHDkIbNA, A_2);
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x00022B39 File Offset: 0x00020D39
		private void XJENFSbqPBeZpywmFRXlRQQHPUlC(ref tXHSpTcMVHYVJDgJloKKnJSPZWvi.nVSYHNeOKyUjlkVuBqPDxfImuuqx A_1, double A_2)
		{
			if (!this.BDAcyKxskvXXMYQVCgFDISVQMfEN)
			{
				return;
			}
			this.BIDawBITZJOPoQDoigvvmpGImZyk(A_1.EwyqOpzpZkaRtcLijCETccWViiZLA, PSPOZlBfFQISaQDvvVIkHKcMEvpq.Button, A_1.lBXuZJzmIZqbjLbyCwBYOcHbWJyJ, (short)A_1.NVoGKiIYCkGeylTQpHurLOLZFlAOA, A_2);
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x00022B5E File Offset: 0x00020D5E
		private void qcKCWDJlRRbubLoFRcZQifNnkvXbA(ref tXHSpTcMVHYVJDgJloKKnJSPZWvi.oTkuvbcjzkQQNOHCOmsSHqrccsHt A_1, double A_2)
		{
			if (!this.BDAcyKxskvXXMYQVCgFDISVQMfEN)
			{
				return;
			}
			this.BIDawBITZJOPoQDoigvvmpGImZyk(A_1.EwyqOpzpZkaRtcLijCETccWViiZLA, PSPOZlBfFQISaQDvvVIkHKcMEvpq.Hat, A_1.afQyVSOBZdhbZEgDeIRhIrJVAhHp, (short)A_1.tkanFLmeRPeexFzEtxjzudHDkIbNA, A_2);
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x00022B83 File Offset: 0x00020D83
		private void kRXQXrQUPAMchfHzRMNllsoqOGaq(ref tXHSpTcMVHYVJDgJloKKnJSPZWvi.UnDFHSLKlQQsqjleNHjKvKRFdLnt A_1, double A_2)
		{
			bool bdacyKxskvXXMYQVCgFDISVQMfEN = this.BDAcyKxskvXXMYQVCgFDISVQMfEN;
		}

		// Token: 0x060017EA RID: 6122 RVA: 0x00022B8C File Offset: 0x00020D8C
		private void cHFXpJIABmuuuLNARgWfNZowKulh(ref tXHSpTcMVHYVJDgJloKKnJSPZWvi.xDYxcXpJDALBduFtkBOGaVWpstxlA A_1)
		{
			if (!this.BDAcyKxskvXXMYQVCgFDISVQMfEN)
			{
				return;
			}
			this.fnEpSvDpKrBfshGjfmavVeTzJKAt(A_1.EwyqOpzpZkaRtcLijCETccWViiZLA);
			if (this.QrPQdKCjZWBTOjQpKWWYMeZBbPgG != null)
			{
				this.QrPQdKCjZWBTOjQpKWWYMeZBbPgG.Invoke();
			}
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x00022BB7 File Offset: 0x00020DB7
		private void ozTPthGTXYtsBEgyWtFRiavfCNpd(ref tXHSpTcMVHYVJDgJloKKnJSPZWvi.xDYxcXpJDALBduFtkBOGaVWpstxlA A_1)
		{
			if (!this.BDAcyKxskvXXMYQVCgFDISVQMfEN)
			{
				return;
			}
			this.BtjfavjwnYkWdEtcQwJmQcxaozGN(A_1.EwyqOpzpZkaRtcLijCETccWViiZLA);
			if (this.QrPQdKCjZWBTOjQpKWWYMeZBbPgG != null)
			{
				this.QrPQdKCjZWBTOjQpKWWYMeZBbPgG.Invoke();
			}
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x00022BE1 File Offset: 0x00020DE1
		private void ZMiyrnPiKNwbzHeqnVfZzkJzTvOl(ref tXHSpTcMVHYVJDgJloKKnJSPZWvi.SqapSTmKVDFwBUCWhfXQbFsCskRm A_1, double A_2)
		{
			if (!this.QEWnHCfXKbWCeTnFnouFzkvnlpDD)
			{
				return;
			}
			if (A_1.VjfhUjaavUgZMvAhVJzYfpABHskS != 6)
			{
				this.MtieUDZFmikSuEiTABseEJJAjDGB(A_1.EwyqOpzpZkaRtcLijCETccWViiZLA, PSPOZlBfFQISaQDvvVIkHKcMEvpq.Axis, A_1.VjfhUjaavUgZMvAhVJzYfpABHskS, A_1.tkanFLmeRPeexFzEtxjzudHDkIbNA, A_2);
			}
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x00022C0F File Offset: 0x00020E0F
		private void klLGDoWtQlpHleWeUrnayTlTHHlC(ref tXHSpTcMVHYVJDgJloKKnJSPZWvi.xHxBGnpWGtvfsbVKrccBDclVnMzb A_1, double A_2)
		{
			if (!this.QEWnHCfXKbWCeTnFnouFzkvnlpDD)
			{
				return;
			}
			if (A_1.lBXuZJzmIZqbjLbyCwBYOcHbWJyJ != 15)
			{
				this.MtieUDZFmikSuEiTABseEJJAjDGB(A_1.EwyqOpzpZkaRtcLijCETccWViiZLA, PSPOZlBfFQISaQDvvVIkHKcMEvpq.Button, A_1.lBXuZJzmIZqbjLbyCwBYOcHbWJyJ, (short)A_1.NVoGKiIYCkGeylTQpHurLOLZFlAOA, A_2);
			}
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x00022C3E File Offset: 0x00020E3E
		private void BnuhUsxdJGdVfgyFUJWJOiCddAUp(ref tXHSpTcMVHYVJDgJloKKnJSPZWvi.ewURhXfrSmmlgqZyaIvkxMUTRPPN A_1)
		{
			if (!this.QEWnHCfXKbWCeTnFnouFzkvnlpDD)
			{
				return;
			}
			this.lEYulELDHxQuRGyPRXwIhjTgtBO(A_1.EwyqOpzpZkaRtcLijCETccWViiZLA);
			if (this.QrPQdKCjZWBTOjQpKWWYMeZBbPgG != null)
			{
				this.QrPQdKCjZWBTOjQpKWWYMeZBbPgG.Invoke();
			}
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x00022C69 File Offset: 0x00020E69
		private void xATOuxyLCczJdsOxPUlsuPeldKIjA(ref tXHSpTcMVHYVJDgJloKKnJSPZWvi.ewURhXfrSmmlgqZyaIvkxMUTRPPN A_1)
		{
			if (!this.QEWnHCfXKbWCeTnFnouFzkvnlpDD)
			{
				return;
			}
			this.NRiUXTJZmqiJgnikwXnKugWEWwSm(A_1.EwyqOpzpZkaRtcLijCETccWViiZLA);
			if (this.QrPQdKCjZWBTOjQpKWWYMeZBbPgG != null)
			{
				this.QrPQdKCjZWBTOjQpKWWYMeZBbPgG.Invoke();
			}
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x00022C93 File Offset: 0x00020E93
		private void ENcBYRZFqnXOLRQiRovCiJItkdDc(ref tXHSpTcMVHYVJDgJloKKnJSPZWvi.ewURhXfrSmmlgqZyaIvkxMUTRPPN A_1)
		{
			bool qewnHCfXKbWCeTnFnouFzkvnlpDD = this.QEWnHCfXKbWCeTnFnouFzkvnlpDD;
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x0007B4C0 File Offset: 0x000796C0
		private void BIDawBITZJOPoQDoigvvmpGImZyk(int A_1, PSPOZlBfFQISaQDvvVIkHKcMEvpq A_2, byte A_3, short A_4, double A_5)
		{
			AlDcCOuAMVXjUVAxzcbHrHEdIkugA alDcCOuAMVXjUVAxzcbHrHEdIkugA = this.qvSIrDVxEXICcIavfFuOZmBzbFsE(A_1);
			if (alDcCOuAMVXjUVAxzcbHrHEdIkugA == null)
			{
				return;
			}
			alDcCOuAMVXjUVAxzcbHrHEdIkugA.omLoNjSdvJomxtDINazTcOlWPflHA(A_2, A_3, A_4, A_5);
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x0007B4E8 File Offset: 0x000796E8
		private void MtieUDZFmikSuEiTABseEJJAjDGB(int A_1, PSPOZlBfFQISaQDvvVIkHKcMEvpq A_2, byte A_3, short A_4, double A_5)
		{
			qCHeZwIlfiljAdegSECbNlubtEUO qCHeZwIlfiljAdegSECbNlubtEUO = this.izStdWAvJleqxeyKuFxpyGuEGKkF(A_1);
			if (qCHeZwIlfiljAdegSECbNlubtEUO == null)
			{
				return;
			}
			qCHeZwIlfiljAdegSECbNlubtEUO.omLoNjSdvJomxtDINazTcOlWPflHA(A_2, A_3, A_4, A_5);
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x0007B510 File Offset: 0x00079710
		private void sMJzafOvcIXJaWpkrSOOLqOioiiJ()
		{
			string[] array = jecsgiaYdqxwNICtvjsBPOTlBVFcA.CDMEAIfcLzQQcEZubIgcwpiYoxix();
			if (array == null)
			{
				return;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]) && array[i].Length > 32 && !(tXHSpTcMVHYVJDgJloKKnJSPZWvi.hjDbsLrmSlGqKkfNiOxHFyVmJwJDA(new Guid(array[i].Substring(0, 32))) != string.Empty))
				{
					tXHSpTcMVHYVJDgJloKKnJSPZWvi.IgbVZvEJbSUFmxTmmeVDnoNrAnPJA(array[i]);
				}
			}
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x00022C9C File Offset: 0x00020E9C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x0007B578 File Offset: 0x00079778
		~SDL2InputSource()
		{
			this.Dispose(false);
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x00022CAB File Offset: 0x00020EAB
		protected virtual void Dispose(bool disposing)
		{
			if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
			{
				return;
			}
			if (disposing)
			{
				if (this.IacZKULjRqUIuMGYnYHGefMnkjWL != null)
				{
					this.IacZKULjRqUIuMGYnYHGefMnkjWL.Dispose();
				}
				this.OufQpAkFvWAyoWkASakrSMAuxPcf();
			}
			tXHSpTcMVHYVJDgJloKKnJSPZWvi.EfYUIlltGSmJwCFgXfhJGTfjBqZr();
			this.zMDlmoGYFknBVRzXOncrlyHKBXzV = false;
			this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = true;
		}

		// Token: 0x04000EF3 RID: 3827
		private const int JhsHmzawcwfEelDnQovwiMjSSdEs = 32;

		// Token: 0x04000EF4 RID: 3828
		private bool BDAcyKxskvXXMYQVCgFDISVQMfEN;

		// Token: 0x04000EF5 RID: 3829
		private bool QEWnHCfXKbWCeTnFnouFzkvnlpDD;

		// Token: 0x04000EF6 RID: 3830
		private bool lrItnqRouibOxdvhipkvMioKfiBCA;

		// Token: 0x04000EF7 RID: 3831
		private bool APfgLufUXZxhyvcFDpXTaQTccxmEb;

		// Token: 0x04000EF8 RID: 3832
		private bool zMDlmoGYFknBVRzXOncrlyHKBXzV;

		// Token: 0x04000EF9 RID: 3833
		private ADictionary<int, AlDcCOuAMVXjUVAxzcbHrHEdIkugA> iSTjeGCfVygFUgOZOXyTsxQPTSiV;

		// Token: 0x04000EFA RID: 3834
		private ADictionary<int, qCHeZwIlfiljAdegSECbNlubtEUO> MGhdBWQJpBHZBsIiAgfsgJCRMYnuA;

		// Token: 0x04000EFB RID: 3835
		private tXHSpTcMVHYVJDgJloKKnJSPZWvi.DVodmOEtTvgWjKDYvoDthSCBfIPjb dCiudzHLfSSZHcdNDdAmQSwRYAoR;

		// Token: 0x04000EFC RID: 3836
		private NativeBuffer IacZKULjRqUIuMGYnYHGefMnkjWL;

		// Token: 0x04000EFD RID: 3837
		[CompilerGenerated]
		private Action QrPQdKCjZWBTOjQpKWWYMeZBbPgG;

		// Token: 0x04000EFE RID: 3838
		private bool POqOKvQRngCnqBcPVbWzFcBtBPGPA;

		// Token: 0x020001F2 RID: 498
		// (Invoke) Token: 0x060017F8 RID: 6136
		public delegate void EdWshWVXYyilOTAhRvjGUnNYKSm(int joystickId, byte rewiredElementType, byte elementIndex, short value);

		// Token: 0x020001F3 RID: 499
		// (Invoke) Token: 0x060017FC RID: 6140
		public delegate void nwIgVKBFYYCtAWzeFOJpmhUhLKhhA(int joystickIndex);

		// Token: 0x020001F4 RID: 500
		// (Invoke) Token: 0x06001800 RID: 6144
		public delegate void pZZczBBAOKpMawIRZXFGbLWhPUgc(int joystickId);

		// Token: 0x020001F5 RID: 501
		// (Invoke) Token: 0x06001804 RID: 6148
		public delegate void PqsKuvZBmxGdljFVAshQczbMERGFA(int gameControllerId, byte rewiredElementType, byte sdlElementType, short value);
	}
}
