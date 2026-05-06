using System;
using System.Collections;
using Rewired.Utils;
using UnityEngine;

namespace Rewired.ComponentControls
{
	// Token: 0x020003E2 RID: 994
	[DisallowMultipleComponent]
	[Serializable]
	public abstract class ComponentControl : MonoBehaviour, IComponentControl
	{
		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06002707 RID: 9991
		internal abstract bool ldcnOdEgUArlYDiFmxNwkiulDLNn { get; }

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06002708 RID: 9992 RVA: 0x0002B6F3 File Offset: 0x000298F3
		internal bool gndUKWRWorcSDOnRbQywHuwZeDut
		{
			get
			{
				return this.zMDlmoGYFknBVRzXOncrlyHKBXzV;
			}
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x0002B6FB File Offset: 0x000298FB
		[CustomObfuscation(rename = false)]
		internal ComponentControl()
		{
		}

		// Token: 0x0600270A RID: 9994
		public abstract void ClearValue();

		// Token: 0x0600270B RID: 9995 RVA: 0x000A1D24 File Offset: 0x0009FF24
		void IComponentControl.Update()
		{
			int frameCount = Time.frameCount;
			if (this._lastUpdateFrame == frameCount)
			{
				return;
			}
			this._lastUpdateFrame = frameCount;
			this.MNgFrCujKeCDBKGisUtItwvkrBAUA();
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x0002B70A File Offset: 0x0002990A
		[CustomObfuscation(rename = false)]
		internal virtual void Awake()
		{
			this.CTxlvuBJHLxgeqFoieegoWekMUbq = true;
		}

		// Token: 0x0600270D RID: 9997 RVA: 0x00011D31 File Offset: 0x0000FF31
		[CustomObfuscation(rename = false)]
		internal virtual void Start()
		{
		}

		// Token: 0x0600270E RID: 9998 RVA: 0x0002B713 File Offset: 0x00029913
		[CustomObfuscation(rename = false)]
		internal virtual void OnEnable()
		{
			if (!this.CTxlvuBJHLxgeqFoieegoWekMUbq)
			{
				this.zMDlmoGYFknBVRzXOncrlyHKBXzV = false;
				base.StartCoroutine(this.kdLLhhnpdkDcMbRUUkxiNFNedqMAb());
				this.CTxlvuBJHLxgeqFoieegoWekMUbq = true;
				return;
			}
			if (!Application.isPlaying)
			{
				return;
			}
			this.vuAZzJBCgKcPdEtucwJhbvMqMsJaA();
		}

		// Token: 0x0600270F RID: 9999 RVA: 0x0002B747 File Offset: 0x00029947
		[CustomObfuscation(rename = false)]
		internal virtual void OnDisable()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			this.yOJfvAKkDUFrLuiVMjGUtnvTIqLU();
		}

		// Token: 0x06002710 RID: 10000 RVA: 0x00011D31 File Offset: 0x0000FF31
		[CustomObfuscation(rename = false)]
		internal virtual void OnDestroy()
		{
		}

		// Token: 0x06002711 RID: 10001 RVA: 0x0002B757 File Offset: 0x00029957
		[CustomObfuscation(rename = false)]
		internal virtual void OnValidate()
		{
			if (!this.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			this.pIKeBTRWAlqXZehfjdzxHdvPSPgA();
		}

		// Token: 0x06002712 RID: 10002 RVA: 0x0002B768 File Offset: 0x00029968
		[CustomObfuscation(rename = false)]
		internal virtual void OnCanvasGroupChanged()
		{
			if (!this.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			this.aRllIYMilXOPuDjqGaVXHOTUhiQGb(false, false);
		}

		// Token: 0x06002713 RID: 10003 RVA: 0x0002B768 File Offset: 0x00029968
		[CustomObfuscation(rename = false)]
		internal virtual void OnTransformParentChanged()
		{
			if (!this.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			this.aRllIYMilXOPuDjqGaVXHOTUhiQGb(false, false);
		}

		// Token: 0x06002714 RID: 10004 RVA: 0x0002B77C File Offset: 0x0002997C
		[CustomObfuscation(rename = false)]
		internal virtual void OnDidApplyAnimationProperties()
		{
			bool flag = this.zMDlmoGYFknBVRzXOncrlyHKBXzV;
		}

		// Token: 0x06002715 RID: 10005 RVA: 0x0002B77C File Offset: 0x0002997C
		[CustomObfuscation(rename = false)]
		internal virtual void Reset()
		{
			bool flag = this.zMDlmoGYFknBVRzXOncrlyHKBXzV;
		}

		// Token: 0x06002716 RID: 10006 RVA: 0x00011D31 File Offset: 0x0000FF31
		internal virtual void MNgFrCujKeCDBKGisUtItwvkrBAUA()
		{
		}

		// Token: 0x06002717 RID: 10007 RVA: 0x0002B785 File Offset: 0x00029985
		internal virtual bool qDaaaoaIPjqPYtzbSvUjpVUseEGuA()
		{
			this.zMDlmoGYFknBVRzXOncrlyHKBXzV = false;
			if (!this.aRllIYMilXOPuDjqGaVXHOTUhiQGb(true, true))
			{
				return false;
			}
			this._controller.Register(this);
			return true;
		}

		// Token: 0x06002718 RID: 10008 RVA: 0x0002B7A7 File Offset: 0x000299A7
		internal virtual void yOJfvAKkDUFrLuiVMjGUtnvTIqLU()
		{
			this.ClearValue();
			if (!this._controller.IsNullOrDestroyed())
			{
				this._controller.Deregister(this);
			}
			this.UoLSJoiBIheYPTxGTPWfzYvWsanT();
			this.zMDlmoGYFknBVRzXOncrlyHKBXzV = false;
		}

		// Token: 0x06002719 RID: 10009 RVA: 0x0002B7D5 File Offset: 0x000299D5
		internal virtual void pTenyXLBTjpRqwpCEsqjEcNOYEcP()
		{
			if (this._controller.IsNullOrDestroyed())
			{
				return;
			}
			this.UoLSJoiBIheYPTxGTPWfzYvWsanT();
		}

		// Token: 0x0600271A RID: 10010 RVA: 0x0002B7EB File Offset: 0x000299EB
		internal virtual void UoLSJoiBIheYPTxGTPWfzYvWsanT()
		{
			this._controller.IsNullOrDestroyed();
		}

		// Token: 0x0600271B RID: 10011 RVA: 0x0002B757 File Offset: 0x00029957
		internal virtual void YngCBAaNfZjTnyNlzZFwpadhnERSA()
		{
			if (!this.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			this.pIKeBTRWAlqXZehfjdzxHdvPSPgA();
		}

		// Token: 0x0600271C RID: 10012 RVA: 0x0002B77C File Offset: 0x0002997C
		internal virtual void whyElwjGWpdwYihEjDQCFRVEZuNc()
		{
			bool flag = this.zMDlmoGYFknBVRzXOncrlyHKBXzV;
		}

		// Token: 0x0600271D RID: 10013 RVA: 0x00011D31 File Offset: 0x0000FF31
		internal virtual void BEwfxtQDOyGzCpjunENyQsrcIqeU()
		{
		}

		// Token: 0x0600271E RID: 10014 RVA: 0x0002B7F9 File Offset: 0x000299F9
		internal bool PtSREMhhJXEmbrypczTShWxHWdzI()
		{
			return UnityTools.IsActiveAndEnabled(this);
		}

		// Token: 0x0600271F RID: 10015 RVA: 0x0002B801 File Offset: 0x00029A01
		internal bool CJaJCKqnepEKtjPjxPtxTkZuGMdjb()
		{
			return this == null;
		}

		// Token: 0x06002720 RID: 10016 RVA: 0x0002B80A File Offset: 0x00029A0A
		internal IComponentController fhBJpCGkvbjNTQwsvPMHZRTpQSfb()
		{
			return this._controller;
		}

		// Token: 0x06002721 RID: 10017
		[CustomObfuscation(rename = false)]
		internal abstract IComponentController FindController();

		// Token: 0x06002722 RID: 10018
		[CustomObfuscation(rename = false)]
		internal abstract Type GetRequiredControllerType();

		// Token: 0x06002723 RID: 10019 RVA: 0x0002B812 File Offset: 0x00029A12
		private IEnumerator kdLLhhnpdkDcMbRUUkxiNFNedqMAb()
		{
			yield return null;
			if (!this.PtSREMhhJXEmbrypczTShWxHWdzI())
			{
				yield break;
			}
			this.OnEnable();
			yield break;
		}

		// Token: 0x06002724 RID: 10020 RVA: 0x0002B821 File Offset: 0x00029A21
		private void vuAZzJBCgKcPdEtucwJhbvMqMsJaA()
		{
			if (!this.qDaaaoaIPjqPYtzbSvUjpVUseEGuA())
			{
				return;
			}
			this.BEwfxtQDOyGzCpjunENyQsrcIqeU();
			this.zMDlmoGYFknBVRzXOncrlyHKBXzV = true;
			this.pTenyXLBTjpRqwpCEsqjEcNOYEcP();
		}

		// Token: 0x06002725 RID: 10021 RVA: 0x000A1D50 File Offset: 0x0009FF50
		private bool aRllIYMilXOPuDjqGaVXHOTUhiQGb(bool A_1, bool A_2)
		{
			bool flag = false;
			bool flag2;
			try
			{
				IComponentController componentController = this.FindController();
				if (!this._controller.IsNullOrDestroyed() && this._controller != componentController)
				{
					flag = true;
				}
				this._controller = componentController;
				if (this._controller == null)
				{
					Type type = this.GetRequiredControllerType();
					if (type == null)
					{
						type = typeof(IComponentController);
					}
					if (A_2)
					{
						Logger.LogError(type.Name + " could not be found. You must have a component that extends from " + type.Name + " on this or a parent GameObject.");
					}
					throw new Exception();
				}
				if (!A_1 && flag)
				{
					this.vuAZzJBCgKcPdEtucwJhbvMqMsJaA();
				}
				flag2 = true;
			}
			catch
			{
				this.yOJfvAKkDUFrLuiVMjGUtnvTIqLU();
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x06002726 RID: 10022 RVA: 0x0002B83F File Offset: 0x00029A3F
		private void pIKeBTRWAlqXZehfjdzxHdvPSPgA()
		{
			this.aRllIYMilXOPuDjqGaVXHOTUhiQGb(false, true);
		}

		// Token: 0x06002727 RID: 10023 RVA: 0x0002B84A File Offset: 0x00029A4A
		private void fmAmUGuaDADudXhPMpNzjQgEMIAt()
		{
			if (this.CJaJCKqnepEKtjPjxPtxTkZuGMdjb() || !this.PtSREMhhJXEmbrypczTShWxHWdzI())
			{
				return;
			}
			this.MNgFrCujKeCDBKGisUtItwvkrBAUA();
		}

		// Token: 0x0400189B RID: 6299
		private IComponentController _controller;

		// Token: 0x0400189C RID: 6300
		[NonSerialized]
		private bool zMDlmoGYFknBVRzXOncrlyHKBXzV;

		// Token: 0x0400189D RID: 6301
		[NonSerialized]
		private bool CTxlvuBJHLxgeqFoieegoWekMUbq;

		// Token: 0x0400189E RID: 6302
		private int _lastUpdateFrame = -1;
	}
}
