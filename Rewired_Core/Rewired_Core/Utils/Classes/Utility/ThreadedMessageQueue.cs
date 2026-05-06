using System;
using System.Collections.Generic;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x02000490 RID: 1168
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class ThreadedMessageQueue<T> : IDisposable
	{
		// Token: 0x06002F26 RID: 12070 RVA: 0x000B4774 File Offset: 0x000B2974
		public ThreadedMessageQueue(int A_1, int A_2, int A_3, bool A_4, Action<T> A_5)
		{
			if (A_5 == null)
			{
				throw new ArgumentNullException("messageReceiverDelegate");
			}
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_2 < 0)
			{
				A_2 = 0;
			}
			if (A_3 < 0)
			{
				A_3 = 0;
			}
			this.HkwawqEIwFpsebUGicQRBiJlmdH = A_1;
			this.ezLpuFhyarCAMRwnrYrMwuXtnELd = A_2;
			this.ABqpQnTPAcTAtxoIizKRRevSVwaO = A_3;
			this.lwlvMaSJyetFcCpgNiKPAzMMgMptA = A_4;
			this.ZYEtEwKoBpXgKKMOLjmRElOGPbPw = A_5;
			this.lOLOTQKDHaGyTmWKGZzCNLuDjYAo = new Queue<T>(A_1);
			this.YJYoXJFdfVYvQwJcDAGYQlCQshzH = new Queue<T>(A_1);
		}

		// Token: 0x06002F27 RID: 12071 RVA: 0x000B47E8 File Offset: 0x000B29E8
		public void Enqueue(T message)
		{
			if (!this.vuAZzJBCgKcPdEtucwJhbvMqMsJaA())
			{
				return;
			}
			Queue<T> queue = this.lOLOTQKDHaGyTmWKGZzCNLuDjYAo;
			lock (queue)
			{
				if (this.HkwawqEIwFpsebUGicQRBiJlmdH > 0)
				{
					while (this.lOLOTQKDHaGyTmWKGZzCNLuDjYAo.Count >= this.HkwawqEIwFpsebUGicQRBiJlmdH)
					{
						this.lOLOTQKDHaGyTmWKGZzCNLuDjYAo.Dequeue();
					}
				}
				this.lOLOTQKDHaGyTmWKGZzCNLuDjYAo.Enqueue(message);
			}
		}

		// Token: 0x06002F28 RID: 12072 RVA: 0x000324E3 File Offset: 0x000306E3
		private bool vuAZzJBCgKcPdEtucwJhbvMqMsJaA()
		{
			if (this.jwetmMeyHLRXHSUQSdpdJBIABZON)
			{
				return false;
			}
			if (!this.rScoiYHXugDqFNNjUJpGpCXABDkg())
			{
				return false;
			}
			if (this.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return true;
			}
			this.zMDlmoGYFknBVRzXOncrlyHKBXzV = true;
			return true;
		}

		// Token: 0x06002F29 RID: 12073 RVA: 0x000B485C File Offset: 0x000B2A5C
		private bool rScoiYHXugDqFNNjUJpGpCXABDkg()
		{
			if (this.jwetmMeyHLRXHSUQSdpdJBIABZON)
			{
				return false;
			}
			if (this.VpydrJSbgBPGgGsizTgJbMXSRBhc == null)
			{
				try
				{
					this.VpydrJSbgBPGgGsizTgJbMXSRBhc = ThreadHelper.CreateFixedTimeStep(this.ezLpuFhyarCAMRwnrYrMwuXtnELd, this.ABqpQnTPAcTAtxoIizKRRevSVwaO);
					this.VpydrJSbgBPGgGsizTgJbMXSRBhc.ThreadUpdateEvent += new Action(this.fgSwtJEEWxnwKBgRfFcRdxaaDAji);
					this.VpydrJSbgBPGgGsizTgJbMXSRBhc.Start(this.lwlvMaSJyetFcCpgNiKPAzMMgMptA);
					return true;
				}
				catch (Exception ex)
				{
					string text = "Exception occurred while creating thread!\n";
					Exception ex2 = ex;
					Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null), true);
					if (this.VpydrJSbgBPGgGsizTgJbMXSRBhc != null)
					{
						this.VpydrJSbgBPGgGsizTgJbMXSRBhc.Stop(this.lwlvMaSJyetFcCpgNiKPAzMMgMptA);
					}
					this.jwetmMeyHLRXHSUQSdpdJBIABZON = true;
					return false;
				}
			}
			if (!this.VpydrJSbgBPGgGsizTgJbMXSRBhc.isRunning)
			{
				this.VpydrJSbgBPGgGsizTgJbMXSRBhc.Start(this.lwlvMaSJyetFcCpgNiKPAzMMgMptA);
			}
			else if (this.ABqpQnTPAcTAtxoIizKRRevSVwaO > 0)
			{
				this.VpydrJSbgBPGgGsizTgJbMXSRBhc.ResetTimeout();
			}
			return true;
		}

		// Token: 0x06002F2A RID: 12074 RVA: 0x000B494C File Offset: 0x000B2B4C
		private void nzdOEaZGAZRRFfVzIQreZMppftnP()
		{
			Queue<T> queue = this.lOLOTQKDHaGyTmWKGZzCNLuDjYAo;
			lock (queue)
			{
				Queue<T> yjyoXJFdfVYvQwJcDAGYQlCQshzH = this.YJYoXJFdfVYvQwJcDAGYQlCQshzH;
				lock (yjyoXJFdfVYvQwJcDAGYQlCQshzH)
				{
					MiscTools.Swap<Queue<T>>(ref this.lOLOTQKDHaGyTmWKGZzCNLuDjYAo, ref this.YJYoXJFdfVYvQwJcDAGYQlCQshzH);
				}
			}
		}

		// Token: 0x06002F2B RID: 12075 RVA: 0x000B49B0 File Offset: 0x000B2BB0
		private void fgSwtJEEWxnwKBgRfFcRdxaaDAji()
		{
			this.nzdOEaZGAZRRFfVzIQreZMppftnP();
			Queue<T> yjyoXJFdfVYvQwJcDAGYQlCQshzH = this.YJYoXJFdfVYvQwJcDAGYQlCQshzH;
			lock (yjyoXJFdfVYvQwJcDAGYQlCQshzH)
			{
				while (this.YJYoXJFdfVYvQwJcDAGYQlCQshzH.Count > 0)
				{
					try
					{
						this.ZYEtEwKoBpXgKKMOLjmRElOGPbPw.Invoke(this.YJYoXJFdfVYvQwJcDAGYQlCQshzH.Dequeue());
					}
					catch (Exception ex)
					{
						Logger.LogError("An exception occurred while sending message.\nMessage: " + ex.Message, true);
					}
				}
			}
		}

		// Token: 0x06002F2C RID: 12076 RVA: 0x0003250B File Offset: 0x0003070B
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002F2D RID: 12077 RVA: 0x000B4A38 File Offset: 0x000B2C38
		~ThreadedMessageQueue()
		{
			this.Dispose(false);
		}

		// Token: 0x06002F2E RID: 12078 RVA: 0x000B4A68 File Offset: 0x000B2C68
		protected void Dispose(bool disposing)
		{
			if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
			{
				return;
			}
			if (disposing)
			{
				if (this.lOLOTQKDHaGyTmWKGZzCNLuDjYAo != null)
				{
					Queue<T> yjyoXJFdfVYvQwJcDAGYQlCQshzH;
					if (this.YJYoXJFdfVYvQwJcDAGYQlCQshzH != null)
					{
						yjyoXJFdfVYvQwJcDAGYQlCQshzH = this.lOLOTQKDHaGyTmWKGZzCNLuDjYAo;
						lock (yjyoXJFdfVYvQwJcDAGYQlCQshzH)
						{
							Queue<T> yjyoXJFdfVYvQwJcDAGYQlCQshzH2 = this.YJYoXJFdfVYvQwJcDAGYQlCQshzH;
							lock (yjyoXJFdfVYvQwJcDAGYQlCQshzH2)
							{
								this.lOLOTQKDHaGyTmWKGZzCNLuDjYAo.Clear();
								this.YJYoXJFdfVYvQwJcDAGYQlCQshzH.Clear();
								goto IL_00A9;
							}
						}
					}
					yjyoXJFdfVYvQwJcDAGYQlCQshzH = this.lOLOTQKDHaGyTmWKGZzCNLuDjYAo;
					lock (yjyoXJFdfVYvQwJcDAGYQlCQshzH)
					{
						this.lOLOTQKDHaGyTmWKGZzCNLuDjYAo.Clear();
						goto IL_00A9;
					}
				}
				if (this.YJYoXJFdfVYvQwJcDAGYQlCQshzH != null)
				{
					Queue<T> yjyoXJFdfVYvQwJcDAGYQlCQshzH = this.YJYoXJFdfVYvQwJcDAGYQlCQshzH;
					lock (yjyoXJFdfVYvQwJcDAGYQlCQshzH)
					{
						this.YJYoXJFdfVYvQwJcDAGYQlCQshzH.Clear();
					}
				}
				IL_00A9:
				if (this.VpydrJSbgBPGgGsizTgJbMXSRBhc != null)
				{
					this.VpydrJSbgBPGgGsizTgJbMXSRBhc.Dispose();
				}
			}
			this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = true;
		}

		// Token: 0x04001BCF RID: 7119
		private readonly int HkwawqEIwFpsebUGicQRBiJlmdH;

		// Token: 0x04001BD0 RID: 7120
		private readonly int ezLpuFhyarCAMRwnrYrMwuXtnELd;

		// Token: 0x04001BD1 RID: 7121
		private readonly int ABqpQnTPAcTAtxoIizKRRevSVwaO;

		// Token: 0x04001BD2 RID: 7122
		private readonly bool lwlvMaSJyetFcCpgNiKPAzMMgMptA;

		// Token: 0x04001BD3 RID: 7123
		private ThreadHelper VpydrJSbgBPGgGsizTgJbMXSRBhc;

		// Token: 0x04001BD4 RID: 7124
		private Queue<T> lOLOTQKDHaGyTmWKGZzCNLuDjYAo;

		// Token: 0x04001BD5 RID: 7125
		private Queue<T> YJYoXJFdfVYvQwJcDAGYQlCQshzH;

		// Token: 0x04001BD6 RID: 7126
		private bool jwetmMeyHLRXHSUQSdpdJBIABZON;

		// Token: 0x04001BD7 RID: 7127
		private bool zMDlmoGYFknBVRzXOncrlyHKBXzV;

		// Token: 0x04001BD8 RID: 7128
		private Action<T> ZYEtEwKoBpXgKKMOLjmRElOGPbPw;

		// Token: 0x04001BD9 RID: 7129
		private bool POqOKvQRngCnqBcPVbWzFcBtBPGPA;
	}
}
